using FinanceSplit.Client.ViewModels;
using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.Interfaces;

public interface IPersonDialogService
{
    Task<PersonDto?> CreatePersonAsync(CancellationToken cancellationToken = default);

    Task<PersonDto?> EditPersonAsync(
        PersonViewModel person,
        CancellationToken cancellationToken = default
    );

    Task<bool> ShowDeletePersonConfirmationAsync(
        PersonViewModel person,
        CancellationToken cancellationToken = default
    );
}
