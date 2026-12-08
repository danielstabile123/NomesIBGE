using System.Text.Json.Serialization;

namespace NomesIBGE.Models;

/// <summary>
/// Mapeia a resposta de GET /api/v3/nomes/2022/localidade/{id}
/// Ex.: {"localidade":35,"mulheres":[...],"homens":[...],"sobrenomes":[...]}
/// </summary>
public class NomesLocalidade
{
    [JsonPropertyName("localidade")]
    public int Localidade { get; set; }

    [JsonPropertyName("mulheres")]
    public List<NomeFrequencia> Mulheres { get; set; } = new();

    [JsonPropertyName("homens")]
    public List<NomeFrequencia> Homens { get; set; } = new();

    [JsonPropertyName("sobrenomes")]
    public List<NomeFrequencia> Sobrenomes { get; set; } = new();
}
