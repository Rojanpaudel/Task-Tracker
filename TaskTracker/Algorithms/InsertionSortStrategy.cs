using TaskTracker.Models;
namespace TaskTracker.Algorithms;
// Manual insertion sort. Worst case O(n^2), good for small lists.
public class InsertionSortStrategy : ISortStrategy
{
    private readonly Comparison<TaskItem> _compare;
    public InsertionSortStrategy(Comparison<TaskItem> compare)
    {
        _compare = compare;
    }
    public string Name => "Manual insertion sort";
    public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
    {
        List<TaskItem> list = tasks.ToList(); // copy, so the original is untouched
        for (int i = 1; i < list.Count; i++)
        {
            TaskItem current = list[i];
            int j = i - 1;
            // Shift bigger items one place to the right.
            while (j >= 0 && _compare(list[j], current) > 0)
            {
                list[j + 1] = list[j];
                j--;
            }
            list[j + 1] = current;
        }
        return list;
    }
}