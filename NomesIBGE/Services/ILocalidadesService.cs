using NomesIBGE.Models;

namespace NomesIBGE.Services;

/// <summary>Contrato do cliente da API de Localidades do IBGE.</summary>
public interface ILocalidadesService
{
    /// <summary>GET /v1/localidades/estados — ordenado por nome.</summary>
    Task<IReadOnlyList<Estado>> ObterEstadosAsync(CancellationToken ct = default);

    /// <summary>GET /v1/localidades/estados/{idEstado}/municipios — ordenado por nome.</summary>
    Task<IReadOnlyList<Municipio>> ObterMunicipiosAsync(int idEstado, CancellationToken ct = default);
}
