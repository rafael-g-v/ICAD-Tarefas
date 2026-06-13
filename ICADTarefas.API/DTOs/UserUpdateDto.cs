namespace ICADTarefas.API.DTOs;
public class UserUpdateDto
{
    public string  FullName { get; set; } = string.Empty;
    public string? Password { get; set; }
}
