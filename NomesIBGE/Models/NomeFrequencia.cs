using System.Globalization;
using System.Text.Json.Serialization;

namespace NomesIBGE.Models;

/// <summary>
/// Um nome (ou sobrenome) e quantas pessoas o possuem na localidade.
/// Ex.: {"nome":"maria","frequencia":2121623}
/// </summary>
public class NomeFrequencia
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("frequencia")]
    public long Frequencia { get; set; }

    /// <summary>Posição no ranking (1 = mais comum). Preenchida pelo serviço.</summary>
    [JsonIgnore]
    public int Posicao { get; set; }

    /// <summary>A API devolve em minúsculas ("maria"); exibimos "Maria".</summary>
    [JsonIgnore]
    public string NomeFormatado => PtBr.TextInfo.ToTitleCase(Nome.ToLower(PtBr));

    /// <summary>Ex.: 2121623 → "2.121.623 pessoas".</summary>
    [JsonIgnore]
    public string FrequenciaFormatada => $"{Frequencia.ToString("N0", PtBr)} pessoas";
}
