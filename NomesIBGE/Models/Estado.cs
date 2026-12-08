using System.Text.Json.Serialization;

namespace NomesIBGE.Models;

/// <summary>
/// Mapeia um item de GET /api/v1/localidades/estados
/// Ex.: {"id":35,"sigla":"SP","nome":"São Paulo","regiao":{...}}
/// </summary>
public class Estado
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("sigla")]
    public string Sigla { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("regiao")]
    public Regiao? Regiao { get; set; }

    /// <summary>Texto exibido no Picker.</summary>
    public string Exibicao => $"{Nome} ({Sigla})";
}

public class Regiao
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("sigla")]
    public string Sigla { get; set; } = string.Empty;

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;
}
