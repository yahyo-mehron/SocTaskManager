using SocTaskManager.Models;
using SocTaskManager.Modules;
using Xunit;

namespace SocTaskManager.Tests;

public class StorageModuleTests : IDisposable
{
    private readonly string filePath;
    private readonly StorageModule storage;

    public StorageModuleTests()
    {
        filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.json");

        storage = new StorageModule(filePath);
    }

    [Fact]
    public void SaveAndLoad_PreservesIncident()
    {
        var tasks = new List<SocTask>
        {
            new SocTask
            {
                Id = 1,
                Title = "Brute Force",
                SourceIp = "192.168.1.10",
                Severity = IncidentSeverity.Critical
            }
        };

        storage.Save(tasks);

        var loaded = storage.Load();

        Assert.NotNull(loaded);

        var incident = Assert.Single(loaded);

        Assert.Equal(1, incident.Id);
        Assert.Equal("Brute Force", incident.Title);
        Assert.Equal("192.168.1.10", incident.SourceIp);
        Assert.Equal(IncidentSeverity.Critical, incident.Severity);
    }

    [Fact]
    public void Load_MissingFile_ReturnsEmptyList()
    {
        var result = storage.Load();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Load_InvalidJson_ReturnsNull()
    {
        File.WriteAllText(filePath, "{invalid json}");

        var result = storage.Load();

        Assert.Null(result);
    }

    [Fact]
    public void SaveAndLoad_PreservesAuditHistory()
    {
        var audit = new AuditModule();

        var task = new SocTask
        {
            Id = 1,
            Title = "Suspicious RDP Login",
            Status = IncidentStatus.New,
            Severity = IncidentSeverity.Critical
        };

        audit.AddEntry(task, "Created", "Incident registered");

        task.Status = IncidentStatus.Investigating;

        audit.AddEntry(task, "StatusChanged",
            "New -> Investigating");

        storage.Save(new List<SocTask> { task });

        var newStorage = new StorageModule(filePath);
        var loaded = newStorage.Load();

        Assert.NotNull(loaded);

        var incident = Assert.Single(loaded);

        Assert.Equal(IncidentStatus.Investigating, incident.Status);
        Assert.Equal(2, incident.History.Count);
        Assert.Equal("Created", incident.History[0].Action);
        Assert.Equal("StatusChanged", incident.History[1].Action);
        Assert.Equal("New -> Investigating", incident.History[1].Details);
        Assert.Equal(task.History[0].Timestamp, incident.History[0].Timestamp);
    }
    public void Dispose()
    {
        File.Delete(filePath);
        File.Delete(filePath + ".tmp");
    }
}