using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpsWatch.Api.Data;
using OpsWatch.Api.Dtos;

namespace OpsWatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly OpsWatchDbContext _context;

    public DashboardController(OpsWatchDbContext context)
    {
        _context = context;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummary()
    {
        var logs = await _context.ApplicationLogs.ToListAsync();

        var response = new DashboardSummaryResponse
        {
            TotalLogs = logs.Count,
            ErrorCount = logs.Count(x => x.Severity == "Error"),
            WarningCount = logs.Count(x => x.Severity == "Warning"),
            InfoCount = logs.Count(x => x.Severity == "Info"),
            LastLogDate = logs
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.CreatedAt)
                .FirstOrDefault()
        };

        return Ok(response);
    }
}