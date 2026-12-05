using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class SessionManager
{
    public static string JwtToken { get; private set; } = "";
    public static string CurrentRole { get; private set; } = "";

    public static void Start(string token, string role)
    {
        JwtToken = token;
        CurrentRole = role;
    }
}

internal static class ApiClientService
{
    public static HttpClient Client { get; } = new()
    {
        BaseAddress = new Uri("https://localhost:7122/api/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    private sealed record LoginResult(string Token, string Role);

    public static async Task<bool> LoginAsync(string username, string password)
    {
        using var response = await Client.PostAsJsonAsync("auth/login", new { username, password });
        if (response.StatusCode == HttpStatusCode.Unauthorized) return false;
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResult>();
        if (string.IsNullOrWhiteSpace(login?.Token) || string.IsNullOrWhiteSpace(login.Role))
            throw new InvalidDataException("Phản hồi đăng nhập thiếu token hoặc quyền.");
        SessionManager.Start(login.Token, login.Role);
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return true;
    }
}
