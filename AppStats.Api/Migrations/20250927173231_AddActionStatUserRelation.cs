using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppStats.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddActionStatUserRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ActionStats_UserId",
                table: "ActionStats",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ActionStats_AspNetUsers_UserId",
                table: "ActionStats",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ActionStats_AspNetUsers_UserId",
                table: "ActionStats");

            migrationBuilder.DropIndex(
                name: "IX_ActionStats_UserId",
                table: "ActionStats");
        }
    }
}
