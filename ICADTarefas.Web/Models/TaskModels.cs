namespace ICADTarefas.Web.Models;

public class TaskModel
{
    public int      Id                  { get; set; }
    public string   Title               { get; set; } = string.Empty;
    public string   Description         { get; set; } = string.Empty;
    public DateTime DueDate             { get; set; }
    public int      ResponsibleUserId   { get; set; }
    public string   ResponsibleUserName { get; set; } = string.Empty;
    public string   Difficulty          { get; set; } = string.Empty;
    public bool     IsCompleted         { get; set; }
}

public class TaskCreateModel
{
    public string   Title             { get; set; } = string.Empty;
    public string   Description       { get; set; } = string.Empty;
    public DateTime DueDate           { get; set; } = DateTime.Today.AddDays(7);
    public int      ResponsibleUserId { get; set; }
    public string   Difficulty        { get; set; } = string.Empty;
}

public class TaskUpdateModel
{
    public string   Title             { get; set; } = string.Empty;
    public string   Description       { get; set; } = string.Empty;
    public DateTime DueDate           { get; set; }
    public int      ResponsibleUserId { get; set; }
    public string   Difficulty        { get; set; } = string.Empty;
    public bool     IsCompleted       { get; set; }
}
