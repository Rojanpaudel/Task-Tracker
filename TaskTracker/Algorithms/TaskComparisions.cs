using TaskTracker.Models;
namespace TaskTracker.Algorithms;

public static class TaskComparisons
{
    // Earliest deadline first. Equal dates are ordered by ID.
    public static int ByDueDate(TaskItem a, TaskItem b)
    {
        int result = a.DueDate.CompareTo(b.DueDate);
        return result != 0 ? result : a.Id.CompareTo(b.Id);
    }
    // Critical first (b is compared with a). Equal priorities are ordered by ID.
    public static int ByPriority(TaskItem a, TaskItem b)
    {
        int result = b.Priority.CompareTo(a.Priority);
        return result != 0 ? result : a.Id.CompareTo(b.Id);
    }
}