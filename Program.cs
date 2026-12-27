using SocTaskManager.Models;
using SocTaskManager.Modules;

InputModule input = new InputModule();

StorageModule storage = new StorageModule();
IReportModule report = new ReportModule();
List<SocTask>? tasks = storage.Load();

if (tasks == null)
{
    Console.WriteLine("Проверь tasks.json. Не удалось прочитать список задач.");
    return;
}

while (true)
{
    Console.WriteLine("\n=== SOC Task Manager ===");
    Console.WriteLine("1. Добавить задачу");
    Console.WriteLine("2. Показать все задачи");
    Console.WriteLine("3. Отчёт по задачам");
    Console.WriteLine("4. Изменить статус инцидента");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string? choice = Console.ReadLine();

    if (choice == "0" || choice == null)
    {
        break;
    }
    else if (choice == "1")
    {
        SocTask task = input.ReadTask();

        task.Id = tasks.Count + 1;
        tasks.Add(task);
        storage.Save(tasks);

        Console.WriteLine("Задача добавлена!");
    }
    else if (choice == "2")
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
        }

       foreach (SocTask task in tasks)
{
    Console.WriteLine($"ID: {task.Id}");
    Console.WriteLine($"Название: {task.Title}");
    Console.WriteLine($"Описание: {task.Description}");
    Console.WriteLine($"Приоритет: {task.Priority}");
    Console.WriteLine($"Категория: {task.Category}");
    Console.WriteLine($"Критичность: {task.Severity?.ToString() ?? "Не указана"}");

    var status = task.Status ??
        (task.IsCompleted ? IncidentStatus.Resolved : IncidentStatus.New);

    Console.WriteLine($"Статус: {status}");

    string dueDate = task.DueDate == DateTime.MinValue
        ? "не указан"
        : task.DueDate.ToString("dd.MM.yyyy");

    Console.WriteLine($"Срок: {dueDate}");
    Console.WriteLine($"IP источника: {task.SourceIp}");
    Console.WriteLine($"Хост: {task.Hostname}");
    Console.WriteLine($"Время регистрации: {task.DetectedAt?.ToString("dd.MM.yyyy HH:mm:ss zzz") ?? "Не указано"}");
    Console.WriteLine("---------------------");
}
    }
    else if (choice == "3")
    {
        report.ShowReport(tasks);
    }
    else if (choice == "4")
    {
        Console.Write("Введите ID инцидента: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID.");
            continue;
        }

        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            Console.WriteLine("Инцидент не найден.");
            continue;
        }

        var statuses = Enum.GetValues<IncidentStatus>();

        Console.WriteLine("Выберите новый статус:");

        for (int i = 0; i < statuses.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {statuses[i]}");
        }

        if (int.TryParse(Console.ReadLine(), out int number)
            && number >= 1 && number <= statuses.Length)
        {
            task.Status = statuses[number - 1];

            task.IsCompleted =
                task.Status == IncidentStatus.Resolved ||
                task.Status == IncidentStatus.FalsePositive;

            storage.Save(tasks);

            Console.WriteLine($"Статус изменён на {task.Status}");
        }
        else
        {
            Console.WriteLine("Некорректный статус.");
        }
    }
    else
    {
        Console.WriteLine("Неизвестная команда!");
    }
}