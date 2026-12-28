namespace SocTaskManager.Models;

public class SocTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } 
    public string Priority { get; set; } = string.Empty; 
    public DateTime DueDate { get; set; }
    public IncidentCategory Category { get; set; } = IncidentCategory.Other;
    public IncidentSeverity? Severity {get; set;}
    public string SourceIp {get; set;} = string.Empty;
    public string Hostname {get; set;} = string.Empty; 
    public DateTimeOffset? DetectedAt {get; set;} 
    public IncidentStatus? Status {get; set;} 
    public List<AuditEntry> History { get; set; }
    = new List<AuditEntry>();
}