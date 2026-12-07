using System.Globalization;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Client.ViewModels.Factories;
using FinanceSplit.Contracts.People.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Components;

public partial class PersonCard(PersonViewModelFactory viewModelFactory)
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");
    private readonly TableGroupDefinition<IncomeRecordDto> _groupDefinition = new()
    {
        GroupName = "Month",
        Indentation = true,
        Expandable = false,
        Selector = (e) => e.Month.ToString("MMM/yyyy"),
    };

    [Parameter]
    [EditorRequired]
    public PersonDto Person { get; set; }

    private PersonViewModel ViewModel
    {
        get => field ??= viewModelFactory.Create();
        set;
    }

    protected override void OnParametersSet() => ViewModel.Initialize(Person);
}
