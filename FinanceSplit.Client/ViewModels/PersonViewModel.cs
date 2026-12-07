using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels.Messages;
using FinanceSplit.Contracts.People.Commands;
using FinanceSplit.Contracts.People.DTOs;
using FinanceSplit.Contracts.People.Services;

namespace FinanceSplit.Client.ViewModels;

public partial class PersonViewModel(
    IPersonService personService,
    IPersonDialogService dialogService,
    IMessenger messenger
)
{
    public Guid? Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public List<IncomeRecordDto> Incomes { get; private set; } = [];

    [MemberNotNullWhen(true, nameof(Id))]
    public bool IsEditing => Id is not null;

    public void Initialize(PersonDto? person = null)
    {
        if (person is not null)
        {
            Id = person.Id;
            Name = person.Name;
            Incomes = [.. person.Incomes];
        }
    }

    public async Task<PersonDto?> SavePersonAsync()
    {
        return IsEditing
            ? await personService.UpdatePersonAsync(new UpdatePersonCommand(Id.Value, Name))
            : await personService.CreatePersonAsync(new CreatePersonCommand(Name));
    }

    [RelayCommand]
    private async Task EditPersonAsync()
    {
        var editedPerson = await dialogService.EditPersonAsync(this);
        Initialize(editedPerson);
    }

    [RelayCommand]
    private async Task DeletePersonAsync()
    {
        if (Id is null)
        {
            return;
        }

        var result = await dialogService.ShowDeletePersonConfirmationAsync(this);
        if (result)
        {
            await personService.DeletePersonAsync(new(Id.Value));
            messenger.Send(new PersonDeletedMessage(Id.Value));
        }
    }

    [RelayCommand]
    private async Task CreateIncomeRecordAsync()
    {
        var newIncome = await dialogService.CreateIncomeAsync(this);
        if (newIncome is not null)
        {
            Incomes.Add(newIncome);
            Incomes.Sort((x, y) => x.Month.CompareTo(y.Month));
        }
    }

    [RelayCommand]
    private async Task EditIncomeRecordAsync(IncomeRecordDto incomeRecord)
    {
        var editedIncome = await dialogService.EditIncomeAsync(this, incomeRecord);
        if (editedIncome is not null)
        {
            var index = Incomes.FindIndex(i => i.Id == editedIncome.Id);
            if (index != -1)
            {
                Incomes[index] = editedIncome;
            }
        }
    }

    [RelayCommand]
    private async Task DeleteIncomeRecordAsync(IncomeRecordDto incomeRecord)
    {
        if (Id is null)
        {
            return;
        }

        var result = await dialogService.ShowDeleteIncomeConfirmationAsync(this, incomeRecord);
        if (result)
        {
            await personService.DeleteIncomeRecordAsync(new(incomeRecord.Id, Id.Value));
            var index = Incomes.FindIndex(i => i.Id == incomeRecord.Id);
            if (index != -1)
            {
                Incomes.RemoveAt(index);
            }
        }
    }
}
