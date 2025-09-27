using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AppStats.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ActionStats",
                columns: new[] { "Id", "Aplikacioni", "DataOra", "LlojiPajisjes", "Rajoni", "UserId" },
                values: new object[,]
                {
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), "App A", new DateTime(2025, 9, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), "PC", "Europe", new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"), "App B", new DateTime(2025, 9, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), "Mobile", "Asia", new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"), "App C", new DateTime(2025, 9, 26, 13, 0, 0, 0, DateTimeKind.Unspecified), "PC", "Europe", new Guid("11111111-1111-1111-1111-111111111111") }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Datelindja", "Email", "EmailConfirmed", "Emri", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Roli", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), 0, "af07a5bf-fa1b-4345-8fca-c20fc25613f4", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@appstats.com", true, "Admin User", false, null, "ADMIN@APPSTATS.COM", "ADMIN", "PRECOMPUTED_HASH_FOR_Admin123!", null, false, "Admin", "AAAABBBBCCCCDDDD", false, "admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), 0, "e0c2fb09-f4e1-41e8-b5cf-51226f12dfa7", new DateTime(1995, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "user1@appstats.com", true, "Regular User", false, null, "USER1@APPSTATS.COM", "USER1", "PRECOMPUTED_HASH_FOR_User123!", null, false, "User", "EEEEFFFFGGGGHHHH", false, "user1" }
                });

            migrationBuilder.InsertData(
                table: "Actions",
                columns: new[] { "Id", "Emri", "Kategoria", "Koha", "UserId" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Read Documentation", "Work", new DateTime(2025, 9, 26, 10, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Write Code", "Work", new DateTime(2025, 9, 26, 12, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "Team Meeting", "Work", new DateTime(2025, 9, 26, 15, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ActionStats",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"));

            migrationBuilder.DeleteData(
                table: "ActionStats",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"));

            migrationBuilder.DeleteData(
                table: "ActionStats",
                keyColumn: "Id",
                keyValue: new Guid("ffffffff-ffff-ffff-ffff-ffffffffffff"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Actions",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
        }
    }
}
