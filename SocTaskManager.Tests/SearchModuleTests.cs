using SocTaskManager.Models;
using SocTaskManager.Modules;
using Xunit;

namespace SocTaskManager.Tests;

public class SearchModuleTests
{
    [Fact]
    public void Search_ByIp_ReturnsCorrectIncident()
    {
        // Arrange — подготовка данных
        var search = new SearchModule();

        var tasks = new List<SocTask>
        {
            new SocTask
            {
                Id = 1,
                Title = "Brute Force",
                SourceIp = "192.168.1.10"
            },
            new SocTask
            {
                Id = 2,
                Title = "Phishing",
                SourceIp = "10.0.0.5"
            }
        };

        // Act — выполнение поиска
        var result = search.Search(tasks, "192.168.1.10");

        // Assert — проверка результата
        Assert.Single(result);
        Assert.Equal(1, result[0].Id);
    }

    [Theory]
    [InlineData("192.168", 1)]
    [InlineData("WIN", 1)]
    [InlineData("brute", 1)]
    [InlineData("PHISHING", 1)]
    [InlineData("Unknown", 0)]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    public void Search_DifferentQueries_ReturnsExpectedCount(
        string query, int expectedCount)
    {
        var search = new SearchModule();

        var tasks = new List<SocTask>
    {
        new SocTask
        {
            Id = 1,
            Title = "Brute Force",
            SourceIp = "192.168.1.10",
            Hostname = "WIN-SOC-01"
        },
        new SocTask
        {
            Id = 2,
            Title = "Phishing",
            SourceIp = "10.0.0.5",
            Hostname = "MAIL-01"
        }
    };

        var result = search.Search(tasks, query);

        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public void FilterBySeverity_ReturnsOnlyCritical()
    {
        var search = new SearchModule();

        var tasks = new List<SocTask>
    {
        new SocTask { Id = 1, Severity = IncidentSeverity.Critical },
        new SocTask { Id = 2, Severity = IncidentSeverity.Low },
        new SocTask { Id = 3, Severity = IncidentSeverity.Critical }
    };

        var result = search.FilterBySeverity(
            tasks, IncidentSeverity.Critical);

        Assert.Equal(2, result.Count);
        Assert.All(result, t =>
            Assert.Equal(IncidentSeverity.Critical, t.Severity));
    }


    [Fact]
    public void FilterByStatus_ReturnsOnlyInvestigating()
    {
        var search = new SearchModule();

        var tasks = new List<SocTask>
    {
        new SocTask { Id = 1, Status = IncidentStatus.New },
        new SocTask { Id = 2, Status = IncidentStatus.Investigating },
        new SocTask { Id = 3, Status = IncidentStatus.Resolved }
    };

        var result = search.FilterByStatus(
            tasks, IncidentStatus.Investigating);

        var incident = Assert.Single(result);
        Assert.Equal(2, incident.Id);
    }

}

