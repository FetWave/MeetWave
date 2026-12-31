using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetWave.Migrations;

/// <inheritdoc />
public partial class _20261230235936_addEmailQeueuing : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EmailQueue",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SendAtDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Success = table.Column<bool>(type: "bit", nullable: true),
                AttemptCount = table.Column<int>(type: "int", nullable: false),
                Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RecipientsCSV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CalendarEventId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EventRecipientFilter = table.Column<int>(type: "int", nullable: true),
                EmailDomain = table.Column<int>(type: "int", nullable: true),
                EventId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmailQueue", x => x.Id);
                table.ForeignKey(
                    name: "FK_EmailQueue_Events_EventId",
                    column: x => x.EventId,
                    principalTable: "Events",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_EmailQueue_EventId",
            table: "EmailQueue",
            column: "EventId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmailQueue");
    }
}
