using System.Text.Json.Serialization;
namespace TaskTracker.Models;
// Base class for every task. It is abstract, so you can only create
// a FeatureTask or a BugTask, never a plain TaskItem.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
[JsonDerivedType(typeof(BugTask), "bug")]
public abstract class TaskItem
{
    private string _title = string.Empty;
    private string _assignee = string.Empty;
    public int Id { get; set; }
    public string Title
    {
        get => _title;
        set => _title = Require(value, "Title");
    }
    public string Assignee
    {
        get => _assignee;
        set => _assignee = Require(value, "Assignee");
    }
    public DateTime DueDate { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public WorkStatus Status { get; set; } = WorkStatus.ToDo;
    [JsonIgnore]
    public abstract string Category { get; }
    // Each child class answers this in its own way (polymorphism).
    public abstract string GetExtraInfo();
    public bool IsOverdue(DateTime today) =>
    Status != WorkStatus.Done && DueDate.Date < today.Date;
    public bool IsUpcoming(DateTime today, int days) =>
    Status != WorkStatus.Done
    && DueDate.Date >= today.Date
    && DueDate.Date <= today.Date.AddDays(days);
    public override string ToString() =>
    $"#{Id} [{Category}] {Title} | {Assignee} | due {DueDate:yyyy-MM-dd} " +
    $"| {Priority} | {Status} | {GetExtraInfo()}";
    private static string Require(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{field} cannot be empty.");
        return value.Trim();
    }
}
