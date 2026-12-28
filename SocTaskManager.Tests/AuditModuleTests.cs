using SocTaskManager.Models;
using SocTaskManager.Modules;
using Xunit;

namespace SocTaskManager.Tests;

public class AuditModuleTests
{
    [Fact]
    public void AddEntry_AddsNewRecord()
    {
        var audit = new AuditModule();
        var task = new SocTask();

        audit.AddEntry(task, "Created", "Incident registered");

        var entry = Assert.Single(task.History);

        Assert.Equal("Created", entry.Action);
        Assert.Equal("Incident registered", entry.Details);
    }

    [Fact]
    public void AddEntry_PreservesHistory()
    {
        var audit = new AuditModule();
        var task = new SocTask();

        audit.AddEntry(task, "Created", "Incident registered");
        audit.AddEntry(task, "StatusChanged", "New -> Investigating");
        audit.AddEntry(task, "StatusChanged", "Investigating -> Resolved");

        Assert.Equal(3, task.History.Count);
        Assert.Equal("Created", task.History[0].Action);
        Assert.Equal("Investigating -> Resolved", task.History[2].Details);
    }

    [Fact]
    public void AddEntry_SetsUtcTimestamp()
    {
        var audit = new AuditModule();
        var task = new SocTask();

        var before = DateTimeOffset.UtcNow;

        audit.AddEntry(task, "Created", "Test");

        var after = DateTimeOffset.UtcNow;

        Assert.InRange(task.History[0].Timestamp, before, after);
        Assert.Equal(TimeSpan.Zero, task.History[0].Timestamp.Offset);
    }
}