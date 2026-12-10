using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs;

public partial class TransactionRecurrenceDialog
{
    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    private IReadOnlyList<(UpdateRecurrenceOption Value, string Name)> Options { get; } =
        Enum.GetValues<UpdateRecurrenceOption>()
            .Select(u => (u, u.ToStringFast(useMetadataAttributes: true)))
            .ToList();

    private UpdateRecurrenceOption Value { get; set; } = UpdateRecurrenceOption.Transaction;

    private void Cancel() => MudDialog.Cancel();

    private async Task Submit()
    {
        MudDialog.Close(DialogResult.Ok(Value));
    }
}
