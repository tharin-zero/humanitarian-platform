using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Infrastructure.Persistence;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261129173000_ReliableOutboxDelivery")]
public partial class ReliableOutboxDelivery : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "DeduplicationKey", table: "OutboxMessages",
            type: "nvarchar(200)", maxLength: 200, nullable: true);
        migrationBuilder.AddColumn<DateTime>(
            name: "EmailSentAt", table: "OutboxMessages",
            type: "datetime2", nullable: true);
        migrationBuilder.AddColumn<DateTime>(
            name: "SmsSentAt", table: "OutboxMessages",
            type: "datetime2", nullable: true);
        migrationBuilder.CreateIndex(
            name: "IX_OutboxMessages_EventType_DeduplicationKey",
            table: "OutboxMessages",
            columns: new[] { "EventType", "DeduplicationKey" },
            unique: true,
            filter: "[DeduplicationKey] IS NOT NULL");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_OutboxMessages_EventType_DeduplicationKey",
            table: "OutboxMessages");
        migrationBuilder.DropColumn(name: "DeduplicationKey", table: "OutboxMessages");
        migrationBuilder.DropColumn(name: "EmailSentAt", table: "OutboxMessages");
        migrationBuilder.DropColumn(name: "SmsSentAt", table: "OutboxMessages");
    }
}
