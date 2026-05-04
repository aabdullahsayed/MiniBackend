namespace MiniBackend.Core.Enum;

public class Todo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string title { get; set;} 
    public bool IsDone { get; set;}
    public Guid UserId { get; set;}
}