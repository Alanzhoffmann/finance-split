using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinanceSplit.Data.Migrations;

/// <inheritdoc />
public partial class _20261214204940_UpdateRecurrence : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Recurrence_RecurrenceId",
            table: "Transactions");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Recurrence",
            table: "Recurrence");

        migrationBuilder.RenameTable(
            name: "Recurrence",
            newName: "Recurrences");

        migrationBuilder.RenameColumn(
            name: "Amount",
            table: "Recurrences",
            newName: "Value");

        migrationBuilder.AddColumn<Guid>(
            name: "GoalId",
            table: "Recurrences",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<DateOnly>(
            name: "Month",
            table: "Recurrences",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1));

        migrationBuilder.AddColumn<string>(
            name: "Name",
            table: "Recurrences",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "PaidById",
            table: "Recurrences",
            type: "TEXT",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<int>(
            name: "SplitType",
            table: "Recurrences",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddPrimaryKey(
            name: "PK_Recurrences",
            table: "Recurrences",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "PersonRecurrence",
            columns: table => new
            {
                RecurrenceId = table.Column<Guid>(type: "TEXT", nullable: false),
                SharedWithId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PersonRecurrence", x => new { x.RecurrenceId, x.SharedWithId });
                table.ForeignKey(
                    name: "FK_PersonRecurrence_People_SharedWithId",
                    column: x => x.SharedWithId,
                    principalTable: "People",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PersonRecurrence_Recurrences_RecurrenceId",
                    column: x => x.RecurrenceId,
                    principalTable: "Recurrences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Recurrences_GoalId",
            table: "Recurrences",
            column: "GoalId");

        migrationBuilder.CreateIndex(
            name: "IX_Recurrences_PaidById",
            table: "Recurrences",
            column: "PaidById");

        migrationBuilder.CreateIndex(
            name: "IX_PersonRecurrence_SharedWithId",
            table: "PersonRecurrence",
            column: "SharedWithId");

        migrationBuilder.AddForeignKey(
            name: "FK_Recurrences_Goals_GoalId",
            table: "Recurrences",
            column: "GoalId",
            principalTable: "Goals",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Recurrences_People_PaidById",
            table: "Recurrences",
            column: "PaidById",
            principalTable: "People",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Recurrences_RecurrenceId",
            table: "Transactions",
            column: "RecurrenceId",
            principalTable: "Recurrences",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Recurrences_Goals_GoalId",
            table: "Recurrences");

        migrationBuilder.DropForeignKey(
            name: "FK_Recurrences_People_PaidById",
            table: "Recurrences");

        migrationBuilder.DropForeignKey(
            name: "FK_Transactions_Recurrences_RecurrenceId",
            table: "Transactions");

        migrationBuilder.DropTable(
            name: "PersonRecurrence");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Recurrences",
            table: "Recurrences");

        migrationBuilder.DropIndex(
            name: "IX_Recurrences_GoalId",
            table: "Recurrences");

        migrationBuilder.DropIndex(
            name: "IX_Recurrences_PaidById",
            table: "Recurrences");

        migrationBuilder.DropColumn(
            name: "GoalId",
            table: "Recurrences");

        migrationBuilder.DropColumn(
            name: "Month",
            table: "Recurrences");

        migrationBuilder.DropColumn(
            name: "Name",
            table: "Recurrences");

        migrationBuilder.DropColumn(
            name: "PaidById",
            table: "Recurrences");

        migrationBuilder.DropColumn(
            name: "SplitType",
            table: "Recurrences");

        migrationBuilder.RenameTable(
            name: "Recurrences",
            newName: "Recurrence");

        migrationBuilder.RenameColumn(
            name: "Value",
            table: "Recurrence",
            newName: "Amount");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Recurrence",
            table: "Recurrence",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Transactions_Recurrence_RecurrenceId",
            table: "Transactions",
            column: "RecurrenceId",
            principalTable: "Recurrence",
            principalColumn: "Id");
    }
}
