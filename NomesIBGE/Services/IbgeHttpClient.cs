using System.Net.Http.Json;
using System.Text.Json;

namespace NomesIBGE.Services;

/// <summary>
/// Cliente HTTP base compartilhado pelos serviços do IBGE:
/// faz o GET, desserializa o JSON e converte falhas em <see cref="IbgeApiException"/>.
/// </summary>
public abstract class IbgeHttpClient
{
    public const string BaseUrl = "https://servicodados.ibge.gov.br/api/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected HttpClient Http { get; }

    protected IbgeHttpClient(HttpClient http)
    {
        Http = http;
    }

    protected async Task<T> GetAsync<T>(string relativeUrl, CancellationToken ct)
    {
        try
        {
            using var response = await Http.GetAsync(relativeUrl, ct);

            if (!response.IsSuccessStatusCode)
                throw new IbgeApiException(
                    $"A API do IBGE respondeu com erro {(int)response.StatusCode} ({response.ReasonPhrase}).");

            var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
            return result ?? throw new IbgeApiException("A API do IBGE retornou uma resposta vazia.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw; // cancelamento intencional (usuário trocou a seleção)
        }
        catch (OperationCanceledException ex)
        {
            throw new IbgeApiException("Tempo de resposta da API do IBGE esgotado.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new IbgeApiException("Não foi possível conectar à API do IBGE. Verifique sua internet.", ex);
        }
        catch (JsonException ex)
        {
            throw new IbgeApiException("A resposta da API do IBGE está em um formato inesperado.", ex);
        }
    }
}
