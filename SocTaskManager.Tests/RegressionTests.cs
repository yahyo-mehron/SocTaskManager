using SocTaskManager.Models;
using SocTaskManager.Modules;
using System.Text.Json;
using Xunit;

namespace SocTaskManager.Tests;

public class RegressionTests
{
    [Theory]
    [InlineData("")]
    [InlineData("192.0.2.15")]
    [InlineData("2001:db8::1")]
    public void Registration_RetriesInvalidFields_ThenRecordsHost(string ip)
    {
        var input = new StringReader(
            $"  \n RDP \nTest\nвысокий\n31.02.2026\n\n3\n99\n4\n999.999.999.999\n{ip}\nLAB-01\n");

        var task = new InputModule().ReadTask(input, TextWriter.Null);

        Assert.NotNull(task);
        Assert.Equal("RDP", task.Title);
        Assert.Equal("Test", task.Description);
        Assert.Equal(ip, task.SourceIp);
        Assert.Equal("LAB-01", task.Hostname);
        Assert.Equal(TimeSpan.Zero, task.DetectedAt?.Offset);
        Assert.Equal(IncidentStatus.New, task.Status);
        Assert.Equal(IncidentSeverity.Critical, task.Severity);
    }

    [Theory]
    [InlineData("")]
    [InlineData("RDP\n\n")]
    [InlineData("RDP\n\nнизкий\n\n3\n4\n\n")]
    public void EndOfInput_CancelsRegistration(string lines)
    {
        var task = new InputModule()
            .ReadTask(new StringReader(lines), TextWriter.Null);

        Assert.Null(task);
    }

    [Theory]
    [InlineData(true, IncidentStatus.Resolved)]
    [InlineData(false, IncidentStatus.New)]
    public void LegacyRecords_AppearInTheRightFilter(
        bool completed, IncidentStatus expected)
    {
        var task = new SocTask { IsCompleted = completed };

        var copy = JsonSerializer.Deserialize<SocTask>(
            JsonSerializer.Serialize(task))!;

        Assert.Single(
            new SearchModule().FilterByStatus(
                new List<SocTask> { copy }, expected));

        Assert.Equal(completed, copy.IsCompleted);
    }

    [Fact]
    public void Status_OverridesLegacyFlag_WhenReopened()
    {
        var task = new SocTask
        {
            Status = IncidentStatus.FalsePositive,
            IsCompleted = false
        };

        Assert.True(task.IsCompleted);

        task.Status = IncidentStatus.Investigating;

        Assert.False(task.IsCompleted);
    }

    [Fact]
    public void Save_MissingParent_ReturnsFalse()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString(),
            "tasks.json");

        Assert.False(
            new StorageModule(path).TrySave(new List<SocTask>()));
    }
}