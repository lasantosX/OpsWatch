namespace OpsWatch.Api.Models;

public class ApplicationLog
{
    public int Id { get; set; }
    public string ApplicationName { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ExceptionDetails { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}