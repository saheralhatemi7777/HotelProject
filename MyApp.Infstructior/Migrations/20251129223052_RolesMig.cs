using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel.Infstructior.Migrations
{
    /// <inheritdoc />
    public partial class RolesMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Guests_Employees_EmployeeID",
                table: "Guests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Guests",
                table: "Guests");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Guests",
                newName: "guests");

            migrationBuilder.RenameColumn(
                name: "UsersID",
                table: "Users",
                newName: "UsersId");

            migrationBuilder.RenameColumn(
                name: "EmployeeID",
                table: "guests",
                newName: "EmployeeId");

            migrationBuilder.RenameColumn(
                name: "GuestsID",
                table: "guests",
                newName: "GuestsId");

            migrationBuilder.RenameIndex(
                name: "IX_Guests_EmployeeID",
                table: "guests",
                newName: "IX_guests_EmployeeId");

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_guests",
                table: "guests",
                column: "GuestsId");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.RoleId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_guests_Employees_EmployeeId",
                table: "guests",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "EmployeeiD",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_roles_RoleId",
                table: "Users",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_guests_Employees_EmployeeId",
                table: "guests");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_roles_RoleId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropIndex(
                name: "IX_Users_RoleId",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_guests",
                table: "guests");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "guests",
                newName: "Guests");

            migrationBuilder.RenameColumn(
                name: "UsersId",
                table: "Users",
                newName: "UsersID");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "Guests",
                newName: "EmployeeID");

            migrationBuilder.RenameColumn(
                name: "GuestsId",
                table: "Guests",
                newName: "GuestsID");

            migrationBuilder.RenameIndex(
                name: "IX_guests_EmployeeId",
                table: "Guests",
                newName: "IX_Guests_EmployeeID");

            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Guests",
                table: "Guests",
                column: "GuestsID");

            migrationBuilder.AddForeignKey(
                name: "FK_Guests_Employees_EmployeeID",
                table: "Guests",
                column: "EmployeeID",
                principalTable: "Employees",
                principalColumn: "EmployeeiD",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
