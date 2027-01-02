using FinanceSplit.Data.Internal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinanceSplit.Data.BackgroundServices;

internal partial class MigrationBackgroundService(
    IDbContextFactory<AppDbContext> contextFactory,
    ILogger<MigrationBackgroundService> logger,
    MigrationState migrationState
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            LogWaitingForMigrations();

            using var dbContext = await contextFactory.CreateDbContextAsync(stoppingToken);

            var dbPath = dbContext
                .Database.GetConnectionString()
                ?.Replace("Data Source=", "", StringComparison.OrdinalIgnoreCase);
            var dbDir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrEmpty(dbDir))
            {
                Directory.CreateDirectory(dbDir);
            }

            await dbContext.Database.MigrateAsync(stoppingToken);

            LogMigrationsCompleted();
            migrationState.IsDone = true;
        }
        catch (Exception ex)
        {
            LogMigrationError(ex);
        }
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Waiting for database migrations to complete..."
    )]
    partial void LogWaitingForMigrations();

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Database migrations completed successfully."
    )]
    partial void LogMigrationsCompleted();

    [LoggerMessage(Level = LogLevel.Critical, Message = "Failed to apply database migrations.")]
    partial void LogMigrationError(Exception ex);
}
