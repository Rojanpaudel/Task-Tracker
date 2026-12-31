using TaskTracker.Models;
namespace TaskTracker.Algorithms;
// Uses .NET's own List.Sort, to compare with the manual version.
public class BuiltInSortStrategy : ISortStrategy
{
    private readonly Comparison<TaskItem> _compare;
    public BuiltInSortStrategy(Comparison<TaskItem> compare)
    {
        _compare = compare;
    }
    public string Name => "Built-in List.Sort";
    public List<TaskItem> Sort(IEnumerable<TaskItem> tasks)
    {
        List<TaskItem> list = tasks.ToList();
        list.Sort(_compare);
        return list;
    }
