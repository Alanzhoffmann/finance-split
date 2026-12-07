using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.ViewModels.Factories;

public sealed class PersonViewModelFactory(IServiceProvider serviceProvider)
{
    public PersonViewModel Create(PersonDto? person = null)
    {
        var viewModel = ActivatorUtilities.CreateInstance<PersonViewModel>(serviceProvider);
        viewModel.Initialize(person);

        return viewModel;
    }
}
