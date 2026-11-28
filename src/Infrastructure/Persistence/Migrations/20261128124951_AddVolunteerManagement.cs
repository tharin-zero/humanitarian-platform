using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261128124951_AddVolunteerManagement : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Volunteers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrganisationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EmergencyContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                EmergencyContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Volunteers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Volunteers_Organisations_OrganisationId",
                    column: x => x.OrganisationId,
                    principalTable: "Organisations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Volunteers_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VolunteerAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VolunteerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CrisisEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrganisationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                OperationalArea = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                StartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AssignedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                VerifiedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletionNotes = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VolunteerAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_VolunteerAssignments_CrisisEvents_CrisisEventId",
                    column: x => x.CrisisEventId,
                    principalTable: "CrisisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_VolunteerAssignments_Volunteers_VolunteerId",
                    column: x => x.VolunteerId,
                    principalTable: "Volunteers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VolunteerAvailabilities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VolunteerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AvailableFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                AvailableTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                OperationalArea = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VolunteerAvailabilities", x => x.Id);
                table.ForeignKey(
                    name: "FK_VolunteerAvailabilities_Volunteers_VolunteerId",
                    column: x => x.VolunteerId,
                    principalTable: "Volunteers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VolunteerSkills",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                VolunteerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Proficiency = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VolunteerSkills", x => x.Id);
                table.ForeignKey(
                    name: "FK_VolunteerSkills_Volunteers_VolunteerId",
                    column: x => x.VolunteerId,
                    principalTable: "Volunteers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_VolunteerAssignments_CrisisEventId",
            table: "VolunteerAssignments",
            column: "CrisisEventId");

        migrationBuilder.CreateIndex(
            name: "IX_VolunteerAssignments_VolunteerId_StartsAt_EndsAt",
            table: "VolunteerAssignments",
            columns: new[] { "VolunteerId", "StartsAt", "EndsAt" });

        migrationBuilder.CreateIndex(
            name: "IX_VolunteerAvailabilities_VolunteerId",
            table: "VolunteerAvailabilities",
            column: "VolunteerId");

        migrationBuilder.CreateIndex(
            name: "IX_Volunteers_OrganisationId",
            table: "Volunteers",
            column: "OrganisationId");

        migrationBuilder.CreateIndex(
            name: "IX_Volunteers_UserId",
            table: "Volunteers",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_VolunteerSkills_VolunteerId",
            table: "VolunteerSkills",
            column: "VolunteerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "VolunteerAssignments");

        migrationBuilder.DropTable(
            name: "VolunteerAvailabilities");

        migrationBuilder.DropTable(
            name: "VolunteerSkills");

        migrationBuilder.DropTable(
            name: "Volunteers");
    }
}
