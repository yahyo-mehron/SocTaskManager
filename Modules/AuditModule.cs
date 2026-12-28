using SocTaskManager.Models;

namespace SocTaskManager.Modules;

public class AuditModule
{
    public void AddEntry(SocTask task, string action, string details)
    {
        task.History.Add(new AuditEntry
        {
            Timestamp = DateTimeOffset.UtcNow,
            Action = action,
            Details = details
        });
    }

    public void ShowHistory(SocTask task)
    {
        if (task.History.Count == 0)
        {
            Console.WriteLine("История отсутствует.");
            return;
        }

        Console.WriteLine($"История инцидента #{task.Id}");

        foreach (var entry in task.History)
        {
            Console.WriteLine(
                $"[{entry.Timestamp.UtcDateTime:dd.MM.yyyy HH:mm:ss} UTC] " +
                $"{entry.Action} | {entry.Details}");
        }
    }
}