using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.Interfaces;

public interface IIncomeRecordDialogService
{
    Task<IncomeRecordDto?> CreateIncomeAsync(Guid personId);

    Task<IncomeRecordDto?> EditIncomeAsync(IncomeRecordViewModel incomeRecord);

    Task<bool> ShowDeleteIncomeConfirmationAsync(IncomeRecordViewModel incomeRecord);
}
