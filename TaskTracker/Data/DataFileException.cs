namespace TaskTracker.Data;

public class DataFileException : Exception
{
    public DataFileException(string message, Exception inner) : base(message, inner)
    {
    }
}