using Microsoft.EntityFrameworkCore;
using OpsWatch.Api.Models;

namespace OpsWatch.Api.Data;

public class OpsWatchDbContext : DbContext
{
    public OpsWatchDbContext(DbContextOptions<OpsWatchDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationLog> ApplicationLogs => Set<ApplicationLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicationLog>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ApplicationName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Severity)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Message)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(x => x.ExceptionDetails)
                .HasMaxLength(4000);
        });
    }
}