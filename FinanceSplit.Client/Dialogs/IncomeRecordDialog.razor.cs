using System.Globalization;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;
using FinanceSplit.Contracts.People.Enums;
using FinanceSplit.Contracts.Transactions.Enums;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs;

public partial class IncomeRecordDialog(IncomeRecordViewModel viewModel)
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    private static IReadOnlyList<(IncomeType Value, string Name)> IncomeTypes { get; } =
        IncomeType
            .GetValues()
            .Select(r => (r, r.ToStringFast(useMetadataAttributes: true)))
            .ToList();

    [Parameter]
    [EditorRequired]
    public PersonViewModel Person { get; set; }

    [Parameter]
    public IncomeRecordDto? IncomeRecord { get; set; }

    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    private IncomeRecordViewModel ViewModel { get; } = viewModel;

    private string Title =>
        ViewModel.IsEditing
            ? $"Edit income {ViewModel.IncomeType} {ViewModel.Month:MMM/yyyy}"
            : "Add income";

    private string SubmitLabel => ViewModel.IsEditing ? "Edit" : "Add";

    private void Cancel() => MudDialog.Cancel();

    protected override void OnParametersSet()
    {
        if (Person.Id is not null)
        {
            ViewModel.Initialize(Person.Id.Value, IncomeRecord);
        }
    }

    private async Task SaveIncome()
    {
        var savedIncome = await ViewModel.SaveIncomeAsync();

        if (savedIncome is not null)
        {
            MudDialog.Close(DialogResult.Ok(savedIncome));
        }
    }
}
