using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppStats.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedActionEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aplikacioni",
                table: "Actions");

            migrationBuilder.RenameColumn(
                name: "Rajoni",
                table: "Actions",
                newName: "Kategoria");

            migrationBuilder.RenameColumn(
                name: "LlojiPajisjes",
                table: "Actions",
                newName: "Emri");

            migrationBuilder.RenameColumn(
                name: "DataOra",
                table: "Actions",
                newName: "Koha");

            migrationBuilder.CreateTable(
                name: "ActionStats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LlojiPajisjes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rajoni = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aplikacioni = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataOra = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionStats", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Actions_UserId",
                table: "Actions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Actions_AspNetUsers_UserId",
                table: "Actions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Actions_AspNetUsers_UserId",
                table: "Actions");

            migrationBuilder.DropTable(
                name: "ActionStats");

            migrationBuilder.DropIndex(
                name: "IX_Actions_UserId",
                table: "Actions");

            migrationBuilder.RenameColumn(
                name: "Koha",
                table: "Actions",
                newName: "DataOra");

            migrationBuilder.RenameColumn(
                name: "Kategoria",
                table: "Actions",
                newName: "Rajoni");

            migrationBuilder.RenameColumn(
                name: "Emri",
                table: "Actions",
                newName: "LlojiPajisjes");

            migrationBuilder.AddColumn<string>(
                name: "Aplikacioni",
                table: "Actions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
