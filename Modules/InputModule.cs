using SocTaskManager.Models;
using System.Net;
using System.Globalization;
namespace SocTaskManager.Modules;

public class InputModule
{
    
    
       public SocTask? ReadTask() => ReadTask(Console.In, Console.Out);

    public SocTask? ReadTask(TextReader input, TextWriter output)
    {
        var task = new SocTask();

        string? Read(string prompt)
        {
            output.Write(prompt);
            return input.ReadLine()?.Trim();
        }

        while (true)
        {
            var title = Read("Введите название: ");

            if (title == null)
                return null;

            if (title.Length > 0)
            {
                task.Title = title;
                break;
            }

            output.WriteLine("Название не может быть пустым!");
        }

        var description = Read("Описание задачи: ");

        if (description == null)
            return null;

        task.Description = description;

        while (true)
        {
            var priority = Read("Приоритет задачи (низкий, средний, высокий): ")
                ?.ToLowerInvariant();

            if (priority == null)
                return null;

            if (priority is "низкий" or "средний" or "высокий")
            {
                task.Priority = priority;
                break;
            }

            output.WriteLine("Ошибка! Введите правильный приоритет.");
        }
        while (true)
        {
            var value = Read("Срок (дд.мм.гггг, Enter — без срока): ");

            if (value == null)
                return null;

            if (value.Length == 0)
                break;

            if (DateTime.TryParseExact(value, "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date)
                && date != DateTime.MinValue)
            {
                task.DueDate = date;
                break;
            }

            output.WriteLine("Проверь дату. Пример: 25.12.2026");
        }
        T? Choose<T>(string heading) where T : struct, Enum
        {
            output.WriteLine(heading);

            var options = Enum.GetValues<T>();

            for (int i = 0; i < options.Length; i++)
                output.WriteLine($"{i + 1}. {options[i]}");

            while (true)
            {
                var value = Read("Введите номер: ");

                if (value == null)
                    return null;

                if (int.TryParse(value, out int index)
                    && index >= 1 && index <= options.Length)
                    return options[index - 1];

                output.WriteLine("Некорректный номер.");
            }
        }

        var category = Choose<IncidentCategory>("Категория инцидента:");

        if (category == null)
            return null;

        task.Category = category.Value;

        task.Severity = Choose<IncidentSeverity>("Уровень критичности:");

        if (task.Severity == null)
            return null;
    
    while (true)
{
    var ip = Read("IP-адрес источника: ");

    if (ip == null)
        return null;

    if (ip.Length == 0)
        break;

    if (IPAddress.TryParse(ip, out var address)
        && (ip.Contains(':') || address.ToString() == ip))
    {
        task.SourceIp = address.ToString();
        break;
    }

output.WriteLine("Ошибка! Некорректный IP-адрес.");
}

var hostname = Read("Введите имя хоста: ");

if (hostname == null)
    return null;

task.Hostname = hostname;
task.DetectedAt = DateTimeOffset.UtcNow;
task.Status = IncidentStatus.New;

return task;
    }
}
       