using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class PersonDialogService(
    IServiceProvider serviceProvider,
    IDialogService dialogService,
    IBrowserViewportService viewportService
) : IPersonDialogService
{
    public Task<PersonDto?> CreatePersonAsync() => OpenPersonDialogAsync();

    public Task<PersonDto?> EditPersonAsync(PersonViewModel person) =>
        OpenPersonDialogAsync(person);

    public async Task<bool> ShowDeletePersonConfirmationAsync(PersonViewModel person) =>
        await dialogService.ShowGenericDeleteWarning();

    public Task<IncomeRecordDto?> CreateIncomeAsync(PersonViewModel person) =>
        OpenIncomeDialogAsync(person);

    public Task<IncomeRecordDto?> EditIncomeAsync(
        PersonViewModel person,
        IncomeRecordDto incomeRecord
    ) => OpenIncomeDialogAsync(person, incomeRecord);

    public async Task<bool> ShowDeleteIncomeConfirmationAsync(
        PersonViewModel person,
        IncomeRecordDto incomeRecord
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

    private async Task<IncomeRecordDto?> OpenIncomeDialogAsync(
        PersonViewModel person,
        IncomeRecordDto? incomeRecord = null
    ) =>
        await dialogService.ShowDialogWithResultAsync<IncomeRecordDto, IncomeRecordDialog>(
            new DialogParameters
            {
                [nameof(IncomeRecordDialog.Person)] = person,
                [nameof(IncomeRecordDialog.IncomeRecord)] = incomeRecord,
            },
            new DialogOptions
            {
                FullWidth = true,
                FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm,
            }
        );
}
