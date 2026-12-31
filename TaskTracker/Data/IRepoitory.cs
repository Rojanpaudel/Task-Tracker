namespace TaskTracker.Data;
// REPOSITORY PATTERN: the rest of the program only knows "load" and "save".
public interface IRepository<T>
{
    List<T> Load();
    void Save(IEnumerable<T> items);
}