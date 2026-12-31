using TaskTracker.Models;
namespace TaskTracker.Algorithms;

public static class TaskSearch
{
    // Binary search, O(log n). The list MUST already be sorted by ID.
    public static TaskItem? BinarySearchById(IReadOnlyList<TaskItem> sortedById, int id)
    {
        int low = 0;
        int high = sortedById.Count - 1;
        while (low <= high)
        {
            int middle = low + (high - low) / 2;
            if (sortedById[middle].Id == id)
                return sortedById[middle];
            if (sortedById[middle].Id < id)
                low = middle + 1;
            else
                high = middle - 1;
        }
        return null;
    }
    // Linear search, O(n). Matches part of the title or the assignee.
    public static List<TaskItem> LinearSearch(IEnumerable<TaskItem> tasks, string keyword)
    {
        var matches = new List<TaskItem>();
        foreach (TaskItem task in tasks)
        {
            if (task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || task.Assignee.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(task);
            }
        }
        return matches;
    }
