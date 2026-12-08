using System.Globalization;
using FinanceSplit.Contracts.Dashboard.DTOs;
using Microsoft.AspNetCore.Components;

namespace FinanceSplit.Client.Components;

public partial class PersonSummaryCard
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    [Parameter]
    [EditorRequired]
    public PersonSummaryDto Person { get; set; }

    private string Name => Person.Name;
    private string Income => Person.Income.ToString("C", _enGb);
    private string TotalShared => Person.TotalShared.ToString("C", _enGb);
    private string SharedExpenses => Person.SharedExpenses.ToString("C", _enGb);
    private string PersonalExpenses => Person.PersonalExpenses.ToString("C", _enGb);
    private string TotalPaid => Person.TotalPaid.ToString("C", _enGb);
    private string Leftover => Person.Leftover.ToString("C", _enGb);
}
