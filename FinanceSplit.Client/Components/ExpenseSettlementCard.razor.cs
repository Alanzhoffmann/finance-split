using System.Globalization;
using FinanceSplit.Contracts.Dashboard.DTOs;
using Microsoft.AspNetCore.Components;

namespace FinanceSplit.Client.Components;

public partial class ExpenseSettlementCard
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    [Parameter]
    [EditorRequired]
    public ExpenseSettlementDto Settlement { get; set; }

    public string TransferStatement => $"{Settlement.From.Name} to {Settlement.To.Name}";
    public string Amount => Settlement.Amount.ToString("C", _enGb);
}
