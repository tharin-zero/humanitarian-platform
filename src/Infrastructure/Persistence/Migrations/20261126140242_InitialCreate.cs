using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261126140242_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AuditEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PerformedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Details = table.Column<string>(type: "nvarchar(max)", nullable: false),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditEvents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CrisisEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CrisisEvents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Resources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                QuantityAvailable = table.Column<int>(type: "int", nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Resources", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Shelters",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                CurrentOccupancy = table.Column<int>(type: "int", nullable: false),
                IsOpen = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shelters", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AssistanceRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AidNeeded = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PeopleAffected = table.Column<int>(type: "int", nullable: false),
                Urgency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Latitude = table.Column<double>(type: "float", nullable: false),
                Longitude = table.Column<double>(type: "float", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RequestedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CrisisEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssistanceRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssistanceRequests_CrisisEvents_CrisisEventId",
                    column: x => x.CrisisEventId,
                    principalTable: "CrisisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AssistanceRequests_Users_RequestedByUserId",
                    column: x => x.RequestedByUserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AiRecommendations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SuggestedUrgency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Confidence = table.Column<double>(type: "float", nullable: false),
                Rationale = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FinalUrgency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReviewedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ReviewReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AiRecommendations", x => x.Id);
                table.ForeignKey(
                    name: "FK_AiRecommendations_AssistanceRequests_AssistanceRequestId",
                    column: x => x.AssistanceRequestId,
                    principalTable: "AssistanceRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Allocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ShelterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Quantity = table.Column<int>(type: "int", nullable: false),
                AllocatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AllocatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Allocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Allocations_AssistanceRequests_AssistanceRequestId",
                    column: x => x.AssistanceRequestId,
                    principalTable: "AssistanceRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Allocations_Resources_ResourceId",
                    column: x => x.ResourceId,
                    principalTable: "Resources",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Allocations_Shelters_ShelterId",
                    column: x => x.ShelterId,
                    principalTable: "Shelters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "CrisisEvents",
            columns: new[] { "Id", "Description", "IsActive", "Name", "StartedAt", "Type" },
            values: new object[] { new Guid("22222222-2222-2222-2222-222222222222"), "Seed Crisis used for testing.", true, "Southern Province Floods", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Flood" });

        migrationBuilder.InsertData(
            table: "Users",
            columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "Role" },
            values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 11, 26, 0, 0, 0, 0, DateTimeKind.Utc), "citizen@test.local", "Test Citizen", true, "SEED-ONLY-NOT-A-REAL-HASH", "Citizen" });

        migrationBuilder.CreateIndex(
            name: "IX_AiRecommendations_AssistanceRequestId",
            table: "AiRecommendations",
            column: "AssistanceRequestId");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_AssistanceRequestId",
            table: "Allocations",
            column: "AssistanceRequestId");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_ResourceId",
            table: "Allocations",
            column: "ResourceId");

        migrationBuilder.CreateIndex(
            name: "IX_Allocations_ShelterId",
            table: "Allocations",
            column: "ShelterId");

        migrationBuilder.CreateIndex(
            name: "IX_AssistanceRequests_CrisisEventId",
            table: "AssistanceRequests",
            column: "CrisisEventId");

        migrationBuilder.CreateIndex(
            name: "IX_AssistanceRequests_RequestedByUserId",
            table: "AssistanceRequests",
            column: "RequestedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AiRecommendations");

        migrationBuilder.DropTable(
            name: "Allocations");

        migrationBuilder.DropTable(
            name: "AuditEvents");

        migrationBuilder.DropTable(
            name: "AssistanceRequests");

        migrationBuilder.DropTable(
            name: "Resources");

        migrationBuilder.DropTable(
            name: "Shelters");

        migrationBuilder.DropTable(
            name: "CrisisEvents");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
