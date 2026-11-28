using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261126220156_FixAllocationUniqueIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations",
            newName: "IX_Allocations_AssistanceRequestId_Resource");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_AssistanceRequestId_Shelter",
            table: "Allocations",
            column: "AssistanceRequestId",
            unique: true,
            filter: "[ShelterId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Allocations_AssistanceRequestId_Shelter",
            table: "Allocations");

        migrationBuilder.RenameIndex(
            name: "IX_Allocations_AssistanceRequestId_Resource",
            table: "Allocations",
            newName: "IX_Allocations_AssistanceRequestId");
    }
}
