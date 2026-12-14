using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.Interfaces;

public interface IIncomeRecordDialogService
{
    Task<IncomeRecordDto?> CreateIncomeAsync(
        Guid personId,
        CancellationToken cancellationToken = default
    );

    Task<IncomeRecordDto?> EditIncomeAsync(
        IncomeRecordViewModel incomeRecord,
        CancellationToken cancellationToken = default
    );

    Task<bool> ShowDeleteIncomeConfirmationAsync(
        IncomeRecordViewModel incomeRecord,
        CancellationToken cancellationToken = default
    );
}
