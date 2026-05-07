namespace OpsWatch.Api.Dtos;

public class DashboardSummaryResponse
{
    public int TotalLogs { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }
    public int InfoCount { get; set; }
    public DateTime LastLogDate { get; set; }
}