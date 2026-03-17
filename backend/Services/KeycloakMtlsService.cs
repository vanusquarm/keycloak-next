using System.Net.Http.Headers;

namespace backend.Services;

public class KeycloakMtlsService : IKeycloakService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public KeycloakMtlsService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GetMachineTokenAsync()
    {
        var clientId = _configuration["MtlsSettings:ClientID"];
        var clientSecret = _configuration["MtlsSettings:ClientSecret"];
        var tokenEndpoint = _configuration["MtlsSettings:TokenEndpoint"];

        var dict = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", clientId! },
            { "client_secret", clientSecret! }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
        {
            Content = new FormUrlEncodedContent(dict)
        };

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadFromJsonAsync<KeycloakTokenResponse>();
        return content?.AccessToken ?? throw new Exception("Failed to retrieve token");
    }

    private class KeycloakTokenResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;
    }
}
