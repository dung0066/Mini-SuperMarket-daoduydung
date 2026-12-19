using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class SessionManager
{
    public static string JwtToken { get; private set; } = "";
    public static string CurrentRole { get; private set; } = "";
    public static string CurrentName { get; private set; } = "";
    public static string CurrentUsername { get; private set; } = "";

    public static void Start(string token, string role, string name, string username = "")
    {
        JwtToken = token;
        CurrentRole = role;
        CurrentName = name;
        CurrentUsername = username;
    }
}

internal enum LoginStatus { Accepted, Rejected, Locked, WrongServer }

internal static class ApiClientService
{
    private const string DefaultAddress = "https://localhost:7248/api/";

    public static HttpClient Client { get; } = new()
    {
        BaseAddress = Uri.TryCreate(Environment.GetEnvironmentVariable("NGOCMAI_API_BASE_URL"),
            UriKind.Absolute, out var address) ? address : new Uri(DefaultAddress),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public static void Logout()
    {
        SessionManager.Start(string.Empty, string.Empty, string.Empty);
        Client.DefaultRequestHeaders.Authorization = null;
    }

    private sealed record ServerStatus(string Service, int Protocol);
    private sealed record LoginResult(string Token, string Role, string? FullName);
    private sealed record LoginFailure(string? Code);

    public static async Task<LoginStatus> LoginAsync(string username, string password, CancellationToken cancellationToken)
    {
        // Xác nhận đúng dịch vụ trước khi gửi mật khẩu.
        using var health = await Client.GetAsync("status", cancellationToken);
        if (!health.IsSuccessStatusCode || health.Content.Headers.ContentType?.MediaType != "application/json")
            return LoginStatus.WrongServer;
        var status = await health.Content.ReadFromJsonAsync<ServerStatus>(cancellationToken: cancellationToken);
        if (status is not { Service: "ngoc-mai-desktop", Protocol: 2 })
            return LoginStatus.WrongServer;

        using var response = await Client.PostAsJsonAsync("auth/login", new { username, password }, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            var error = await response.Content.ReadFromJsonAsync<LoginFailure>(cancellationToken: cancellationToken);
            return error?.Code == "account_locked" ? LoginStatus.Locked : LoginStatus.Rejected;
        }
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResult>(cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(login?.Token) || string.IsNullOrWhiteSpace(login.Role))
            throw new InvalidDataException("Phản hồi đăng nhập thiếu token hoặc quyền.");
        SessionManager.Start(login.Token, login.Role, login.FullName ?? username, username);
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        return LoginStatus.Accepted;
    }
}
