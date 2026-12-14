using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class IncomeRecordDialogService(
    IDialogService dialogService,
    IBrowserViewportService viewportService
) : IIncomeRecordDialogService
{
    public Task<IncomeRecordDto?> CreateIncomeAsync(
        Guid personId,
        CancellationToken cancellationToken = default
    ) => OpenIncomeDialogAsync(personId);

    public Task<IncomeRecordDto?> EditIncomeAsync(
        IncomeRecordViewModel incomeRecord,
        CancellationToken cancellationToken = default
    ) => OpenIncomeDialogAsync(incomeRecord);

    public async Task<bool> ShowDeleteIncomeConfirmationAsync(
        IncomeRecordViewModel incomeRecord,
        CancellationToken cancellationToken = default
    ) => await dialogService.ShowGenericDeleteWarning();

    private async Task<IncomeRecordDto?> OpenIncomeDialogAsync(
        IncomeRecordViewModel incomeRecord
    ) => await OpenIncomeDialogAsync(incomeRecord.PersonId, incomeRecord);

    private async Task<IncomeRecordDto?> OpenIncomeDialogAsync(
        Guid personId,
        IncomeRecordViewModel? incomeRecord = null
    ) =>
        await dialogService.ShowDialogWithResultAsync<IncomeRecordDto, IncomeRecordDialog>(
            new DialogParameters
            {
                [nameof(IncomeRecordDialog.PersonId)] = personId,
                [nameof(IncomeRecordDialog.ViewModel)] = incomeRecord,
            },
            new DialogOptions
            {
                FullWidth = true,
                FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm,
            }
        );
}
