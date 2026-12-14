using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class PersonDialogService(IDialogService dialogService) : IPersonDialogService
{
    public Task<PersonDto?> CreatePersonAsync(CancellationToken cancellationToken = default) =>
        OpenPersonDialogAsync();

    public Task<PersonDto?> EditPersonAsync(
        PersonViewModel person,
        CancellationToken cancellationToken = default
    ) => OpenPersonDialogAsync(person);

    public async Task<bool> ShowDeletePersonConfirmationAsync(
        PersonViewModel person,
        CancellationToken cancellationToken = default
    ) => await dialogService.ShowGenericDeleteWarning();

    private async Task<PersonDto?> OpenPersonDialogAsync(PersonViewModel? person = null) =>
        await dialogService.ShowDialogWithResultAsync<PersonDto, PersonDialog>(
            new DialogParameters { [nameof(PersonDialog.ViewModel)] = person },
            new DialogOptions
            {
                FullWidth = true,
                //FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm
            }
        );
}
