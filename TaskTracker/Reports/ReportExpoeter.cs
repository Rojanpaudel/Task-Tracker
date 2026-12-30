using System.Text;
using TaskTracker.Models;
namespace TaskTracker.Reports;

public static class ReportExporter
{
    // Writes a CSV of overdue and upcoming tasks and returns the number of rows.
    public static int Export(IEnumerable<TaskItem> tasks, string path, DateTime today,
    int upcomingDays = 7)
    {
        var csv = new StringBuilder("Section,Id,Title,Assignee,DueDate,Priority,Status\n");
        int rows = 0;
        foreach (TaskItem task in tasks.OrderBy(t => t.DueDate))
        {
            string? section = task.IsOverdue(today) ? "Overdue"
            : task.IsUpcoming(today, upcomingDays) ? "Upcoming"
            : null;
            if (section is null)
                continue;
            csv.Append($"{section},{task.Id},{Escape(task.Title)},{Escape(task.Assignee)},");
            csv.Append($"{task.DueDate:yyyy-MM-dd},{task.Priority},{task.Status}\n");
            rows++;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, csv.ToString());
        return rows;
    }
    // Quotes protect commas and quote marks inside a value.
    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
