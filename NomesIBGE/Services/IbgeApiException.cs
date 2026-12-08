namespace NomesIBGE.Services;

/// <summary>
/// Erro de comunicação com as APIs do IBGE, com mensagem amigável para a UI.
/// </summary>
public class IbgeApiException : Exception
{
    public IbgeApiException(string message, Exception? inner = null) : base(message, inner) { }
}
