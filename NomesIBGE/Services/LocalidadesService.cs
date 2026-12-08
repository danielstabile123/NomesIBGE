using NomesIBGE.Models;

namespace NomesIBGE.Services;

/// <summary>
/// Consome a API de Localidades do IBGE.
/// Docs: https://servicodados.ibge.gov.br/api/docs/localidades
/// </summary>
public class LocalidadesService : IbgeHttpClient, ILocalidadesService
{
    public LocalidadesService(HttpClient http) : base(http) { }

    public async Task<IReadOnlyList<Estado>> ObterEstadosAsync(CancellationToken ct = default)
    {
        // orderBy=nome já devolve em ordem alfabética
        var estados = await GetAsync<List<Estado>>("v1/localidades/estados?orderBy=nome", ct);
        return estados;
    }

    public async Task<IReadOnlyList<Municipio>> ObterMunicipiosAsync(int idEstado, CancellationToken ct = default)
    {
        // Filtrar pelo estado evita baixar os 5.570 municípios do país de uma vez
        var municipios = await GetAsync<List<Municipio>>(
            $"v1/localidades/estados/{idEstado}/municipios?orderBy=nome", ct);
        return municipios;
    }
}
