using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalendarManagement.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameUserToPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Users_ResponsiblePersonId",
                table: "Activities");

            migrationBuilder.DropPrimaryKey(name: "PK_Users", table: "Users");
            migrationBuilder.RenameTable(name: "Users", newName: "Persons");
            migrationBuilder.AddPrimaryKey(name: "PK_Persons", table: "Persons", column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Persons_ResponsiblePersonId",
                table: "Activities",
                column: "ResponsiblePersonId",
                principalTable: "Persons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Persons_ResponsiblePersonId",
                table: "Activities");

            migrationBuilder.DropPrimaryKey(name: "PK_Persons", table: "Persons");
            migrationBuilder.RenameTable(name: "Persons", newName: "Users");
            migrationBuilder.AddPrimaryKey(name: "PK_Users", table: "Users", column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Users_ResponsiblePersonId",
                table: "Activities",
                column: "ResponsiblePersonId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}