using Microsoft.JSInterop;

namespace ICADTarefas.Web.Services;

public class AuthStateService
{
    public string Token    { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);
    public bool IsAdmin => Username == "admin";

    private Task? _initTask;

    public void SetAuth(string token, string username, string fullName)
    {
        Token    = token;
        Username = username;
        FullName = fullName;
    }

    public void Logout()
    {
        Token = string.Empty; Username = string.Empty; FullName = string.Empty;
        _initTask = null;
    }

    public Task EnsureInitializedAsync(IJSRuntime js)
    {
        _initTask ??= RestoreFromStorageAsync(js);
        return _initTask;
    }

    private async Task RestoreFromStorageAsync(IJSRuntime js)
    {
        if (IsAuthenticated) return;
        try
        {
            var token    = await js.InvokeAsync<string?>("localStorage.getItem", "icad_token");
            var username = await js.InvokeAsync<string?>("localStorage.getItem", "icad_username");
            var fullname = await js.InvokeAsync<string?>("localStorage.getItem", "icad_fullname");
            if (!string.IsNullOrEmpty(token))
                SetAuth(token, username ?? string.Empty, fullname ?? string.Empty);
        }
        catch { }
    }
}
