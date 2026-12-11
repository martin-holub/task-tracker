namespace TaskTracker.Models;

public class Project : IEntity
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public double BudgetHours {get; set;}


    public override string ToString()
    {
        return $"#{Id} {Name} naplanovane hodiny: {BudgetHours:F1}";
    }
}