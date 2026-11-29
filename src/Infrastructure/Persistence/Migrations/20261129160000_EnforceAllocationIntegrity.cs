using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class EnforceAllocationIntegrity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddCheckConstraint(
            name: "CK_Allocations_ExactlyOneTarget",
            table: "Allocations",
            sql: "([ShelterId] IS NOT NULL AND [ResourceId] IS NULL) OR ([ShelterId] IS NULL AND [ResourceId] IS NOT NULL)");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Allocations_PositiveQuantity",
            table: "Allocations",
            sql: "[Quantity] > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Allocations_ExactlyOneTarget",
            table: "Allocations");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Allocations_PositiveQuantity",
            table: "Allocations");
    }
}
