using FinanceSplit.Contracts.Transactions.Enums;

namespace FinanceSplit.Contracts.Transactions.Commands;

public record CreateTransactionCommand(
    string Name,
    DateOnly Month,
    decimal Amount,
    Guid PaidByPersonId,
    SplitType SplitType,
    IReadOnlyCollection<Guid> SharedWithIds,
    Guid? GoalId,
    RecurrenceTransactionSetup? RecurrenceSetup = null
);

public record RecurrenceTransactionSetup(
    int? NumberOfRecurrences = null,
    DateOnly? LastMonth = null
)
{
    public RecurrenceType Type =>
        NumberOfRecurrences is not null ? RecurrenceType.NumberOfTimes
        : LastMonth is not null ? RecurrenceType.PeriodOfTime
        : RecurrenceType.Forever;

    public UpdateRecurrenceOption? UpdateRecurrence { get; init; }
}
