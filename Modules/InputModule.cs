using SocTaskManager.Models;
using System.Net;
using System.Globalization;
namespace SocTaskManager.Modules;

public class InputModule
{
    public SocTask ReadTask()
    {
        SocTask task = new SocTask();

        Console.Write("Название задачи: ");
        task.Title = Console.ReadLine() ?? string.Empty;

        Console.Write("Описание задачи: ");
        task.Description = Console.ReadLine() ?? string.Empty;
        
        while (true)
        {
            Console.Write("Приоритет задачи (низкий, средний, высокий): ");

            string priority = (Console.ReadLine() ?? string.Empty)
                .Trim().ToLowerInvariant();

            if (priority == "низкий" || priority == "средний" || priority == "высокий")
            {
                task.Priority = priority;
                break;
            }

            Console.WriteLine("Ошибка! Введите правильный приоритет.");
        }
        while (true)
{
    Console.Write("Срок (дд.мм.гггг, Enter — без срока): ");
    string? dateInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(dateInput))
        break;

    if (DateTime.TryParseExact(dateInput.Trim(), "dd.MM.yyyy",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
        && date != DateTime.MinValue)
    {
        task.DueDate = date;
        break;
    }

    Console.WriteLine("Проверь дату. Пример: 25.12.2026");
}
    Console.WriteLine("\nКатегория инцидента:");

    var categories = Enum.GetValues<IncidentCategory>();

    for (int i = 0; i < categories.Length; i++)
    {
        Console.WriteLine($"{i+1}. {categories[i]}");
    }
    
    while (true)
    {
     Console.Write("Выберите категорию : ");
     string? categoryInput = Console.ReadLine();

     if (categoryInput == null)
       break;

        if (int.TryParse(categoryInput, out int categoryIndex) &&
            categoryIndex >= 1 && categoryIndex <= categories.Length)
            {
                task.Category = categories[categoryIndex - 1];
                break;
            }

        Console.WriteLine("Ошибка! Введите правильный номер категории.");

    }

    Console.WriteLine("\nУровень критичности:");

var severities = Enum.GetValues<IncidentSeverity>();

for (int i = 0; i < severities.Length; i++)
{
    Console.WriteLine($"{i + 1}. {severities[i]}");
}

while (true)
{
    Console.Write("Выберите уровень критичности: ");
    string? severityInput = Console.ReadLine();

    if (severityInput == null)
        break;

    if (int.TryParse(severityInput, out int index) &&
        index >= 1 && index <= severities.Length)
    {
        task.Severity = severities[index - 1];
        break;
    }

    Console.WriteLine("Некорректный уровень критичности.");
} 
    while (true)
{
    Console.Write("IP-адрес источника: ");
    string? ipInput = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(ipInput))
        break;

    if (IPAddress.TryParse(ipInput, out IPAddress? address)
        && (ipInput.Contains(':') || address.ToString() == ipInput))
    {
        task.SourceIp = address.ToString();
        break;
    }

    Console.WriteLine("Ошибка! Некорректный IP-адрес.");
    Console.Write("Введите имя хоста: ");
    task.Hostname = Console.ReadLine()?.Trim() ?? string.Empty;
    task.DetectedAt = DateTimeOffset.UtcNow;
    task.Status = IncidentStatus.New;
} 
    
        return task;
    }
} 
