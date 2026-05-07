namespace OpsWatch.Api.Dtos;

public class CreateApplicationLogRequest
{
    public string ApplicationName { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ExceptionDetails { get; set; }
}