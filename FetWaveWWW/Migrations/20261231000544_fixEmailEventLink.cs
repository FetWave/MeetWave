using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetWave.Migrations;

/// <inheritdoc />
public partial class _20261231000544_fixEmailEventLink : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmailQueue_Events_EventId",
            table: "EmailQueue");

        migrationBuilder.DropIndex(
            name: "IX_EmailQueue_EventId",
            table: "EmailQueue");

        migrationBuilder.DropColumn(
            name: "EventId",
            table: "EmailQueue");

        migrationBuilder.AlterColumn<int>(
            name: "CalendarEventId",
            table: "EmailQueue",
            type: "int",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_EmailQueue_CalendarEventId",
            table: "EmailQueue",
            column: "CalendarEventId");

        migrationBuilder.AddForeignKey(
            name: "FK_EmailQueue_Events_CalendarEventId",
            table: "EmailQueue",
            column: "CalendarEventId",
            principalTable: "Events",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmailQueue_Events_CalendarEventId",
            table: "EmailQueue");

        migrationBuilder.DropIndex(
            name: "IX_EmailQueue_CalendarEventId",
            table: "EmailQueue");

        migrationBuilder.AlterColumn<string>(
            name: "CalendarEventId",
            table: "EmailQueue",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.AddColumn<int>(
            name: "EventId",
            table: "EmailQueue",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_EmailQueue_EventId",
            table: "EmailQueue",
            column: "EventId");

        migrationBuilder.AddForeignKey(
            name: "FK_EmailQueue_Events_EventId",
            table: "EmailQueue",
            column: "EventId",
            principalTable: "Events",
            principalColumn: "Id");
    }
}
