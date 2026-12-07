using FinanceSplit.Contracts.People.Enums;
using FinanceSplit.Contracts.Transactions.Enums;
using Microsoft.AspNetCore.Components;

namespace FinanceSplit.Client.Components;

public partial class SplitTypeSelect
{
    private static IReadOnlyList<(SplitType Value, string Name)> SplitTypes { get; } =
        SplitType
            .GetValues()
            .Select(r => (r, r.ToStringFast(useMetadataAttributes: true)))
            .ToList();

    [Parameter]
    public SplitType Value { get; set; } = SplitType.None;

    [Parameter]
    public string Label { get; set; } = "Split type";

    [Parameter]
    public EventCallback<SplitType> ValueChanged { get; set; }
}
