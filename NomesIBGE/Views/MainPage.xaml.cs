using NomesIBGE.Models;
using NomesIBGE.Services;

namespace NomesIBGE.Views;

/// <summary>
/// Camada de Apresentação: só cuida de tela e eventos.
/// Toda comunicação HTTP é delegada aos serviços injetados.
/// </summary>
public partial class MainPage : ContentPage
{
    private enum Aba { Mulheres, Homens, Sobrenomes }

    private static readonly Color CorAbaAtiva = Color.FromArgb("#2E5BBA");
    private static readonly Color CorAbaInativa = Color.FromArgb("#DCE3F0");

    private readonly ILocalidadesService _localidades;
    private readonly INomesService _nomes;

    private NomesLocalidade? _resultado;
    private Aba _abaAtual = Aba.Mulheres;
    private bool _estadosCarregados;
    private bool _ignorarSelecaoMunicipio;

    // Cancela a requisição anterior se o usuário trocar a seleção rapidamente
    private CancellationTokenSource? _ctsNomes;
    private CancellationTokenSource? _ctsMunicipios;

    public MainPage(ILocalidadesService localidades, INomesService nomes)
    {
        InitializeComponent();
        _localidades = localidades;
        _nomes = nomes;
        AtualizarAbas();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_estadosCarregados)
            await CarregarEstadosAsync();
    }

    // ---------- 1. Localidades ----------

    private async Task CarregarEstadosAsync()
    {
        DefinirCarregando(true, "Carregando estados…");
        try
        {
            var estados = await _localidades.ObterEstadosAsync();
            EstadoPicker.ItemsSource = estados.ToList();
            _estadosCarregados = true;
            DefinirCarregando(false, $"{estados.Count} estados carregados. Escolha um para começar.");
        }
        catch (IbgeApiException ex)
        {
            DefinirCarregando(false, ex.Message);
            bool tentar = await DisplayAlertAsync("Erro", ex.Message, "Tentar novamente", "Cancelar");
            if (tentar) await CarregarEstadosAsync();
        }
    }

    private async void OnEstadoSelecionado(object? sender, EventArgs e)
    {
        if (EstadoPicker.SelectedItem is not Estado estado)
            return;

        // Consulta encadeada: id do estado → API de Nomes
        var tarefaNomes = CarregarNomesAsync(estado.Id, estado.Exibicao);
        var tarefaMunicipios = CarregarMunicipiosAsync(estado);
        await Task.WhenAll(tarefaNomes, tarefaMunicipios);
    }

    private async Task CarregarMunicipiosAsync(Estado estado)
    {
        _ctsMunicipios?.Cancel();
        _ctsMunicipios = new CancellationTokenSource();
        var ct = _ctsMunicipios.Token;

        MunicipioPicker.IsEnabled = false;
        MunicipioPicker.Title = "Carregando municípios…";
        _ignorarSelecaoMunicipio = true;
        MunicipioPicker.ItemsSource = null;
        _ignorarSelecaoMunicipio = false;

        try
        {
            var municipios = await _localidades.ObterMunicipiosAsync(estado.Id, ct);
            var opcoes = new List<Municipio> { Municipio.TodoEstado() };
            opcoes.AddRange(municipios);

            _ignorarSelecaoMunicipio = true;
            MunicipioPicker.ItemsSource = opcoes;
            MunicipioPicker.SelectedIndex = 0; // "Todo o estado"
            _ignorarSelecaoMunicipio = false;

            MunicipioPicker.Title = $"{municipios.Count} municípios em {estado.Sigla}";
            MunicipioPicker.IsEnabled = true;
        }
        catch (OperationCanceledException) { /* outro estado foi escolhido */ }
        catch (IbgeApiException ex)
        {
            MunicipioPicker.Title = "Falha ao carregar municípios";
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void OnMunicipioSelecionado(object? sender, EventArgs e)
    {
        if (_ignorarSelecaoMunicipio || MunicipioPicker.SelectedItem is not Municipio municipio)
            return;
        if (EstadoPicker.SelectedItem is not Estado estado)
            return;

        if (municipio.EhTodoEstado)
            await CarregarNomesAsync(estado.Id, estado.Exibicao);
        else
            await CarregarNomesAsync(municipio.Id, $"{municipio.Nome} - {estado.Sigla}");
    }

    // ---------- 2. Consulta encadeada (API de Nomes) ----------

    private async Task CarregarNomesAsync(int idLocalidade, string descricao)
    {
        _ctsNomes?.Cancel();
        _ctsNomes = new CancellationTokenSource();
        var ct = _ctsNomes.Token;

        DefinirCarregando(true, $"Buscando nomes de {descricao}…");
        try
        {
            _resultado = await _nomes.ObterNomesPorLocalidadeAsync(idLocalidade, ct);
            DefinirCarregando(false, $"📍 {descricao}  ·  id IBGE {idLocalidade}");
            ExibirAbaAtual();
        }
        catch (OperationCanceledException) { /* uma consulta mais nova assumiu */ }
        catch (IbgeApiException ex)
        {
            _resultado = null;
            ExibirAbaAtual();
            DefinirCarregando(false, ex.Message);
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // ---------- 3. Exibição (abas + lista) ----------

    private void OnAbaClicada(object? sender, EventArgs e)
    {
        _abaAtual = sender == AbaHomens ? Aba.Homens
                  : sender == AbaSobrenomes ? Aba.Sobrenomes
                  : Aba.Mulheres;
        ExibirAbaAtual();
    }

    private void ExibirAbaAtual()
    {
        NomesLista.ItemsSource = _abaAtual switch
        {
            Aba.Homens => _resultado?.Homens,
            Aba.Sobrenomes => _resultado?.Sobrenomes,
            _ => _resultado?.Mulheres
        };
        AtualizarAbas();
    }

    private void AtualizarAbas()
    {
        EstilizarAba(AbaMulheres, "Mulheres", _resultado?.Mulheres.Count, _abaAtual == Aba.Mulheres);
        EstilizarAba(AbaHomens, "Homens", _resultado?.Homens.Count, _abaAtual == Aba.Homens);
        EstilizarAba(AbaSobrenomes, "Sobrenomes", _resultado?.Sobrenomes.Count, _abaAtual == Aba.Sobrenomes);
    }

    private static void EstilizarAba(Button botao, string titulo, int? total, bool ativa)
    {
        botao.Text = total is > 0 ? $"{titulo} ({total})" : titulo;
        botao.BackgroundColor = ativa ? CorAbaAtiva : CorAbaInativa;
        botao.TextColor = ativa ? Colors.White : Color.FromArgb("#1B2A4A");
    }

    private void DefinirCarregando(bool carregando, string mensagem)
    {
        Carregando.IsRunning = carregando;
        Carregando.IsVisible = carregando;
        StatusLabel.Text = mensagem;
    }
}
