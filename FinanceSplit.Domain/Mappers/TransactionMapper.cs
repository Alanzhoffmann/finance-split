using FinanceSplit.Contracts.Transactions.DTOs;
using FinanceSplit.Domain.Entities;
using FinanceSplit.Domain.Extensions;

namespace FinanceSplit.Domain.Mappers;

public static class TransactionMapper
{
    public static TransactionDto ToDto(this Transaction transaction)
    {
        var calculatedShares = transaction.CalculateShares(transaction.Month);

        return new TransactionDto(
            transaction.Id,
            transaction.Name,
            transaction.Value,
            transaction.Month,
            transaction.SplitType,
            transaction.PaidBy.ToListDto(),
            transaction.SharedWith.ToSharedWithDto(calculatedShares),
            transaction.Goal?.ToListDto(),
            transaction.Recurrence is null
                ? null
                : new(
                    transaction.Recurrence.Id,
                    transaction.Recurrence.Type,
                    transaction.Recurrence.NumberOfRecurrences,
                    transaction.Recurrence.LastMonth
                )
        );
    }

    public static TransactionDto ToDto(this Recurrence recurrence)
    {
        var calculatedShares = recurrence.CalculateShares(recurrence.Month);

        return new TransactionDto(
            recurrence.Id,
            recurrence.Name,
            recurrence.Value,
            recurrence.Month,
            recurrence.SplitType,
            recurrence.PaidBy.ToListDto(),
            recurrence.SharedWith.ToSharedWithDto(calculatedShares),
            recurrence.Goal?.ToListDto(),
            new(
                recurrence.Id,
                recurrence.Type,
                recurrence.NumberOfRecurrences,
                recurrence.LastMonth
            )
        );
    }

    public static IReadOnlyList<TransactionShareDto> ToSharedWithDto(
        this IEnumerable<Person> sharedWith,
        IReadOnlyDictionary<Person, decimal> calculatedShares
    ) =>
        [
            .. sharedWith.Select(s => new TransactionShareDto(
                s.ToListDto(),
                calculatedShares.GetValueOrDefault(s)
            )),
        ];
}
