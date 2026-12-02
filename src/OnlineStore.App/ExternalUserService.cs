using System.Net.Http.Json;

namespace OnlineStore.App;

public sealed class ExternalUserService
{
    private readonly HttpClient _httpClient;

    public ExternalUserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExternalUser?> GetUserAsync(
        int id,
        CancellationToken token)
    {
        return await _httpClient
            .GetFromJsonAsync<ExternalUser>(
                $"users/{id}", token);
    }
}
