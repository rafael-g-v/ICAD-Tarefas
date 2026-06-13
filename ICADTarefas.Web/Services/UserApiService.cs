using ICADTarefas.Web.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ICADTarefas.Web.Services;

public class UserApiService
{
    private readonly IHttpClientFactory _factory;
    private readonly AuthStateService   _auth;

    public UserApiService(IHttpClientFactory factory, AuthStateService auth)
    { _factory = factory; _auth = auth; }

    private HttpClient Client()
    {
        var c = _factory.CreateClient("API");
        if (!string.IsNullOrEmpty(_auth.Token))
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _auth.Token);
        return c;
    }

    public async Task<List<UserModel>> GetUsersAsync()
        => await Client().GetFromJsonAsync<List<UserModel>>("api/users") ?? new();

    public async Task<UserModel?> GetUserAsync(int id)
        => await Client().GetFromJsonAsync<UserModel>($"api/users/{id}");

    public async Task CreateUserAsync(UserCreateModel m)
    {
        var res = await Client().PostAsJsonAsync("api/users", m);
        if (!res.IsSuccessStatusCode)
        {
            var err = await res.Content.ReadFromJsonAsync<ErrorResponse>();
            throw new Exception(err?.Message ?? "Erro ao criar usuário.");
        }
    }

    public async Task UpdateUserAsync(int id, UserUpdateModel m)
    { (await Client().PutAsJsonAsync($"api/users/{id}", m)).EnsureSuccessStatusCode(); }

    public async Task DeleteUserAsync(int id)
    {
        var res = await Client().DeleteAsync($"api/users/{id}");
        if (!res.IsSuccessStatusCode)
        {
            var err = await res.Content.ReadFromJsonAsync<ErrorResponse>();
            throw new Exception(err?.Message ?? "Erro ao excluir usuário.");
        }
    }
}
