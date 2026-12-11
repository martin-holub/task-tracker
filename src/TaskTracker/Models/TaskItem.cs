namespace TaskTracker.Models;


public enum WorkStatus
{
    Todo, InProgress, Done
}


public class TaskItem : IEntity
{
    public int Id {get; set;}
    public int ProjectId {get; set;}
    public int MemberId { get; set; }
    public string Title {get; set;} = string.Empty;
    public double EstimatedHours {get; set;}
    public DateOnly DueDate {get; set;} //len datum napr YYYY-MM-DD
    public WorkStatus Status {get; set;} = WorkStatus.Todo;

public override string ToString()
    =>  $"#{Id} {Status} {Title} | {EstimatedHours:F1} h, splniť do {DueDate:dd.MM.yyyy} (Projekt #{ProjectId}, priradené členovi: #{MemberId})";
}