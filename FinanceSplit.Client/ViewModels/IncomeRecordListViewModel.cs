using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FinanceSplit.Client.Interfaces;
using FinanceSplit.Client.ViewModels.Factories;
using FinanceSplit.Client.ViewModels.Messages;
using FinanceSplit.Contracts.People.DTOs;

namespace FinanceSplit.Client.ViewModels;

public partial class IncomeRecordListViewModel(
    IncomeRecordViewModelFactory viewModelFactory,
    IIncomeRecordDialogService dialogService,
    IMessenger messenger
) : ObservableRecipient(messenger), IRecipient<IncomeRecordDeletedMessage>
{
    private static readonly CultureInfo _enGb = CultureInfo.GetCultureInfo("en-GB");

    public Guid PersonId { get; private set; }
    public List<IncomeRecordViewModel> Incomes { get; private set; } = [];

    public void Initialize(Guid personId, IEnumerable<IncomeRecordDto> incomes)
    {
        IsActive = true;

        PersonId = personId;
        Incomes = [.. incomes.Select(i => viewModelFactory.Create(personId, i))];
    }

    public static string FormatGroupedIncomeSum(IEnumerable<IncomeRecordViewModel> incomeRecords) =>
        incomeRecords.Sum((e) => e.Amount).ToString("C", _enGb);

    [RelayCommand]
    private async Task CreateIncomeRecordAsync()
    {
        var newIncome = await dialogService.CreateIncomeAsync(PersonId);
        if (newIncome is not null)
        {
            Incomes.Add(viewModelFactory.Create(PersonId, newIncome));
            Incomes.Sort((x, y) => (x.Month ?? DateOnly.MinValue).CompareTo(y.Month));
        }
    }

    public void Receive(IncomeRecordDeletedMessage message)
    {
        var index = Incomes.FindIndex(p => p.Id == message.Id);
        if (index != -1)
        {
            Incomes.RemoveAt(index);
        }
    }
}
