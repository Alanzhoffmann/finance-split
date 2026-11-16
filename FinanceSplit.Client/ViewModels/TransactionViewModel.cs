using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using FinanceSplit.Contracts.Goals.DTOs;
using FinanceSplit.Contracts.People.DTOs;
using FinanceSplit.Contracts.People.Services;
using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.DTOs;
using FinanceSplit.Contracts.Transactions.Enums;
using FinanceSplit.Contracts.Transactions.Services;
using Microsoft.AspNetCore.Components;

namespace FinanceSplit.Client.ViewModels;

public partial class TransactionViewModel(
    IPersonService personService,
    ITransactionService transactionService
) : ObservableObject
{
    public async Task InitAsync(TransactionDto? transaction = null)
    {
        People ??= await personService.GetPeopleListAsync() ?? [];

        if (transaction is not null && !IsEditing)
        {
            Id = transaction.Id;
            Name = transaction.Name;
            Month = transaction.Month;
            Amount = transaction.Amount;
            SplitType = transaction.SplitType;
            PaidByPerson = transaction.PaidBy;
            SharedWith = [.. transaction.SharedWith.Select(p => p.Person)];
            Goal = transaction.Goal;
        }
        else
        {
            SplitType = SplitType.None;
        }

        if (PaidByPerson is null && People.Count > 0)
        {
            PaidByPerson = People[0];
        }
    }

    public static IReadOnlyList<(RecurrenceType Value, string Name)> RecurrenceTypes { get; } =
        Enum.GetValues<RecurrenceType>()
            .Select(r => (r, r.ToStringFast(useMetadataAttributes: true)))
            .ToList();

    public bool IsEditing => Id is not null;

    [PersistentState]
    public IReadOnlyList<PersonListDto>? People { get; set; }

    public Guid? Id { get; set; }

    [Required]
    public string? Name { get; set; }

    [Required]
    public DateOnly? Month { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal Amount { get; set; }

    [ObservableProperty]
    public partial PersonListDto? PaidByPerson { get; set; }

    [ObservableProperty]
    public partial SplitType SplitType { get; set; }
    public IReadOnlyCollection<PersonListDto> SharedWith { get; set; } = [];
    public GoalListDto? Goal { get; set; } = null;

    public bool AllowMultiselect => SplitType is not SplitType.None;

    public bool IsRecurring { get; set; }

    public RecurrenceType RecurrenceType { get; set; }

    public bool IsRecurringPeriodOfTime => RecurrenceType is RecurrenceType.PeriodOfTime;
    public bool IsRecurringNumberOfTimes => RecurrenceType is RecurrenceType.NumberOfTimes;

    public int NumberOfRecurrences { get; set; }
    public DateOnly? LastMonth { get; set; }
    public bool IsSplit { get; set; }

    public CreateTransactionCommand GetCreateCommand()
    {
        if (SplitType is SplitType.None && SharedWith.Count > 1)
        {
            SharedWith = [SharedWith.First()];
        }

        RecurrenceTransactionSetup? recurrenceSetup = null;
        if (IsRecurring)
        {
            recurrenceSetup = new RecurrenceTransactionSetup(
                IsRecurringNumberOfTimes ? NumberOfRecurrences : null,
                IsRecurringPeriodOfTime && LastMonth.HasValue ? LastMonth.Value : null
            );
        }

        return new CreateTransactionCommand(
            Name ?? throw new NullReferenceException("Name is null"),
            Month ?? throw new NullReferenceException("Month is null"),
            Amount,
            PaidByPerson?.Id ?? throw new NullReferenceException("PaidByPerson is null"),
            SplitType,
            [.. SharedWith.Select(p => p.Id)],
            Goal?.Id,
            RecurrenceSetup: recurrenceSetup
        );
    }

    public UpdateTransactionCommand GetUpdateCommand()
    {
        var createCommand = GetCreateCommand();
        return new UpdateTransactionCommand(
            Id ?? throw new NullReferenceException("Id is null"),
            createCommand.Name,
            createCommand.Date,
            createCommand.Value,
            createCommand.PaidByPersonId,
            createCommand.SplitType,
            createCommand.SharedWithIds,
            createCommand.GoalId,
            createCommand.SplitSetup,
            createCommand.RecurrenceSetup
        );
    }

    public async Task<TransactionDto?> SaveTransactionAsync(
        CancellationToken cancellationToken = default
    ) =>
        !IsEditing
            ? await transactionService.CreateTransactionAsync(GetCreateCommand(), cancellationToken)
            : await transactionService.UpdateTransactionAsync(
                GetUpdateCommand(),
                cancellationToken
            );

    partial void OnSplitTypeChanged(SplitType value)
    {
        if (value is not SplitType.None && People?.Count == 2)
        {
            SharedWith = [.. People];
        }
    }

    partial void OnPaidByPersonChanged(PersonListDto? value)
    {
        if (SplitType is SplitType.None)
        {
            SharedWith = value is not null ? [value] : [];
        }
    }
}
