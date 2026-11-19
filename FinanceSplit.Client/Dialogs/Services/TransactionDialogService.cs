using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class TransactionDialogService(
    IDialogService dialogService,
    IBrowserViewportService viewportService
) : ITransactionDialogService
{
    public Task<TransactionDto?> CreateTransactionAsync(
        CancellationToken cancellationToken = default
    ) => OpenDialogAsync();

    public Task<TransactionDto?> EditTransactionAsync(
        TransactionDto originalTransaction,
        CancellationToken cancellationToken = default
    ) => OpenDialogAsync(originalTransaction);

    public async Task<UpdateRecurrence?> GetRecurrenceUpdateTypeAsync(
        CancellationToken cancellationToken = default
    ) =>
        await dialogService.ShowDialogWithResultAsync<
            UpdateRecurrence,
            TransactionRecurrenceDialog
        >([], new());

    public async Task<bool> ShowDeleteTransactionConfirmationAsync(
        TransactionDto transaction,
        CancellationToken cancellationToken = default
    ) => await dialogService.ShowGenericDeleteWarning();

    private async Task<TransactionDto?> OpenDialogAsync(TransactionDto? transaction = null) =>
        await dialogService.ShowDialogWithResultAsync<TransactionDto, TransactionDialog>(
            new DialogParameters { [nameof(TransactionDialog.Transaction)] = transaction },
            new DialogOptions
            {
                FullWidth = true,
                FullScreen = await viewportService.IsMobileViewportAsync(),
            }
        );
}
