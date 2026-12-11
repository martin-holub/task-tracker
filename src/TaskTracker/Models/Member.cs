namespace TaskTracker.Models;

public class Member : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;



    public override string ToString()
    {
        return $"#{Id} meno: {Name}";
    }
}