using FinanceSplit.Contracts.Transactions.Commands;
using FinanceSplit.Contracts.Transactions.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FinanceSplit.Api.Endpoints;

internal static class TransactionEndpoints
{
    public static RouteGroupBuilder MapTransactionEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("transaction").WithTags("Transactions");

        group.MapGet(
            "",
            async (
                DateOnly? month,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) => await transactionService.GetTransactionsAsync(month, cancellationToken)
        );

        group.MapPost(
            "",
            async (
                CreateTransactionCommand command,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                var transaction = await transactionService.CreateTransactionAsync(
                    command,
                    cancellationToken
                );

                return transaction is null ? Results.NotFound() : TypedResults.Ok(transaction);
            }
        );

        group.MapPut(
            "{id:guid}",
            async (
                Guid id,
                UpdateTransactionCommand command,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                var transaction = await transactionService.UpdateTransactionAsync(
                    command with
                    {
                        Id = id,
                    },
                    cancellationToken
                );

                return transaction is null ? Results.NotFound() : TypedResults.Ok(transaction);
            }
        );

        group.MapDelete(
            "{id:guid}",
            async (
                Guid id,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                await transactionService.DeleteTransactionAsync(new(id), cancellationToken);
                return Results.NoContent();
            }
        );

        group.MapRecurringTransactionEndpoints();

        return group;
    }

    public static RouteGroupBuilder MapRecurringTransactionEndpoints(
        this IEndpointRouteBuilder routes
    )
    {
        var group = routes.MapGroup("recurring");

        group.MapPost(
            "",
            async (
                CreateRecurrenceCommand command,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                var transaction = await transactionService.CreateRecurrenceAsync(
                    command,
                    cancellationToken
                );

                return transaction is null ? Results.NotFound() : TypedResults.Ok(transaction);
            }
        );

        group.MapPut(
            "{recurrenceId:guid}",
            async (
                Guid recurrenceId,
                UpdateRecurrenceCommand command,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                var transaction = await transactionService.UpdateRecurrenceAsync(
                    command with
                    {
                        Id = recurrenceId,
                    },
                    cancellationToken
                );

                return transaction is null ? Results.NotFound() : TypedResults.Ok(transaction);
            }
        );

        group.MapPut(
            "{id:guid}/replace",
            async (
                Guid id,
                ReplaceRecurrenceCommand command,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                var transaction = await transactionService.ReplaceRecurrenceAsync(
                    command with
                    {
                        Id = id,
                    },
                    cancellationToken
                );

                return transaction is null ? Results.NotFound() : TypedResults.Ok(transaction);
            }
        );

        group.MapDelete(
            "{id:guid}",
            async (
                Guid id,
                ITransactionService transactionService,
                CancellationToken cancellationToken = default
            ) =>
            {
                await transactionService.DeleteRecurrenceAsync(new(id), cancellationToken);
                return Results.NoContent();
            }
        );

        return group;
    }
}
