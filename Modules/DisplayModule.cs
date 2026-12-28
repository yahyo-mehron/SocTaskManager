using SocTaskManager.Models;

namespace SocTaskManager.Modules;

public class DisplayModule
{
    public void ShowIncidents(List<SocTask> tasks)
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("Инциденты не найдены.");
            return;
        }

        Console.WriteLine($"Найдено: {tasks.Count}");

        foreach (var task in tasks)
        {
            var status = task.Status ??
                (task.IsCompleted
                    ? IncidentStatus.Resolved
                    : IncidentStatus.New);

            string dueDate = task.DueDate == DateTime.MinValue
                ? "Не указан"
                : task.DueDate.ToString("dd.MM.yyyy");

            Console.WriteLine("--------------------------");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Название: {task.Title}");
            Console.WriteLine($"Описание: {task.Description}");
            Console.WriteLine($"Приоритет: {task.Priority}");
            Console.WriteLine($"Категория: {task.Category}");
            Console.WriteLine($"Критичность: {task.Severity}");
            Console.WriteLine($"Статус: {status}");
            Console.WriteLine($"IP: {task.SourceIp}");
            Console.WriteLine($"Хост: {task.Hostname}");
            Console.WriteLine($"Срок: {dueDate}");
            Console.WriteLine($"Регистрация: {task.DetectedAt?.ToString("dd.MM.yyyy HH:mm:ss zzz") ?? "Не указано"}");
        }
    }
}