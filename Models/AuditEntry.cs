namespace SocTaskManager.Models;
public class AuditEntry
{
     public DateTimeOffset Timestamp { get; set; }
        = DateTimeOffset.UtcNow;

    public string Action { get; set; } = string.Empty;

    public string Details { get; set; } = string.Empty;
}
