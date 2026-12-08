using System.ComponentModel.DataAnnotations;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels.Messages;
using FinanceSplit.Contracts.People.Commands;
using FinanceSplit.Contracts.People.DTOs;
using FinanceSplit.Contracts.People.Enums;
using FinanceSplit.Contracts.People.Services;
using MudBlazor;

namespace FinanceSplit.Client.ViewModels;

public partial class IncomeRecordViewModel(
    IPersonService personService,
    IIncomeRecordDialogService dialogService,
    IMessenger messenger
) : ObservableValidator
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    public void Initialize(Guid personId, IncomeRecordDto? incomeRecord = null)
    {
        PersonId = personId;

        if (incomeRecord is not null)
        {
            Id = incomeRecord.Id;
            Amount = incomeRecord.Amount;
            Month = incomeRecord.Month;
            Type = incomeRecord.Type;
        }
    }

    public Guid PersonId { get; set; }

    public Guid? Id { get; set; }

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public DateOnly? Month { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public IncomeType Type { get; set; } = IncomeType.Salary;

    public string DisplayMonth => Month?.ToString("MMM/yyyy") ?? "No month set";
    public string DisplayAmount => Amount.ToString("C", _enGb);
    public string DisplayType => Type.ToStringFast(useMetadataAttributes: true);

    public bool IsEditing => Id is not null;

    [ObservableProperty]
    public partial bool IsSaving { get; private set; }

    public async Task<IncomeRecordDto?> SaveIncomeAsync(
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            IsSaving = true;

            return IsEditing
                ? await personService.UpdateIncomeRecordAsync(GetUpdateCommand(), cancellationToken)
                : await personService.CreateIncomeRecordAsync(
                    GetCreateCommand(),
                    cancellationToken
                );
        }
        finally
        {
            IsSaving = false;
        }
    }

    public CreateIncomeRecordCommand GetCreateCommand()
    {
        if (Month is null)
        {
            throw new ArgumentNullException(nameof(Month));
        }

        var month = Month.Value;
        return new CreateIncomeRecordCommand(PersonId, Amount, month, Type);
    }

    public UpdateIncomeRecordCommand GetUpdateCommand()
    {
        if (!Id.HasValue)
        {
            throw new ArgumentNullException(nameof(Id));
        }

        if (Month is null)
        {
            throw new ArgumentNullException(nameof(Month));
        }

        var month = Month.Value;
        return new UpdateIncomeRecordCommand(Id.Value, PersonId, Amount, month, Type);
    }

    [RelayCommand]
    private async Task EditIncomeRecordAsync()
    {
        var editedIncome = await dialogService.EditIncomeAsync(this);
        if (editedIncome is not null)
        {
            Initialize(PersonId, editedIncome);
        }
    }

    [RelayCommand]
    private async Task DeleteIncomeRecordAsync()
    {
        if (Id is null)
        {
            return;
        }

        var result = await dialogService.ShowDeleteIncomeConfirmationAsync(this);
        if (result)
        {
            await personService.DeleteIncomeRecordAsync(new(Id.Value, PersonId));
            messenger.Send(new IncomeRecordDeletedMessage(Id.Value));
        }
    }
}
