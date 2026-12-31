using TaskTracker.Models;
namespace TaskTracker.Algorithms;
// STRATEGY PATTERN: every way of sorting follows this same contract.
public interface ISortStrategy
{
    string Name { get; }
    List<TaskItem> Sort(IEnumerable<TaskItem> tasks);
}