namespace TaskTracker.Models;

public class BugTask : TaskItem
{
    public string StepsToReproduce { get; set; } = string.Empty;
    public override string Category => "Bug";
    public override string GetExtraInfo() => $"Steps: {StepsToReproduce}";
}