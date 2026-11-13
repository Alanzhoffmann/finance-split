using FinanceSplit.Contracts.Transactions.Services;
using FinanceSplit.Data.Internal;
using FinanceSplit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FinanceSplit.Data.BackgroundServices;

internal partial class CalculatorBackgroundService(
    IServiceScopeFactory scopeFactory,
    IDbContextFactory<AppDbContext> contextFactory,
    CoalescingWorkQueue<CalculatorKey> queue,
    ILogger<CalculatorBackgroundService> logger
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        LogStarting();
        stoppingToken.Register(LogStopping);

        await foreach (CalculatorKey key in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                switch (key)
                {
                    case IncomeRecordChanged incomeRecordChanged:
                        await CalculateIncomeRecordChangedAsync(incomeRecordChanged, stoppingToken);
                        break;
                    case IncomeRecordDeleted incomeRecordDeleted:
                        await CalculateIncomeRecordDeletedAsync(incomeRecordDeleted, stoppingToken);
                        break;
                    case TransactionChanged transactionChanged:
                        CalculateTransactionChanged(transactionChanged);
                        break;
                    case RecurrenceChanged recurrenceChanged:
                        await CalculateRecurrenceChangedAsync(
                            scope.ServiceProvider,
                            recurrenceChanged,
                            stoppingToken
                        );
                        break;
                    case CalculateSummary calculateSummary:
                        await RunCalculateSummaryAsync(calculateSummary, stoppingToken);
                        break;
                }
            }
            finally
            {
                queue.MarkProcessed(key);
            }
        }
    }

    private static HashSet<DateOnly> GetAllMonthsBetween(DateOnly start, DateOnly end)
    {
        HashSet<DateOnly> months = [start];
        for (DateOnly i = start; i <= end; i = i.AddMonths(1))
        {
            months.Add(i);
        }

        return months;
    }

    private async Task CalculateIncomeRecordChangedAsync(
        IncomeRecordChanged incomeRecordChanged,
        CancellationToken cancellationToken = default
    )
    {
        LogCalculatingSummaryForIncomeRecordChanged(incomeRecordChanged);

        using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        await EnqueueMonthsSinceAsync(incomeRecordChanged.Month, context, cancellationToken);
    }

    private async Task CalculateIncomeRecordDeletedAsync(
        IncomeRecordDeleted incomeRecordDeleted,
        CancellationToken cancellationToken = default
    )
    {
        LogCalculatingSummaryForIncomeRecordDeleted(incomeRecordDeleted);

        using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        // Get all months since previous income, all can be affected
        DateOnly previousIncomeMonth = await context
            .People.Select(p =>
                p.IncomeRecords.OrderByDescending(i => i.Month)
                    .FirstOrDefault(i => i.Month < incomeRecordDeleted.Month)
            )
            .MinAsync(
                i => i == null ? DateOnly.MaxValue : i.Month,
                cancellationToken: cancellationToken
            );

        if (previousIncomeMonth == DateOnly.MaxValue)
        {
            previousIncomeMonth = incomeRecordDeleted.Month;
        }

        await EnqueueMonthsSinceAsync(previousIncomeMonth, context, cancellationToken);
    }

    private void CalculateTransactionChanged(TransactionChanged transactionChanged)
    {
        LogCalculatingSummaryForTransactionChanged(transactionChanged);

        queue.TryEnqueue(new CalculateSummary(transactionChanged.Month));
    }

    private async Task CalculateRecurrenceChangedAsync(
        IServiceProvider serviceProvider,
        RecurrenceChanged recurrenceChanged,
        CancellationToken cancellationToken = default
    )
    {
        LogCalculatingSummaryForRecurrenceChanged(recurrenceChanged);

        await EnqueueMonthsSinceAsync(
            recurrenceChanged.Month,
            serviceProvider.GetRequiredService<AppDbContext>(),
            cancellationToken
        );
    }

    private async Task RunCalculateSummaryAsync(
        CalculateSummary calculateSummary,
        CancellationToken cancellationToken = default
    )
    {
        LogCalculatingSummary(calculateSummary.Month);

        await using var scope = scopeFactory.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var transactionService = scope.ServiceProvider.GetRequiredService<ITransactionService>();

        var summary = await context
            .Summaries.AsSingleQuery()
            .FirstOrDefaultAsync(
                s => calculateSummary.Month == s.Month,
                cancellationToken: cancellationToken
            );

        var transactions = await transactionService.GetTransactionsAsync(
            calculateSummary.Month,
            cancellationToken
        );

        var people = await context.People.ToListAsync(cancellationToken);

        if (summary is null)
        {
            summary = new MonthSummary() { Month = calculateSummary.Month };
            context.Add(summary);
        }

        summary.Update(people, transactions ?? []);

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task EnqueueMonthsSinceAsync(
        DateOnly since,
        AppDbContext context,
        CancellationToken cancellationToken = default
    )
    {
        var lastSummaryMonth = await context
            .Summaries.Select(s => s.Month)
            .DefaultIfEmpty()
            .MaxAsync(cancellationToken: cancellationToken);

        foreach (var month in GetAllMonthsBetween(since, lastSummaryMonth))
        {
            queue.TryEnqueue(new CalculateSummary(month));
        }
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Starting calculator background service"
    )]
    partial void LogStarting();

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Stopping calculator background service"
    )]
    partial void LogStopping();

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Calculating summaries for income record changed {IncomeRecordChanged}"
    )]
    partial void LogCalculatingSummaryForIncomeRecordChanged(
        IncomeRecordChanged incomeRecordChanged
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Calculating summaries for income record deleted {IncomeRecordDeleted}"
    )]
    partial void LogCalculatingSummaryForIncomeRecordDeleted(
        IncomeRecordDeleted incomeRecordDeleted
    );

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Calculating summary for transaction changed {TransactionChanged}"
    )]
    partial void LogCalculatingSummaryForTransactionChanged(TransactionChanged transactionChanged);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Calculating summary for recurrence changed {RecurrenceChanged}"
    )]
    partial void LogCalculatingSummaryForRecurrenceChanged(RecurrenceChanged recurrenceChanged);

    [LoggerMessage(Level = LogLevel.Information, Message = "Calculating summary for month {Month}")]
    partial void LogCalculatingSummary(DateOnly month);
}
