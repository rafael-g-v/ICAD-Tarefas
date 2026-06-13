using ICADTarefas.Web.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ICADTarefas.Web.Services;

public class TaskApiService
{
    private readonly IHttpClientFactory _factory;
    private readonly AuthStateService   _auth;

    public TaskApiService(IHttpClientFactory factory, AuthStateService auth)
    { _factory = factory; _auth = auth; }

    private HttpClient Client()
    {
        var c = _factory.CreateClient("API");
        if (!string.IsNullOrEmpty(_auth.Token))
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _auth.Token);
        return c;
    }

    public async Task<List<TaskModel>> GetTasksAsync(string? search = null)
    {
        var url = "api/tasks";
        if (!string.IsNullOrWhiteSpace(search)) url += $"?search={Uri.EscapeDataString(search)}";
        return await Client().GetFromJsonAsync<List<TaskModel>>(url) ?? new();
    }

    public async Task<TaskModel?> GetTaskAsync(int id)
        => await Client().GetFromJsonAsync<TaskModel>($"api/tasks/{id}");

    public async Task CreateTaskAsync(TaskCreateModel m)
    { (await Client().PostAsJsonAsync("api/tasks", m)).EnsureSuccessStatusCode(); }

    public async Task UpdateTaskAsync(int id, TaskUpdateModel m)
    { (await Client().PutAsJsonAsync($"api/tasks/{id}", m)).EnsureSuccessStatusCode(); }

    public async Task DeleteTaskAsync(int id)
    { (await Client().DeleteAsync($"api/tasks/{id}")).EnsureSuccessStatusCode(); }

    public async Task ToggleTaskAsync(int id)
    { (await Client().PatchAsync($"api/tasks/{id}/toggle", null)).EnsureSuccessStatusCode(); }
}
