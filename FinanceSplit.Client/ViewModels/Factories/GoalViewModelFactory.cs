using FinanceSplit.Contracts.Goals.DTOs;

namespace FinanceSplit.Client.ViewModels.Factories;

public sealed class GoalViewModelFactory(IServiceProvider serviceProvider)
{
    public GoalViewModel Create(GoalDto? dto = null)
    {
        var viewModel = ActivatorUtilities.GetServiceOrCreateInstance<GoalViewModel>(
            serviceProvider
        );
        viewModel.Initialize(dto);

        return viewModel;
    }
}
