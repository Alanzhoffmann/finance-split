using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.DTOs;
using FinanceSplit.Contracts.Transactions.Enums;
using FinanceSplit.Contracts.Transactions.Services;
using FinanceSplit.Domain.Entities;
using FinanceSplit.Domain.Mappers;
using Microsoft.EntityFrameworkCore;

namespace FinanceSplit.Data.Services;

internal class TransactionService(AppDbContext context, TimeProvider timeProvider)
    : ITransactionService
{
    public async Task<IReadOnlyList<TransactionDto>?> GetTransactionsAsync(
        DateOnly? month = null,
        CancellationToken cancellationToken = default
    )
    {
        month ??= DateOnly.FromDateTime(timeProvider.GetLocalNow().Date);
        return await GetTransactionsAsync([month.Value], cancellationToken);
    }

    public async Task<TransactionDto?> CreateTransactionAsync(
        CreateTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var (paidByPerson, sharedWith) = await GetPeopleForTransaction(
            command.PaidByPersonId,
            command.SharedWithIds,
            cancellationToken
        );

        var goal = command.GoalId is not null
            ? await context.Goals.FindAsync([command.GoalId.Value], cancellationToken)
            : null;

        var transaction = new Transaction
        {
            Name = command.Name,
            Month = command.Month,
            Value = command.Amount,
            PaidBy = paidByPerson,
            SplitType = command.SplitType,
            SharedWith = sharedWith,
            Goal = goal,
        };

        if (command.RecurrenceSetup is { } recurrenceSetup)
        {
            var newRecurrence = new Recurrence
            {
                Name = transaction.Name,
                Month = transaction.Month,
                Value = transaction.Value,
                PaidBy = transaction.PaidBy,
                SplitType = transaction.SplitType,
                SharedWith = transaction.SharedWith,
                Goal = transaction.Goal,
                NumberOfRecurrences = recurrenceSetup.NumberOfRecurrences,
                LastMonth = recurrenceSetup.LastMonth,
                Type = recurrenceSetup.Type,
            };

            context.Recurrences.Add(newRecurrence);

            transaction.UpdateRecurrence(newRecurrence);
        }

        context.Transactions.Add(transaction);

        await context.SaveChangesAsync(cancellationToken);

        return transaction.ToDto();
    }

    public async Task<TransactionDto?> UpdateTransactionAsync(
        UpdateTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var transaction = await context
            .Transactions.Include(t => t.Goal)
            .FirstOrDefaultAsync(t => t.Id == command.Id, cancellationToken);

        if (transaction is null)
        {
            return null;
        }

        if (
            transaction.PaidBy.Id != command.PaidByPersonId
            || !transaction.SharedWith.Select(p => p.Id).SequenceEqual(command.SharedWithIds)
        )
        {
            var (paidByPerson, sharedWith) = await GetPeopleForTransaction(
                command.PaidByPersonId,
                command.SharedWithIds,
                cancellationToken
            );

            transaction.UpdatePaidBy(paidByPerson);
            transaction.UpdateSharedWith(sharedWith);
        }

        if (command.GoalId != transaction.Goal?.Id)
        {
            var goal = command.GoalId is not null
                ? await context.Goals.FindAsync([command.GoalId.Value], cancellationToken)
                : null;

            transaction.UpdateGoal(goal);
        }

        transaction.Update(command.Name, command.Month, command.Amount, command.SplitType);

        await context.SaveChangesAsync(cancellationToken);

        return transaction.ToDto();
    }

    public async Task<TransactionDto?> UpdateRecurrenceAsync(
        UpdateRecurrenceCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var recurrence = await context.Recurrences.FindAsync(
            [command.RecurrenceId],
            cancellationToken
        );

        if (recurrence is null)
        {
            return null;
        }

        if (command.RecurrenceSetup.UpdateRecurrence is UpdateRecurrenceOption.Future)
        {
            var (paidByPerson, sharedWith) = await GetPeopleForTransaction(
                command.PaidByPersonId,
                command.SharedWithIds,
                cancellationToken
            );

            var newRecurrence = recurrence.ReplaceRecurrence(
                command.Name,
                command.Month,
                command.Value,
                command.SplitType,
                paidByPerson,
                sharedWith,
                command.RecurrenceSetup.Type,
                command.RecurrenceSetup.NumberOfRecurrences,
                command.RecurrenceSetup.LastMonth
            );

            context.Recurrences.Add(newRecurrence);

            return newRecurrence.ToDto();
        }
        else if (command.RecurrenceSetup.UpdateRecurrence is UpdateRecurrenceOption.All)
        {
            recurrence.Update(command.Name, command.Month, command.Value, command.SplitType);
        }

        return recurrence.ToDto();
    }

    public async Task DeleteTransactionAsync(
        DeleteTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var transactionToDelete = await context.Transactions.FindAsync(
            [command.Id],
            cancellationToken
        );

        if (transactionToDelete is null)
        {
            // TODO figure out 404s here
            return;
        }

        context.Remove(transactionToDelete);

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<TransactionDto>> GetTransactionsAsync(
        IEnumerable<DateOnly> months,
        CancellationToken cancellationToken = default
    )
    {
        var normalizedMonths = months.Select(m =>
            m.Day == 1 ? m : new DateOnly(m.Year, m.Month, 1)
        );

        var transactions = await context
            .Transactions.IgnoreAutoIncludes()
            .Include(t => t.PaidBy)
                .ThenInclude(p => p.IncomeRecords)
            .Include(t => t.SharedWith)
                .ThenInclude(p => p.IncomeRecords)
            .Include(t => t.Goal)
            .Include(t => t.Recurrence)
            .AsNoTrackingWithIdentityResolution()
            .OrderBy(t => t.Name)
            .Where(t => normalizedMonths.Contains(t.Month))
            .ToListAsync(cancellationToken: cancellationToken);

        List<TransactionDto> transactionList = [.. transactions.Select(t => t.ToDto())];

        var recurrences = await context
            .Recurrences.Include(r => r.Transactions)
            .Where(r => !r.Ended)
            .ToListAsync(cancellationToken: cancellationToken);
        foreach (var month in months)
        {
            foreach (var recurrence in recurrences)
            {
                var recurringTransactionForMonth = recurrence.GetTransactionForMonth(month);
                if (
                    recurringTransactionForMonth is null
                    || transactionList.Any(t => t.Id == recurringTransactionForMonth.Id)
                )
                {
                    continue;
                }

                transactionList.Add(recurringTransactionForMonth.ToDto());
            }
        }

        return transactionList;
    }

    private async Task<(Person PaidByPerson, List<Person> SharedWith)> GetPeopleForTransaction(
        Guid paidByPersonId,
        IReadOnlyCollection<Guid> sharedWithIds,
        CancellationToken cancellationToken
    )
    {
        HashSet<Guid> personIds = [paidByPersonId, .. sharedWithIds];
        var people = await context
            .People.Where(p => personIds.Contains(p.Id))
            .ToListAsync(cancellationToken: cancellationToken);

        var paidByPerson = people.FirstOrDefault(p => p.Id == paidByPersonId);
        var sharedWith = people.Where(p => sharedWithIds.Contains(p.Id)).ToList();

        return paidByPerson is not null && sharedWith.Count == sharedWithIds.Count
            ? (paidByPerson, sharedWith)
            : throw new InvalidOperationException("Missing people in the database");
    }
}
