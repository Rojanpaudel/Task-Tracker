using TaskTracker.Algorithms;
using TaskTracker.Data;
using TaskTracker.Logging;
using TaskTracker.Models;
namespace TaskTracker.Services;
// The business rules live here. There is no Console code in this class,
// which is why it can be unit tested.
public class TaskService
{
    private readonly IRepository<TaskItem> _repository;
    private readonly ILogger _logger;
    private readonly List<TaskItem> _tasks = new(); // always kept sorted by ID
    public TaskService(IRepository<TaskItem> repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
        LoadTasks();
    }
    public IReadOnlyList<TaskItem> Tasks => _tasks.AsReadOnly();
    public string? LoadWarning { get; private set; }
    public int NextId() => _tasks.Count == 0 ? 1 : _tasks[^1].Id + 1;
    public void Add(TaskItem task)
    {
        if (FindById(task.Id) is not null)
            throw new DuplicateTaskException(task.Id);
        Insert(task);
        Save();
        _logger.Info($"Created task #{task.Id} '{task.Title}' for {task.Assignee}");
    }
    public TaskItem? FindById(int id) => TaskSearch.BinarySearchById(_tasks, id);
    public List<TaskItem> Search(string keyword) => TaskSearch.LinearSearch(_tasks, keyword);
    public List<TaskItem> Sort(ISortStrategy strategy) => strategy.Sort(_tasks);
    public bool UpdateStatus(int id, WorkStatus status)
    {
        TaskItem? task = FindById(id);
        if (task is null)
            return false;
        WorkStatus old = task.Status;
        task.Status = status;
        Save();
        _logger.Info($"Task #{id} status changed from {old} to {status}");
        return true;
    }
    public bool UpdateDetails(int id, string assignee, DateTime dueDate, TaskPriority priority)
    {
        TaskItem? task = FindById(id);
        if (task is null)
            return false;
        task.Assignee = assignee;
        task.DueDate = dueDate;
        task.Priority = priority;
        Save();
        _logger.Info($"Task #{id} details updated");
        return true;
    }
    private void LoadTasks()
    {
        try
        {
            foreach (TaskItem task in _repository.Load())
            {
                if (FindById(task.Id) is null)
                    Insert(task);
                else
                    _logger.Error($"Skipped duplicate task ID {task.Id} in the data file");
            }
            _logger.Info($"Loaded {_tasks.Count} task(s)");
        }
        catch (DataFileException ex)
        {
            LoadWarning = ex.Message;
            _logger.Error(ex.Message);
        }
    }
    private void Insert(TaskItem task)
    {
        int index = _tasks.FindIndex(existing => existing.Id > task.Id);
        if (index < 0)
            _tasks.Add(task);
        else
            _tasks.Insert(index, task);
    }
    private void Save() => _repository.Save(_tasks);
}