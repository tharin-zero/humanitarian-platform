using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261128132212_AddDonationManagement : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DonationCampaigns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CrisisEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                MonetaryTarget = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndsAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DonationCampaigns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Donors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Donors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Donations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DonorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CampaignId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CrisisEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                MaterialName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                Condition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PaymentReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RecordedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Donations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Donations_CrisisEvents_CrisisEventId",
                    column: x => x.CrisisEventId,
                    principalTable: "CrisisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Donations_DonationCampaigns_CampaignId",
                    column: x => x.CampaignId,
                    principalTable: "DonationCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Donations_Donors_DonorId",
                    column: x => x.DonorId,
                    principalTable: "Donors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DonationAllocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DonationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CrisisEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ShelterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AllocatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AllocatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DonationAllocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_DonationAllocations_CrisisEvents_CrisisEventId",
                    column: x => x.CrisisEventId,
                    principalTable: "CrisisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DonationAllocations_Donations_DonationId",
                    column: x => x.DonationId,
                    principalTable: "Donations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_DonationAllocations_Shelters_ShelterId",
                    column: x => x.ShelterId,
                    principalTable: "Shelters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DonationAllocations_CrisisEventId",
            table: "DonationAllocations",
            column: "CrisisEventId");

        migrationBuilder.CreateIndex(
            name: "IX_DonationAllocations_DonationId",
            table: "DonationAllocations",
            column: "DonationId");

        migrationBuilder.CreateIndex(
            name: "IX_DonationAllocations_ShelterId",
            table: "DonationAllocations",
            column: "ShelterId");

        migrationBuilder.CreateIndex(
            name: "IX_Donations_CampaignId_Status",
            table: "Donations",
            columns: new[] { "CampaignId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_Donations_CrisisEventId",
            table: "Donations",
            column: "CrisisEventId");

        migrationBuilder.CreateIndex(
            name: "IX_Donations_DonorId_CreatedAt",
            table: "Donations",
            columns: new[] { "DonorId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_Donors_UserId",
            table: "Donors",
            column: "UserId",
            unique: true,
            filter: "[UserId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DonationAllocations");

        migrationBuilder.DropTable(
            name: "Donations");

        migrationBuilder.DropTable(
            name: "DonationCampaigns");

        migrationBuilder.DropTable(
            name: "Donors");
    }
}
