using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetWave.Migrations;

/// <inheritdoc />
public partial class _20261231183639_addGUKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Group_AspNetUsers_CreatedUserId",
            table: "Group");

        migrationBuilder.DropForeignKey(
            name: "FK_Group_Regions_RegionId",
            table: "Group");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupRole_Group_GroupId",
            table: "GroupRole");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupRolePermission_GroupRole_GroupRoleId",
            table: "GroupRolePermission");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupUser_AspNetUsers_UserId",
            table: "GroupUser");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupUser_Group_GroupId",
            table: "GroupUser");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupUser",
            table: "GroupUser");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupRolePermission",
            table: "GroupRolePermission");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupRole",
            table: "GroupRole");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Group",
            table: "Group");

        migrationBuilder.RenameTable(
            name: "GroupUser",
            newName: "GroupUsers");

        migrationBuilder.RenameTable(
            name: "GroupRolePermission",
            newName: "GroupRolesPermissions");

        migrationBuilder.RenameTable(
            name: "GroupRole",
            newName: "GroupRoles");

        migrationBuilder.RenameTable(
            name: "Group",
            newName: "Groups");

        migrationBuilder.RenameIndex(
            name: "IX_GroupUser_UserId",
            table: "GroupUsers",
            newName: "IX_GroupUsers_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_GroupRole_GroupId",
            table: "GroupRoles",
            newName: "IX_GroupRoles_GroupId");

        migrationBuilder.RenameIndex(
            name: "IX_Group_RegionId",
            table: "Groups",
            newName: "IX_Groups_RegionId");

        migrationBuilder.RenameIndex(
            name: "IX_Group_CreatedUserId",
            table: "Groups",
            newName: "IX_Groups_CreatedUserId");

        migrationBuilder.AddColumn<int>(
            name: "Id",
            table: "GroupUsers",
            type: "int",
            nullable: false,
            defaultValue: 0)
            .Annotation("SqlServer:Identity", "1, 1");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupUsers",
            table: "GroupUsers",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupRolesPermissions",
            table: "GroupRolesPermissions",
            columns: new[] { "GroupRoleId", "Permission" });

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupRoles",
            table: "GroupRoles",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Groups",
            table: "Groups",
            column: "Id");

        migrationBuilder.CreateTable(
            name: "GroupUserRole",
            columns: table => new
            {
                GroupUserId = table.Column<int>(type: "int", nullable: false),
                RoleId = table.Column<int>(type: "int", nullable: false),
                GrantedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GroupUserRole", x => new { x.GroupUserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_GroupUserRole_AspNetUsers_GrantedByUserId",
                    column: x => x.GrantedByUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_GroupUsers_GroupId",
            table: "GroupUsers",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_GroupUserRole_GrantedByUserId",
            table: "GroupUserRole",
            column: "GrantedByUserId");

        migrationBuilder.AddForeignKey(
            name: "FK_GroupRoles_Groups_GroupId",
            table: "GroupRoles",
            column: "GroupId",
            principalTable: "Groups",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_GroupRolesPermissions_GroupRoles_GroupRoleId",
            table: "GroupRolesPermissions",
            column: "GroupRoleId",
            principalTable: "GroupRoles",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Groups_AspNetUsers_CreatedUserId",
            table: "Groups",
            column: "CreatedUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Groups_Regions_RegionId",
            table: "Groups",
            column: "RegionId",
            principalTable: "Regions",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_GroupUsers_AspNetUsers_UserId",
            table: "GroupUsers",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_GroupUsers_Groups_GroupId",
            table: "GroupUsers",
            column: "GroupId",
            principalTable: "Groups",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GroupRoles_Groups_GroupId",
            table: "GroupRoles");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupRolesPermissions_GroupRoles_GroupRoleId",
            table: "GroupRolesPermissions");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_AspNetUsers_CreatedUserId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_Groups_Regions_RegionId",
            table: "Groups");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupUsers_AspNetUsers_UserId",
            table: "GroupUsers");

        migrationBuilder.DropForeignKey(
            name: "FK_GroupUsers_Groups_GroupId",
            table: "GroupUsers");

        migrationBuilder.DropTable(
            name: "GroupUserRole");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupUsers",
            table: "GroupUsers");

        migrationBuilder.DropIndex(
            name: "IX_GroupUsers_GroupId",
            table: "GroupUsers");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Groups",
            table: "Groups");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupRolesPermissions",
            table: "GroupRolesPermissions");

        migrationBuilder.DropPrimaryKey(
            name: "PK_GroupRoles",
            table: "GroupRoles");

        migrationBuilder.DropColumn(
            name: "Id",
            table: "GroupUsers");

        migrationBuilder.RenameTable(
            name: "GroupUsers",
            newName: "GroupUser");

        migrationBuilder.RenameTable(
            name: "Groups",
            newName: "Group");

        migrationBuilder.RenameTable(
            name: "GroupRolesPermissions",
            newName: "GroupRolePermission");

        migrationBuilder.RenameTable(
            name: "GroupRoles",
            newName: "GroupRole");

        migrationBuilder.RenameIndex(
            name: "IX_GroupUsers_UserId",
            table: "GroupUser",
            newName: "IX_GroupUser_UserId");

        migrationBuilder.RenameIndex(
            name: "IX_Groups_RegionId",
            table: "Group",
            newName: "IX_Group_RegionId");

        migrationBuilder.RenameIndex(
            name: "IX_Groups_CreatedUserId",
            table: "Group",
            newName: "IX_Group_CreatedUserId");

        migrationBuilder.RenameIndex(
            name: "IX_GroupRoles_GroupId",
            table: "GroupRole",
            newName: "IX_GroupRole_GroupId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupUser",
            table: "GroupUser",
            columns: new[] { "GroupId", "UserId" });

        migrationBuilder.AddPrimaryKey(
            name: "PK_Group",
            table: "Group",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupRolePermission",
            table: "GroupRolePermission",
            columns: new[] { "GroupRoleId", "Permission" });

        migrationBuilder.AddPrimaryKey(
            name: "PK_GroupRole",
            table: "GroupRole",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Group_AspNetUsers_CreatedUserId",
            table: "Group",
            column: "CreatedUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Group_Regions_RegionId",
            table: "Group",
            column: "RegionId",
            principalTable: "Regions",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_GroupRole_Group_GroupId",
            table: "GroupRole",
            column: "GroupId",
            principalTable: "Group",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_GroupRolePermission_GroupRole_GroupRoleId",
            table: "GroupRolePermission",
            column: "GroupRoleId",
            principalTable: "GroupRole",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_GroupUser_AspNetUsers_UserId",
            table: "GroupUser",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_GroupUser_Group_GroupId",
            table: "GroupUser",
            column: "GroupId",
            principalTable: "Group",
            principalColumn: "Id");
    }
}
