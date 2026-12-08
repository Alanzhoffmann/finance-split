using System.Globalization;
using FinanceSplit.Client.ViewModels;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Components;

public partial class IncomeRecordList(IServiceProvider serviceProvider)
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    private readonly TableGroupDefinition<IncomeRecordViewModel> _groupDefinition = new()
    {
        GroupName = "Month",
        Indentation = true,
        Expandable = false,
        Selector = (e) => e.DisplayMonth,
    };

    [Parameter]
    public IncomeRecordListViewModel ViewModel
    {
        get =>
            field
            ?? ActivatorUtilities.GetServiceOrCreateInstance<IncomeRecordListViewModel>(
                serviceProvider
            );
        set;
    }
}
