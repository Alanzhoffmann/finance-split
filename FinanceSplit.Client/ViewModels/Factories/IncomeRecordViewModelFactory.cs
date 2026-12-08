using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.ViewModels.Factories;

public class IncomeRecordViewModelFactory(IServiceProvider serviceProvider)
{
    public IncomeRecordViewModel Create(Guid personId, IncomeRecordDto? incomeRecord = null)
    {
        var viewModel = ActivatorUtilities.CreateInstance<IncomeRecordViewModel>(serviceProvider);
        viewModel.Initialize(personId, incomeRecord);

        return viewModel;
    }
}
