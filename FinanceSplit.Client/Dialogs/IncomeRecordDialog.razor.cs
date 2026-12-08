using System.Globalization;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Client.ViewModels.Factories;
using FinanceSplit.Contracts.People.Enums;
using FinanceSplit.Contracts.Transactions.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs;

public partial class IncomeRecordDialog(IncomeRecordViewModelFactory viewModelFactory)
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    private static IReadOnlyList<(IncomeType Value, string Name)> IncomeTypes { get; } =
        IncomeType
            .GetValues()
            .Select(r => (r, r.ToStringFast(useMetadataAttributes: true)))
            .ToList();

    [Parameter]
    [EditorRequired]
    public Guid PersonId { get; set; }

    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    [Parameter]
    public IncomeRecordViewModel ViewModel
    {
        get => field ??= viewModelFactory.Create(PersonId);
        set;
    }

    private string Title =>
        ViewModel.IsEditing
            ? $"Edit income {ViewModel.Type} {ViewModel.Month:MMM/yyyy}"
            : "Add income";

    private string SubmitLabel => ViewModel.IsEditing ? "Edit" : "Add";

    private void Cancel() => MudDialog.Cancel();

    private async Task SaveIncome()
    {
        var savedIncome = await ViewModel.SaveIncomeAsync();

        if (savedIncome is not null)
        {
            MudDialog.Close(DialogResult.Ok(savedIncome));
        }
    }
}
