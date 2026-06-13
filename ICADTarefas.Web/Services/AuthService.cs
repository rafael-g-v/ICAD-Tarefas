using ICADTarefas.Web.Models;
using System.Net.Http.Json;

namespace ICADTarefas.Web.Services;

public class AuthService
{
    private readonly IHttpClientFactory _factory;
    public AuthService(IHttpClientFactory factory) => _factory = factory;

    public async Task<LoginResponse?> LoginAsync(string username, string password)
    {
        var client = _factory.CreateClient("API");
        var response = await client.PostAsJsonAsync("api/auth/login",
            new LoginRequest { Username = username, Password = password });
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LoginResponse>();
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(string username, string fullName, string password)
    {
        var client = _factory.CreateClient("API");
        var response = await client.PostAsJsonAsync("api/auth/register",
            new { Username = username, FullName = fullName, Password = password });
        if (response.IsSuccessStatusCode) return (true, null);
        try
        {
            var err = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return (false, err?.Message ?? "Erro ao criar conta.");
        }
        catch { return (false, "Erro ao criar conta."); }
    }
}
