using SocTaskManager.Models;

namespace SocTaskManager.Modules;

public class SearchModule
{
    public List<SocTask> Search(List<SocTask> tasks, string query)
    {
        query = query.Trim();

        if (string.IsNullOrWhiteSpace(query))
            return new List<SocTask>();

        return tasks.Where(t =>
            (t.SourceIp ?? "").Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (t.Hostname ?? "").Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (t.Title ?? "").Contains(query, StringComparison.OrdinalIgnoreCase)
        ).ToList();
    }
    public List<SocTask> FilterBySeverity(
        List<SocTask> tasks, IncidentSeverity severity)
    {
        return tasks.Where(t => t.Severity == severity).ToList();
    }

    public List<SocTask> FilterByStatus(
        List<SocTask> tasks, IncidentStatus status)
    {
        return tasks.Where(t => t.EffectiveStatus == status).ToList();
    }
}