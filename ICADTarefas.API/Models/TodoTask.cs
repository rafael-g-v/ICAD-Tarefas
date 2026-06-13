namespace ICADTarefas.API.Models;

public class TodoTask
{
    public int      Id                { get; set; }
    public string   Title             { get; set; } = string.Empty;
    public string   Description       { get; set; } = string.Empty;
    public DateTime DueDate           { get; set; }
    public int      ResponsibleUserId { get; set; }
    public User?    ResponsibleUser   { get; set; }
    public string   Difficulty        { get; set; } = string.Empty;
    public bool     IsCompleted       { get; set; } = false;
}
