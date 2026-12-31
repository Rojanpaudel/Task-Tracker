using TaskTracker.Models;
namespace TaskTracker.Factories;
// FACTORY PATTERN: the only place that decides which class to create.
public static class TaskItemFactory
{
    public static TaskItem Create(TaskKind kind, int id, string title, string assignee,
    DateTime dueDate, TaskPriority priority, string extraInfo)
    {
        TaskItem task = kind switch
        {
            TaskKind.Feature => new FeatureTask { RequestedBy = extraInfo },
            TaskKind.Bug => new BugTask { StepsToReproduce = extraInfo },
            _ => throw new ArgumentException($"Unknown task kind: {kind}")
        };
        task.Id = id;
        task.Title = title;
        task.Assignee = assignee;
        task.DueDate = dueDate;
        task.Priority = priority;
        return task;
    }
}