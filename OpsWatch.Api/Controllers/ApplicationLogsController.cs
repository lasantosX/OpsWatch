using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpsWatch.Api.Data;
using OpsWatch.Api.Dtos;
using OpsWatch.Api.Models;

namespace OpsWatch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationLogsController : ControllerBase
{
    private readonly OpsWatchDbContext _context;

    public ApplicationLogsController(OpsWatchDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ApplicationLog>>> GetLogs(
        [FromQuery] string? severity,
        [FromQuery] string? applicationName)
    {
        var query = _context.ApplicationLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(severity))
        {
            query = query.Where(x => x.Severity == severity);
        }

        if (!string.IsNullOrWhiteSpace(applicationName))
        {
            query = query.Where(x => x.ApplicationName.Contains(applicationName));
        }

        var logs = await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(100)
            .ToListAsync();

        return Ok(logs);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationLog>> GetLogById(int id)
    {
        var log = await _context.ApplicationLogs.FindAsync(id);

        if (log is null)
            return NotFound();

        return Ok(log);
    }

    [HttpPost]
    public async Task<ActionResult<ApplicationLog>> CreateLog(CreateApplicationLogRequest request)
    {
        var log = new ApplicationLog
        {
            ApplicationName = request.ApplicationName,
            Severity = request.Severity,
            Message = request.Message,
            ExceptionDetails = request.ExceptionDetails,
            CreatedAt = DateTime.UtcNow
        };

        _context.ApplicationLogs.Add(log);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLogById), new { id = log.Id }, log);
    }
}