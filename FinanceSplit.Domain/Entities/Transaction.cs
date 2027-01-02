namespace FinanceSplit.Domain.Entities;

public class Transaction : TransactionTemplate
{
    private Recurrence? _recurrence;

    public Recurrence? Recurrence
    {
        get => _recurrence;
        init => _recurrence = value;
    }

    public void UpdateRecurrence(Recurrence? recurrence)
    {
        if (recurrence?.Id != Recurrence?.Id)
        {
            _recurrence = recurrence;
        }
    }
}
