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

    public List<SocTask>? Load()
    {
        if (!File.Exists(FileName))
            return new List<SocTask>();

        try
        {
            string json = File.ReadAllText(FileName);

            return JsonSerializer.Deserialize<List<SocTask>>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}