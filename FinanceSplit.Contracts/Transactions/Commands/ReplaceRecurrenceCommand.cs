using System.Text.Json.Serialization;

namespace FinanceSplit.Contracts.Transactions.Commands;

public record ReplaceRecurrenceCommand([property: JsonIgnore] Guid Id);
