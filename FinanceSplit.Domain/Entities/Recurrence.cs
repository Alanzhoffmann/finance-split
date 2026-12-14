using FinanceSplit.Contracts.Transactions.Enums;
using FinanceSplit.Domain.Interfaces;

namespace FinanceSplit.Domain.Entities;

public class Recurrence : BaseEntity, ISharedAmount
{
    private string? _name;
    private decimal _value;
    private DateOnly _month;
    private SplitType _splitType = SplitType.Even;
    private Person? _paidBy;
    private List<Person> _sharedWith = [];
    private Goal? _goal;
    private readonly List<Transaction> _transactions = [];

    public required string Name
    {
        get => _name ?? throw new NullReferenceException("_name is null");
        init => _name = value;
    }

    public required decimal Value
    {
        get => _value;
        init => _value = value;
    }

    public required DateOnly Month
    {
        get => _month;
        init => _month = value.Day == 1 ? value : new(value.Year, value.Month, 1);
    }

    public SplitType SplitType
    {
        get => _splitType;
        init => _splitType = value;
    }

    public required Person PaidBy
    {
        get => _paidBy ?? throw new NullReferenceException("_paidBy is null");
        init => _paidBy = value;
    }

    public IReadOnlyList<Person> SharedWith
    {
        get => _sharedWith;
        init => _sharedWith = [.. value];
    }
    public Goal? Goal
    {
        get => _goal;
        init => _goal = value;
    }

    public RecurrenceType Type { get; init; }
    public int? NumberOfRecurrences { get; init; }
    public IReadOnlyList<Transaction> Transactions
    {
        get => _transactions;
        init => _transactions = [.. value];
    }

    public DateOnly? LastMonth { get; init; }
    public bool Ended { get; private set; } = false;

    public static Recurrence SplitInstallments(Transaction transaction, int numberOfInstallments)
    {
        var installments = Math.Round(
            transaction.Value / numberOfInstallments,
            2,
            MidpointRounding.ToZero
        );

        IReadOnlyList<Transaction> transactions =
        [
            .. Enumerable
                .Range(0, numberOfInstallments)
                .Select(i => new Transaction()
                {
                    Name = $"{transaction.Name} {i + 1}/{numberOfInstallments}",
                    Month = transaction.Month.AddMonths(i),
                    PaidBy = transaction.PaidBy,
                    Value = installments,
                    SharedWith = transaction.SharedWith,
                    SplitType = transaction.SplitType,
                }),
        ];

        // make sure all transactions sum up to the original amount by adding the remainder to the last one
        transactions[^1].AddValue(transaction.Value - transactions.Sum(t => t.Value));

        return new()
        {
            Name = transaction.Name,
            Month = transaction.Month,
            Value = transaction.Value,
            SplitType = transaction.SplitType,
            PaidBy = transaction.PaidBy,
            SharedWith = transaction.SharedWith,
            Goal = transaction.Goal,
            NumberOfRecurrences = numberOfInstallments,
            Transactions = transactions,
            Ended = true,
        };
    }

    public void EndRecurrence(DateOnly month)
    {
        var lastMonth = Type switch
        {
            RecurrenceType.NumberOfTimes when NumberOfRecurrences is not null => Month.AddMonths(
                NumberOfRecurrences.Value
            ),
            RecurrenceType.PeriodOfTime when LastMonth is not null => LastMonth,
            _ => month,
        };

        if (month < lastMonth)
        {
            lastMonth = month;
        }

        for (var i = Month; i < lastMonth; i = i.AddMonths(1))
        {
            var monthTransaction = GetTransactionForMonth(i);
            if (monthTransaction is null)
            {
                continue;
            }

            if (
                monthTransaction.Id == default
                || !Transactions.Any(t => t.Id == monthTransaction.Id)
            )
            {
                _transactions.Add(monthTransaction);
            }
        }

        Ended = true;
    }

    public Recurrence ReplaceRecurrence(
        string name,
        DateOnly month,
        decimal value,
        SplitType splitType,
        Person paidByPerson,
        IReadOnlyList<Person> sharedWith,
        RecurrenceType type,
        int? numberOfRecurrences = null,
        DateOnly? lastMonth = null
    )
    {
        EndRecurrence(month);

        return new Recurrence
        {
            Name = name,
            Month = month,
            Value = value,
            PaidBy = paidByPerson,
            SplitType = splitType,
            SharedWith = sharedWith,
            NumberOfRecurrences = numberOfRecurrences is not null
                ? numberOfRecurrences - Transactions.Count
                : null,
            LastMonth = lastMonth,
            Type = type,
        };
    }

    public void Update(string name, DateOnly month, decimal value, SplitType splitType)
    {
        _name = name;
        _month = month;
        _value = value;
        _splitType = splitType;

        foreach (var item in Transactions)
        {
            item.Update(name, month, value, splitType);
        }
    }

    public void UpdatePaidBy(Person paidByPerson)
    {
        if (paidByPerson.Id == PaidBy.Id)
        {
            return;
        }

        _paidBy = paidByPerson;

        foreach (var item in Transactions)
        {
            item.UpdatePaidBy(paidByPerson);
        }
    }

    public void UpdateSharedWith(List<Person> sharedWith)
    {
        if (sharedWith.Select(p => p.Id).SequenceEqual(SharedWith.Select(p => p.Id)))
        {
            return;
        }

        _sharedWith = sharedWith;

        foreach (var item in Transactions)
        {
            item.UpdateSharedWith(sharedWith);
        }
    }

    public void UpdateGoal(Goal? goal)
    {
        if (_goal?.Id == goal?.Id)
        {
            return;
        }

        _goal = goal;

        foreach (var item in Transactions)
        {
            item.UpdateGoal(goal);
        }
    }

    private bool IsForMonth(DateOnly month) =>
        Type is RecurrenceType.Forever
        || LastMonth >= month
        || (NumberOfRecurrences is not null && Month.AddMonths(NumberOfRecurrences.Value) > month);

    public bool CanAddNewTransaction(DateOnly month)
    {
        if (!IsForMonth(month))
        {
            return false;
        }

        // Check if that transaction has been added already
        return !Transactions.Any(t => t.Month == month);
    }

    public Transaction? GetTransactionForMonth(DateOnly month)
    {
        var transactionForMonth = Transactions.FirstOrDefault(t => t.Month == month);
        if (transactionForMonth is not null)
        {
            return transactionForMonth;
        }

        if (!CanAddNewTransaction(month))
        {
            return null;
        }

        return new Transaction
        {
            Month = month,
            Name = Name,
            PaidBy = PaidBy,
            Value = Value,
            Recurrence = this,
            SharedWith = SharedWith,
            SplitType = SplitType,
            Goal = Goal,
        };
    }
}
