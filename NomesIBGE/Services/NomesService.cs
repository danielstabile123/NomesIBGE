using NomesIBGE.Models;

namespace NomesIBGE.Services;

/// <summary>
/// Consome a API de Nomes do IBGE (Censo 2022).
/// Docs: https://servicodados.ibge.gov.br/api/docs/nomes?versao=3
/// </summary>
public class NomesService : IbgeHttpClient, INomesService
{
    public NomesService(HttpClient http) : base(http) { }

    public async Task<NomesLocalidade> ObterNomesPorLocalidadeAsync(int idLocalidade, CancellationToken ct = default)
    {
        var resultado = await GetAsync<NomesLocalidade>($"v3/nomes/2022/localidade/{idLocalidade}", ct);

        // Garante a ordem do ranking (maior frequência primeiro) e numera as posições
        resultado.Mulheres = Ranquear(resultado.Mulheres);
        resultado.Homens = Ranquear(resultado.Homens);
        resultado.Sobrenomes = Ranquear(resultado.Sobrenomes);

        return resultado;
    }

    private static List<NomeFrequencia> Ranquear(List<NomeFrequencia>? itens)
    {
        var ordenados = (itens ?? new()).OrderByDescending(n => n.Frequencia).ToList();
        for (var i = 0; i < ordenados.Count; i++)
            ordenados[i].Posicao = i + 1;
        return ordenados;
    }
}
