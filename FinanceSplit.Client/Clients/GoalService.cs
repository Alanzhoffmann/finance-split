using System.Text.Json.Serialization;
using FinanceSplit.Contracts.Goals.Commands;
using FinanceSplit.Contracts.Goals.DTOs;
using FinanceSplit.Contracts.Goals.Services;
using Microsoft.Extensions.Caching.Hybrid;

namespace FinanceSplit.Client.Clients;

internal partial class GoalService(HttpClient client, HybridCache cache) : IGoalService
{
    private const string _goalsCacheTag = "goals";

    public async Task<IReadOnlyList<GoalDto>?> GetGoalsAsync(
        CancellationToken cancellationToken = default
    ) =>
        await cache.GetOrCreateAsync(
            "Goals",
            async (ct) =>
                await client.GetFromJsonAsync(
                    "api/goals",
                    GoalSerializerContext.Default.IReadOnlyListGoalDto,
                    ct
                ),
            tags: [_goalsCacheTag],
            cancellationToken: cancellationToken
        );

    public async Task<IReadOnlyList<GoalListDto>?> GetGoalsListAsync(
        CancellationToken cancellationToken = default
    ) =>
        await cache.GetOrCreateAsync(
            "GoalsList",
            async (ct) =>
                await client.GetFromJsonAsync(
                    "api/goals/list",
                    GoalSerializerContext.Default.IReadOnlyListGoalListDto,
                    ct
                ),
            tags: [_goalsCacheTag],
            cancellationToken: cancellationToken
        );

    public async Task<GoalDto?> CreateGoalAsync(
        CreateGoalCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PostAsJsonAsync(
            $"api/goals",
            command,
            GoalSerializerContext.Default.CreateGoalCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_goalsCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            GoalSerializerContext.Default.GoalDto,
            cancellationToken
        );
    }

    public async Task<GoalDto?> UpdateGoalAsync(
        UpdateGoalCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.PutAsJsonAsync(
            $"api/goals/{command.Id}",
            command,
            GoalSerializerContext.Default.UpdateGoalCommand,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_goalsCacheTag, cancellationToken);

        return await response.Content.ReadFromJsonAsync(
            GoalSerializerContext.Default.GoalDto,
            cancellationToken
        );
    }

    public async Task DeleteGoalAsync(
        DeleteGoalCommand command,
        CancellationToken cancellationToken = default
    )
    {
        var response = await client.DeleteAsync($"api/goals/{command.Id}", cancellationToken);

        response.EnsureSuccessStatusCode();

        await cache.RemoveByTagAsync(_goalsCacheTag, cancellationToken);
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(IReadOnlyList<GoalDto>))]
    [JsonSerializable(typeof(IReadOnlyList<GoalListDto>))]
    [JsonSerializable(typeof(CreateGoalCommand))]
    [JsonSerializable(typeof(UpdateGoalCommand))]
    partial class GoalSerializerContext : JsonSerializerContext;
}
