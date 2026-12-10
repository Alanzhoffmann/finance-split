using System.Text.Json.Serialization;
using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.DTOs;
using FinanceSplit.Contracts.Transactions.Services;

namespace FinanceSplit.Client.Clients;

internal partial class TransactionService(HttpClient client) : ITransactionService
{
    public async Task<IReadOnlyList<TransactionDto>?> GetTransactionsAsync(
        DateOnly? month = null,
        CancellationToken cancellationToken = default
    )
    {
        var route = month is not null ? $"api/transaction?month={month}" : "api/transaction";
        return await client.GetFromJsonAsync(
            route,
            TransactionSerializerContext.Default.IReadOnlyListTransactionDto,
            cancellationToken: cancellationToken
        );
    }

    public async Task<TransactionDto?> CreateTransactionAsync(
        CreateTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PostAsJsonAsync(
            "api/transaction",
            command,
            TransactionSerializerContext.Default.CreateTransactionCommand,
            cancellationToken
        );
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync(
            TransactionSerializerContext.Default.TransactionDto,
            cancellationToken
        );
    }

    public async Task<TransactionDto?> UpdateTransactionAsync(
        UpdateTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PutAsJsonAsync(
            $"api/transaction/{command.Id}",
            command,
            TransactionSerializerContext.Default.UpdateTransactionCommand,
            cancellationToken
        );
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync(
            TransactionSerializerContext.Default.TransactionDto,
            cancellationToken
        );
    }

    public async Task DeleteTransactionAsync(
        DeleteTransactionCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.DeleteAsync($"api/transaction/{command.Id}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<TransactionDto?> UpdateRecurrenceAsync(
        UpdateRecurrenceCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PutAsJsonAsync(
            $"api/transaction/recurring/{command.RecurrenceId}",
            command,
            TransactionSerializerContext.Default.UpdateRecurrenceCommand,
            cancellationToken
        );
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync(
            TransactionSerializerContext.Default.TransactionDto,
            cancellationToken
        );
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(IReadOnlyList<TransactionDto>))]
    [JsonSerializable(typeof(CreateTransactionCommand))]
    [JsonSerializable(typeof(UpdateTransactionCommand))]
    [JsonSerializable(typeof(UpdateRecurrenceCommand))]
    partial class TransactionSerializerContext : JsonSerializerContext;
}
