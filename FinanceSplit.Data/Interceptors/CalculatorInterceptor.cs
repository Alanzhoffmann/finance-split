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

    private static IEnumerable<CalculatorKey> GetCalculatorKeys(EntityEntry entityEntry) =>
        (entityEntry.Entity, entityEntry.State) switch
        {
            (_, EntityState.Unchanged or EntityState.Detached) => [],
            (IncomeRecord i, EntityState.Deleted) => [new IncomeRecordDeleted(i.Month)],
            (IncomeRecord i, _) => [new IncomeRecordChanged(i.Month)],
            (Recurrence r, _) => [new RecurrenceChanged(r.Month)],
            (Transaction t, _) => [new TransactionChanged(t.Month)],
            (_, _) => [],
        };
}
