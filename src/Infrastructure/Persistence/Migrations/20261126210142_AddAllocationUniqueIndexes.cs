using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261126210142_AddAllocationUniqueIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations",
            column: "AssistanceRequestId",
            unique: true,
            filter: "[ResourceId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations",
            column: "AssistanceRequestId");
    }
}
