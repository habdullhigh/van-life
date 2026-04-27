using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vanlife_backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddVanCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "category",
                table: "vans",
                type: "text",
                nullable: false,
                defaultValue: "general");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "category",
                table: "vans");
        }
    }
}
