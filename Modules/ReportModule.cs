using System.Linq;
using SocTaskManager.Models;

namespace SocTaskManager.Modules;

public interface IReportModule
{
    void ShowReport(List<SocTask> tasks);
}

public class ReportModule : IReportModule
{
    public void ShowReport(List<SocTask> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }

        int high = tasks.Count(t => t.Priority == "высокий");
        int medium = tasks.Count(t => t.Priority == "средний");
        int low = tasks.Count(t => t.Priority == "низкий");

        Console.WriteLine($"Всего задач: {tasks.Count}");
        Console.WriteLine($"Высокий приоритет: {high}");
        Console.WriteLine($"Средний приоритет: {medium}");
        Console.WriteLine($"Низкий приоритет: {low}");
        int completed = tasks.Count(t => t.IsCompleted);
        int open = tasks.Count - completed;

        int overdue = tasks.Count(t =>
        !t.IsCompleted &&
        t.DueDate != DateTime.MinValue &&
        t.DueDate.Date < DateTime.Today);

        Console.WriteLine($"Выполнено: {completed}");
        Console.WriteLine($"Открыто: {open}");
        Console.WriteLine($"Из них просрочено: {overdue}");
    }
}