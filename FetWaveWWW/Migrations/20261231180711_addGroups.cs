using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetWave.Migrations;

/// <inheritdoc />
public partial class _20261231180711_addGroups : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Group",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UniqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                CreatedTS = table.Column<DateTime>(type: "datetime2", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RegionId = table.Column<int>(type: "int", nullable: true),
                Private = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Group", x => x.Id);
                table.ForeignKey(
                    name: "FK_Group_AspNetUsers_CreatedUserId",
                    column: x => x.CreatedUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Group_Regions_RegionId",
                    column: x => x.RegionId,
                    principalTable: "Regions",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "GroupRole",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GroupId = table.Column<int>(type: "int", nullable: false),
                RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Priority = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupRole", x => x.Id);
                table.ForeignKey(
                    name: "FK_GroupRole_Group_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Group",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GroupUser",
            columns: table => new
            {
                GroupId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Approved = table.Column<bool>(type: "bit", nullable: false),
                Banned = table.Column<bool>(type: "bit", nullable: false),
                TimeOutUntil = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupUser", x => new { x.GroupId, x.UserId });
                table.ForeignKey(
                    name: "FK_GroupUser_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GroupUser_Group_GroupId",
                    column: x => x.GroupId,
                    principalTable: "Group",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "GroupRolePermission",
            columns: table => new
            {
                GroupRoleId = table.Column<int>(type: "int", nullable: false),
                Permission = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupRolePermission", x => new { x.GroupRoleId, x.Permission });
                table.ForeignKey(
                    name: "FK_GroupRolePermission_GroupRole_GroupRoleId",
                    column: x => x.GroupRoleId,
                    principalTable: "GroupRole",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Group_CreatedUserId",
            table: "Group",
            column: "CreatedUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Group_RegionId",
            table: "Group",
            column: "RegionId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupRole_GroupId",
            table: "GroupRole",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupUser_UserId",
            table: "GroupUser",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GroupRolePermission");

        migrationBuilder.DropTable(
            name: "GroupUser");

        migrationBuilder.DropTable(
            name: "GroupRole");

        migrationBuilder.DropTable(
            name: "Group");
    }
}
