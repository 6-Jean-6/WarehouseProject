
using System.Net.Http.Json;

namespace WarehouseClient.Services;

public class AuthApiService
{
    private readonly HttpClient _http;

    public string? Token { get; private set; }

    public AuthApiService(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("WarehouseApi");
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login",
            new { Username = username, Password = password });

        if (!response.IsSuccessStatusCode)
            return false;

        var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
        Token = result?.AccessToken;

        return !string.IsNullOrEmpty(Token);
    }

    public void Logout()
    {
        Token = null;
    }

    private class TokenResponse
    {
        public string AccessToken { get; set; } = "";
    }
}
