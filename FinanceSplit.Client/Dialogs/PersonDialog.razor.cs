using FinanceSplit.Client.ViewModels;
using FinanceSplit.Client.ViewModels.Factories;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs;

public partial class PersonDialog(PersonViewModelFactory viewModelFactory)
{
    [Parameter]
    public PersonViewModel ViewModel
    {
        get => field ??= viewModelFactory.Create();
        set;
    }

    [CascadingParameter]
    private IMudDialogInstance MudDialog { get; set; } = default!;

    private string Title => ViewModel.IsEditing ? $"Edit person {ViewModel.Name}" : "Create person";

    private string SubmitLabel => ViewModel.IsEditing ? "Edit" : "Create";

    private void Cancel() => MudDialog.Cancel();

    private async Task SavePerson()
    {
        var savedPerson = await ViewModel.SavePersonAsync();
        if (savedPerson is not null)
        {
            MudDialog.Close(DialogResult.Ok(savedPerson));
        }
    }
}
