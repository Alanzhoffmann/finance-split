using FinanceSplit.Contracts.Transactions.Enums;

namespace FinanceSplit.Contracts.Transactions.Commands;

public record CreateTransactionCommand(
    string Name,
    DateOnly Month,
    decimal Amount,
    Guid PaidByPersonId,
    SplitType SplitType,
    IReadOnlyCollection<Guid> SharedWithIds,
    Guid? GoalId
);
