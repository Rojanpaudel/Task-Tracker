namespace TaskTracker.Services;

public class DuplicateTaskException : Exception
{
    public DuplicateTaskException(int id) : base($"A task with ID {id} already exists.")
    {
    }
}