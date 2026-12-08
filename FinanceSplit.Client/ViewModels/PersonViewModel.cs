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
    IMessenger messenger,
    IncomeRecordListViewModel incomeRecordListViewModel
)
{
    public Guid? Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public IncomeRecordListViewModel Incomes { get; } = incomeRecordListViewModel;

    [MemberNotNullWhen(true, nameof(Id))]
    public bool IsEditing => Id is not null;

    public void Initialize(PersonDto? person = null)
    {
        if (person is not null)
        {
            Id = person.Id;
            Name = person.Name;

            Incomes.Initialize(person.Id, person.Incomes);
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
}
