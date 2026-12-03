using FinanceSplit.Client.Extensions;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Contracts.People.DTOs;
using MudBlazor;

namespace FinanceSplit.Client.Dialogs.Services;

public sealed class PersonDialogService(
    IDialogService dialogService,
    IBrowserViewportService viewportService
) : IPersonDialogService
{
    public Task<PersonDto?> CreatePersonAsync() => OpenPersonDialogAsync();

    public Task<PersonDto?> EditPersonAsync(PersonDto person) => OpenPersonDialogAsync(person);

    public async Task<bool> ShowDeletePersonConfirmationAsync(PersonDto person) =>
        await dialogService.ShowGenericDeleteWarning();

    public Task<IncomeRecordDto?> CreateIncomeAsync(PersonDto person) =>
        OpenIncomeDialogAsync(person);

    public Task<IncomeRecordDto?> EditIncomeAsync(PersonDto person, IncomeRecordDto incomeRecord) =>
        OpenIncomeDialogAsync(person, incomeRecord);

    public async Task<bool> ShowDeleteIncomeConfirmationAsync(
        PersonDto person,
        IncomeRecordDto incomeRecord
    ) => await dialogService.ShowGenericDeleteWarning();

    private async Task<PersonDto?> OpenPersonDialogAsync(PersonDto? person = null) =>
        await dialogService.ShowDialogWithResultAsync<PersonDto, PersonDialog>(
            new DialogParameters { ["Person"] = person },
            new DialogOptions
            {
                FullWidth = true,
                //FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm
            }
        );

    private async Task<IncomeRecordDto?> OpenIncomeDialogAsync(
        PersonDto person,
        IncomeRecordDto? incomeRecord = null
    ) =>
        await dialogService.ShowDialogWithResultAsync<IncomeRecordDto, IncomeRecordDialog>(
            new DialogParameters { ["Person"] = person, ["IncomeRecord"] = incomeRecord },
            new DialogOptions
            {
                FullWidth = true,
                FullScreen = await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm,
            }
        );
}
