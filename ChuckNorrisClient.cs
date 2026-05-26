using System.Net.Http.Json;

namespace TestConsoleApplication;

internal class ChuckNorrisClient
{
    private readonly HttpClient _httpClient;

    public ChuckNorrisClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<ChuckNorrisjoke> GetRandomJokeAsync() => await _httpClient.GetFromJsonAsync<ChuckNorrisjoke>("jokes/random");
}
