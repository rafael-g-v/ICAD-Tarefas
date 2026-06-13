namespace ICADTarefas.Web.Models;

public class UserModel
{
    public int    Id       { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class UserCreateModel
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
}

public class UserUpdateModel
{
    public string  FullName { get; set; } = string.Empty;
    public string? Password { get; set; }
}
