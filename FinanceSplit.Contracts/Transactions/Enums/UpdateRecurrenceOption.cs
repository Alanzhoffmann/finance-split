using System.Runtime.Serialization;
using NetEscapades.EnumGenerators;

namespace FinanceSplit.Contracts.Transactions.Enums;

[EnumExtensions]
public enum UpdateRecurrenceOption
{
    [EnumMember(Value = "Only this transaction")]
    Transaction,

    [EnumMember(Value = "All future transactions")]
    Future,

    [EnumMember(Value = "All future and previous transactions")]
    All,
}
