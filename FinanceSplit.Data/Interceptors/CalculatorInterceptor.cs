using FinanceSplit.Data.BackgroundServices;
using FinanceSplit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FinanceSplit.Data.Interceptors;

internal partial class CalculatorInterceptor(
    CalculatorBackgroundService calculatorBackgroundService
) : SaveChangesInterceptor
{
    private readonly AsyncLocal<HashSet<CalculatorKey>?> _calculatorEvents = new();

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        if (eventData.Context is not null)
        {
            var calculatorKeys = eventData
                .Context.ChangeTracker.Entries()
                .Where(e =>
                    e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
                )
                .SelectMany(GetCalculatorKeys);

            _calculatorEvents.Value = [.. calculatorKeys];
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default
    )
    {
        var calculatorEvents = _calculatorEvents.Value;
        _calculatorEvents.Value = null;

        if (calculatorEvents is { Count: > 0 })
        {
            calculatorBackgroundService.Queue.TryEnqueue(calculatorEvents);
        }

        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    private static IEnumerable<CalculatorKey> GetCalculatorKeys(EntityEntry entityEntry)
    {
        return (entityEntry.Entity, entityEntry.State) switch
        {
            (IncomeRecord i, EntityState.Added or EntityState.Modified) =>
            [
                new IncomeRecordChanged(i.Month),
            ],
            (IncomeRecord i, EntityState.Deleted) => [new IncomeRecordChanged(i.Month)],
            (Transaction t, EntityState.Added or EntityState.Modified or EntityState.Deleted) =>
            [
                new TransactionChanged(t.Month),
            ],
            (_, _) => [],
        };
    }
}
