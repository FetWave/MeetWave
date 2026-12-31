using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetWave.Migrations;

/// <inheritdoc />
public partial class _20261231011612_refactorMessages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "EmailDomain",
            table: "EmailQueue",
            newName: "Domain");

        migrationBuilder.CreateTable(
            name: "MessageQueue",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RecipientsGuidCSV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SendAtDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                Success = table.Column<bool>(type: "bit", nullable: true),
                AttemptCount = table.Column<int>(type: "int", nullable: false),
                Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CalendarEventId = table.Column<int>(type: "int", nullable: true),
                EventRecipientFilter = table.Column<int>(type: "int", nullable: true),
                Domain = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MessageQueue", x => x.Id);
                table.ForeignKey(
                    name: "FK_MessageQueue_AspNetUsers_SenderId",
                    column: x => x.SenderId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MessageQueue_Events_CalendarEventId",
                    column: x => x.CalendarEventId,
                    principalTable: "Events",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_MessageQueue_CalendarEventId",
            table: "MessageQueue",
            column: "CalendarEventId");

        migrationBuilder.CreateIndex(
            name: "IX_MessageQueue_SenderId",
            table: "MessageQueue",
            column: "SenderId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MessageQueue");

        migrationBuilder.RenameColumn(
            name: "Domain",
            table: "EmailQueue",
            newName: "EmailDomain");
    }
}
