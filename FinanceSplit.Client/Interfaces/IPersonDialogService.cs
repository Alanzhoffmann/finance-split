using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.Interfaces;

public interface IPersonDialogService
{
    Task<PersonDto?> CreatePersonAsync();

    Task<PersonDto?> EditPersonAsync(PersonViewModel person);

    Task<bool> ShowDeletePersonConfirmationAsync(PersonViewModel person);

    Task<IncomeRecordDto?> CreateIncomeAsync(PersonViewModel person);

    Task<IncomeRecordDto?> EditIncomeAsync(PersonViewModel person, IncomeRecordDto incomeRecord);

    Task<bool> ShowDeleteIncomeConfirmationAsync(
        PersonViewModel person,
        IncomeRecordDto incomeRecord
    );
}
