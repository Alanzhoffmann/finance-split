using System.Text.Json.Serialization;
using FinanceSplit.Contracts.People.Commands;
using FinanceSplit.Contracts.People.DTOs;
using FinanceSplit.Contracts.People.Services;
using Microsoft.Extensions.Caching.Hybrid;

namespace FinanceSplit.Client.Clients;

internal partial class PersonService(HttpClient client, HybridCache cache) : IPersonService
{
    private const string _peopleCacheTag = "people";
    private const string _incomeRecordCacheTag = "income-record";

    public async Task<IReadOnlyList<PersonDto>?> GetPeopleAsync(
        CancellationToken cancellationToken = default
    ) =>
        await cache.GetOrCreateAsync(
            "People",
            async (ct) =>
                await client.GetFromJsonAsync(
                    "api/person",
                    PersonSerializerContext.Default.IReadOnlyListPersonDto,
                    cancellationToken: ct
                ),
            tags: [_peopleCacheTag, _incomeRecordCacheTag],
            cancellationToken: cancellationToken
        );

    public async Task<IReadOnlyList<PersonListDto>?> GetPeopleListAsync(
        CancellationToken cancellationToken = default
    ) =>
        await cache.GetOrCreateAsync(
            "PeopleList",
            async (ct) =>
                await client.GetFromJsonAsync(
                    "api/person/list",
                    PersonSerializerContext.Default.IReadOnlyListPersonListDto,
                    cancellationToken: ct
                ),
            tags: [_peopleCacheTag],
            cancellationToken: cancellationToken
        );

    public async Task<PersonDto?> CreatePersonAsync(
        CreatePersonCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PostAsJsonAsync(
            "api/person",
            command,
            PersonSerializerContext.Default.CreatePersonCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_peopleCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            PersonSerializerContext.Default.PersonDto,
            cancellationToken
        );
    }

    public async Task<PersonDto?> UpdatePersonAsync(
        UpdatePersonCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PutAsJsonAsync(
            $"api/person/{command.Id}",
            command,
            PersonSerializerContext.Default.UpdatePersonCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_peopleCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            PersonSerializerContext.Default.PersonDto,
            cancellationToken
        );
    }

    public async Task DeletePersonAsync(
        DeletePersonCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.DeleteAsync($"api/person/{command.Id}", cancellationToken);

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_peopleCacheTag, cancellationToken);
    }

    public async Task<IncomeRecordDto?> CreateIncomeRecordAsync(
        CreateIncomeRecordCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PostAsJsonAsync(
            $"api/person/{command.PersonId}/income",
            command,
            PersonSerializerContext.Default.CreateIncomeRecordCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_incomeRecordCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            PersonSerializerContext.Default.IncomeRecordDto,
            cancellationToken
        );
    }

    public async Task<IncomeRecordDto?> UpdateIncomeRecordAsync(
        UpdateIncomeRecordCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PutAsJsonAsync(
            $"api/person/{command.PersonId}/income/{command.Id}",
            command,
            PersonSerializerContext.Default.UpdateIncomeRecordCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_incomeRecordCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            PersonSerializerContext.Default.IncomeRecordDto,
            cancellationToken
        );
    }

    public async Task DeleteIncomeRecordAsync(
        DeleteIncomeRecordCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.DeleteAsync(
            $"api/person/{command.PersonId}/income/{command.Id}",
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_incomeRecordCacheTag, cancellationToken);
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(IReadOnlyList<PersonDto>))]
    [JsonSerializable(typeof(IReadOnlyList<PersonListDto>))]
    [JsonSerializable(typeof(CreatePersonCommand))]
    [JsonSerializable(typeof(UpdatePersonCommand))]
    [JsonSerializable(typeof(CreateIncomeRecordCommand))]
    [JsonSerializable(typeof(UpdateIncomeRecordCommand))]
    partial class PersonSerializerContext : JsonSerializerContext;
}
