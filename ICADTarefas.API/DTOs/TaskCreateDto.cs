namespace ICADTarefas.API.DTOs;
public class TaskCreateDto
{
    public string   Title             { get; set; } = string.Empty;
    public string   Description       { get; set; } = string.Empty;
    public DateTime DueDate           { get; set; }
    public int      ResponsibleUserId { get; set; }
    public string   Difficulty        { get; set; } = string.Empty;
}
