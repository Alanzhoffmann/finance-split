using FinanceSplit.Client.ViewModels;
using Microsoft.AspNetCore.Components;

namespace FinanceSplit.Client.Components;

public partial class PersonCard
{
    [Parameter]
    [EditorRequired]
    public PersonViewModel ViewModel { get; set; }
}
