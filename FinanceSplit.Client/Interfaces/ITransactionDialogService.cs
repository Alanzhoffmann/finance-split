using FinanceSplit.Contracts.Transactions.DTOs;
using FinanceSplit.Contracts.Transactions.Enums;

namespace FinanceSplit.Client.Interfaces;

public interface ITransactionDialogService
{
    Task<TransactionDto?> CreateTransactionAsync(CancellationToken cancellationToken = default);

    Task<TransactionDto?> EditTransactionAsync(
        TransactionDto transaction,
        CancellationToken cancellationToken = default
    );

    Task<bool> ShowDeleteTransactionConfirmationAsync(
        TransactionDto transaction,
        CancellationToken cancellationToken = default
    );

    Task<UpdateRecurrenceOption?> GetRecurrenceUpdateTypeAsync(
        CancellationToken cancellationToken = default
    );
}
