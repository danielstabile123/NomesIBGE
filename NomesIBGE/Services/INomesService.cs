using NomesIBGE.Models;

namespace NomesIBGE.Services;

/// <summary>Contrato do cliente da API de Nomes (Censo 2022) do IBGE.</summary>
public interface INomesService
{
    /// <summary>
    /// GET /v3/nomes/2022/localidade/{idLocalidade}
    /// Aceita id de estado (2 dígitos) ou de município (7 dígitos).
    /// </summary>
    Task<NomesLocalidade> ObterNomesPorLocalidadeAsync(int idLocalidade, CancellationToken ct = default);
}
