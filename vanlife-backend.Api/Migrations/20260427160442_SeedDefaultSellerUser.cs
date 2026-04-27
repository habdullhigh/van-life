using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vanlife_backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultSellerUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "created_at", "email", "first_name", "last_name", "password", "updated_at", "user_type", "uuid" },
                values: new object[] { 1, new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "seed.seller@vanlife.dev", "Seed", "Seller", "seed_dev_only", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Seller", "9d5f6f2d-a4e7-4a45-b576-df8184fe2d10" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
