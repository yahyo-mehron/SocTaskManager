using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using SocTaskManager.Models;

namespace SocTaskManager.Modules;

public class StorageModule
{
    private readonly string FileName;

    public StorageModule(string fileName = "tasks.json")
    {
        FileName = fileName;
    }
    public void Save(List<SocTask> tasks)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(
                UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
        };

        string json = JsonSerializer.Serialize(tasks, options);

        File.WriteAllText(FileName + ".tmp", json);
        File.Move(FileName + ".tmp", FileName, overwrite: true);
    }

    public bool TrySave(List<SocTask> tasks)
    {
        try
        {
            Save(tasks);
            return true;
        }
        catch (Exception ex) when
            (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
    public List<SocTask>? Load()
    {
        try
        {
            string json = File.ReadAllText(FileName);

            var tasks = JsonSerializer.Deserialize<List<SocTask>>(json);

            if (tasks == null)
                return null;

            var ids = new HashSet<int>();

            foreach (var task in tasks)
            {
                if (task == null || task.Id <= 0 || !ids.Add(task.Id))
                    return null;

                task.History ??= new();

                if (task.History.Any(entry => entry == null))
                    return null;
            }

            return tasks;
        }
        catch (FileNotFoundException)
        {
            return new List<SocTask>();
        }
        catch (Exception ex) when
            (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
