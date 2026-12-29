namespace TaskTracker.Models;

public class FeatureTask : TaskItem
{
    public string RequestedBy { get; set; } = string.Empty;
    public override string Category => "Feature";
    public override string GetExtraInfo() => $"Requested by: {RequestedBy}";
}