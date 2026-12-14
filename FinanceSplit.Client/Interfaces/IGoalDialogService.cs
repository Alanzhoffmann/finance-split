using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.Goals.DTOs;

namespace FinanceSplit.Client.Interfaces;

public interface IGoalDialogService
{
    Task<GoalDto?> CreateGoalAsync(CancellationToken cancellationToken = default);

    Task<GoalDto?> EditGoalAsync(
        GoalViewModel viewModel,
        CancellationToken cancellationToken = default
    );

    Task<bool> ShowDeleteGoalConfirmationAsync(
        GoalViewModel viewModel,
        CancellationToken cancellationToken = default
    );
}
