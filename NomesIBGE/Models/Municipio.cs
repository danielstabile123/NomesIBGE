using System.Text.Json.Serialization;

namespace NomesIBGE.Models;

/// <summary>
/// Mapeia um item de GET /api/v1/localidades/estados/{UF}/municipios
/// (apenas os campos usados pela aplicação).
/// Ex.: {"id":3550308,"nome":"São Paulo","microrregiao":{...}}
/// </summary>
public class Municipio
{
    /// <summary>Id usado na opção "todo o estado" do Picker de municípios.</summary>
    public const int IdTodoEstado = 0;

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    public bool EhTodoEstado => Id == IdTodoEstado;

    public static Municipio TodoEstado() => new() { Id = IdTodoEstado, Nome = "— Todo o estado —" };
}
