using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.Goals.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class GoalDialogService(
    IDialogService dialogService,
    IBrowserViewportService viewportService
) : IGoalDialogService
{
    public Task<GoalDto?> CreateGoalAsync() => OpenDialogAsync();

    public Task<GoalDto?> EditGoalAsync(GoalViewModel viewModel) => OpenDialogAsync(viewModel);

    public async Task<bool> ShowDeleteGoalConfirmationAsync(GoalViewModel viewModel) =>
        await dialogService.ShowGenericDeleteWarning(title: $"Warning - {viewModel.Name}");

    private async Task<GoalDto?> OpenDialogAsync(GoalViewModel? viewModel = null) =>
        await dialogService.ShowDialogWithResultAsync<GoalDto, GoalDialog>(
            new DialogParameters { [nameof(GoalDialog.ViewModel)] = viewModel },
            new DialogOptions
            {
                FullWidth = true,
                FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm,
            }
        );
}
