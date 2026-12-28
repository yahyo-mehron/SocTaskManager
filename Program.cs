using SocTaskManager.Models;
using SocTaskManager.Modules;

InputModule input = new InputModule();
DisplayModule display = new DisplayModule();
SearchModule search = new SearchModule();
AuditModule audit = new AuditModule();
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
    Console.WriteLine("5. Поиск инцидентов");
    Console.WriteLine("6. Фильтр по критичности");
    Console.WriteLine("7. Фильтр по статусу");
    Console.WriteLine("8. История инцидента");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    string? choice = Console.ReadLine();

    if (choice == "0" || choice == null)
    {
        break;
    }
    else if (choice == "1")
    {
        SocTask? task = input.ReadTask();

        if (task == null)
        {
            Console.WriteLine("Ввод завершён. Инцидент не создан.");
            break;
        }

        int maxId = tasks.Count == 0 ? 0 : tasks.Max(t => t.Id);

        if (maxId == int.MaxValue)
        {
            Console.WriteLine("Нет свободного следующего ID.");
            continue;
        }

        task.Id = maxId + 1;

        audit.AddEntry(task, "Created", "Incident registered");

        tasks.Add(task);
        if (!storage.TrySave(tasks))
        {
            Console.Error.WriteLine("Не удалось сохранить tasks.json.");
            Environment.ExitCode = 1;
            return;
        }

        Console.WriteLine("Задача добавлена!");
    }
    else if (choice == "2")
    {
        display.ShowIncidents(tasks);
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
            var oldStatus = task.EffectiveStatus;

            var newStatus = statuses[number - 1];

            if (oldStatus == newStatus)
            {
                Console.WriteLine("Этот статус уже установлен.");
                continue;
            }

            task.Status = newStatus;

            audit.AddEntry(task, "StatusChanged",
                $"{oldStatus} -> {newStatus}");

            if (!storage.TrySave(tasks))
            {
                Console.Error.WriteLine("Не удалось сохранить tasks.json.");
                Environment.ExitCode = 1;
                return;
            }

            Console.WriteLine($"Статус изменён на {task.Status}");
        }
        else
        {
            Console.WriteLine("Некорректный статус.");
        }
    }
    else if (choice == "5")
    {
        Console.Write("Введите IP, hostname или название: ");
        string query = Console.ReadLine() ?? string.Empty;

        var results = search.Search(tasks, query);

        display.ShowIncidents(results);
    }
    else if (choice == "6")
    {
        var severities = Enum.GetValues<IncidentSeverity>();

        for (int i = 0; i < severities.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {severities[i]}");
        }

        Console.Write("Выберите критичность: ");

        if (int.TryParse(Console.ReadLine(), out int number)
            && number >= 1 && number <= severities.Length)
        {
            var results = search.FilterBySeverity(
    tasks, severities[number - 1]);

            display.ShowIncidents(results);
            Console.WriteLine($"Найдено: {results.Count}");

            foreach (var task in results)
            {
                Console.WriteLine(
                    $"[{task.Id}] {task.Title} | {task.Severity} | {task.Status}");
            }
        }
        else
        {
            Console.WriteLine("Некорректный выбор.");
        }
    }
    else if (choice == "7")
    {
        var statuses = Enum.GetValues<IncidentStatus>();

        for (int i = 0; i < statuses.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {statuses[i]}");
        }

        Console.Write("Выберите статус: ");

        if (int.TryParse(Console.ReadLine(), out int number)
            && number >= 1 && number <= statuses.Length)
        {
            var results = search.FilterByStatus(
    tasks, statuses[number - 1]);

            display.ShowIncidents(results);

            

            foreach (var task in results)
            {
                Console.WriteLine(
                    $"[{task.Id}] {task.Title} | {task.Severity} | {task.Status}");
            }
        }
        else
        {
            Console.WriteLine("Некорректный выбор.");
        }
    }


 else if (choice == "8")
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

    audit.ShowHistory(task);
}

    else
    {
        Console.WriteLine("Неизвестная команда!");
    }
}
