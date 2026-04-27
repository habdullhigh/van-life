using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace vanlife_backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    uuid = table.Column<string>(type: "text", nullable: false),
                    first_name = table.Column<string>(type: "text", nullable: true),
                    last_name = table.Column<string>(type: "text", nullable: true),
                    password = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: false),
                    user_type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                    table.UniqueConstraint("AK_users_email", x => x.email);
                    table.UniqueConstraint("AK_users_uuid", x => x.uuid);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    uuid = table.Column<string>(type: "text", nullable: false),
                    transaction_reference = table.Column<string>(type: "text", nullable: false),
                    seller_uuid = table.Column<string>(type: "text", nullable: false),
                    buyer_uuid = table.Column<string>(type: "text", nullable: false),
                    seller_email = table.Column<string>(type: "text", nullable: false),
                    buyer_email = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactions", x => x.uuid);
                    table.UniqueConstraint("AK_transactions_transaction_reference", x => x.transaction_reference);
                    table.ForeignKey(
                        name: "fk_transactions_seller_email_users",
                        column: x => x.seller_email,
                        principalTable: "users",
                        principalColumn: "email");
                    table.ForeignKey(
                        name: "fk_users_email_transactions",
                        column: x => x.buyer_email,
                        principalTable: "users",
                        principalColumn: "email");
                    table.ForeignKey(
                        name: "fk_users_uuid_transactions_buyer",
                        column: x => x.buyer_uuid,
                        principalTable: "users",
                        principalColumn: "uuid");
                    table.ForeignKey(
                        name: "fk_users_uuid_transactions_seller",
                        column: x => x.seller_uuid,
                        principalTable: "users",
                        principalColumn: "uuid");
                });

            migrationBuilder.CreateTable(
                name: "vans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    uuid = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    price_per_day = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    seller_uuid = table.Column<string>(type: "text", nullable: false),
                    is_visible = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vans", x => x.Id);
                    table.UniqueConstraint("AK_vans_uuid", x => x.uuid);
                    table.ForeignKey(
                        name: "fk_users_uuid_Vans",
                        column: x => x.seller_uuid,
                        principalTable: "users",
                        principalColumn: "uuid");
                });

            migrationBuilder.CreateTable(
                name: "reviews",
                columns: table => new
                {
                    uuid = table.Column<string>(type: "text", nullable: false),
                    van_uuid = table.Column<string>(type: "text", nullable: false),
                    rating = table.Column<int>(type: "integer", nullable: true),
                    comment = table.Column<string>(type: "text", nullable: true),
                    reviewer_uuid = table.Column<string>(type: "text", nullable: false),
                    reviewee_uuid = table.Column<string>(type: "text", nullable: true),
                    transaction_ref = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reviews", x => x.uuid);
                    table.ForeignKey(
                        name: "fk_Vans_uuid_reviews",
                        column: x => x.van_uuid,
                        principalTable: "vans",
                        principalColumn: "uuid");
                    table.ForeignKey(
                        name: "fk_transactions_transaction_reference_reviews",
                        column: x => x.transaction_ref,
                        principalTable: "transactions",
                        principalColumn: "transaction_reference");
                    table.ForeignKey(
                        name: "fk_users_uuid_reviews_reviewee",
                        column: x => x.reviewee_uuid,
                        principalTable: "users",
                        principalColumn: "uuid");
                    table.ForeignKey(
                        name: "fk_users_uuid_reviews_reviewer",
                        column: x => x.reviewer_uuid,
                        principalTable: "users",
                        principalColumn: "uuid");
                });

            migrationBuilder.CreateTable(
                name: "van_images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    uuid = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "text", nullable: false),
                    is_default = table.Column<bool>(type: "boolean", nullable: false),
                    van_uuid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_van_images", x => x.Id);
                    table.ForeignKey(
                        name: "fk_Van_images_van_uuid_Vans",
                        column: x => x.van_uuid,
                        principalTable: "vans",
                        principalColumn: "uuid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_reviews_reviewee_uuid",
                table: "reviews",
                column: "reviewee_uuid");

            migrationBuilder.CreateIndex(
                name: "IX_reviews_reviewer_uuid",
                table: "reviews",
                column: "reviewer_uuid");

            migrationBuilder.CreateIndex(
                name: "IX_reviews_transaction_ref",
                table: "reviews",
                column: "transaction_ref");

            migrationBuilder.CreateIndex(
                name: "reviews_index_0",
                table: "reviews",
                columns: new[] { "van_uuid", "reviewer_uuid", "reviewee_uuid", "transaction_ref" });

            migrationBuilder.CreateIndex(
                name: "IX_transactions_buyer_email",
                table: "transactions",
                column: "buyer_email");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_buyer_uuid",
                table: "transactions",
                column: "buyer_uuid");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_seller_email",
                table: "transactions",
                column: "seller_email");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_seller_uuid",
                table: "transactions",
                column: "seller_uuid");

            migrationBuilder.CreateIndex(
                name: "transactions_index_0",
                table: "transactions",
                columns: new[] { "transaction_reference", "uuid", "seller_uuid", "buyer_uuid" });

            migrationBuilder.CreateIndex(
                name: "users_index_0",
                table: "users",
                columns: new[] { "uuid", "email", "user_type" });

            migrationBuilder.CreateIndex(
                name: "IX_van_images_van_uuid",
                table: "van_images",
                column: "van_uuid");

            migrationBuilder.CreateIndex(
                name: "Van_images_index_0",
                table: "van_images",
                columns: new[] { "uuid", "van_uuid" });

            migrationBuilder.CreateIndex(
                name: "IX_vans_seller_uuid",
                table: "vans",
                column: "seller_uuid");

            migrationBuilder.CreateIndex(
                name: "Vans_index_0",
                table: "vans",
                columns: new[] { "uuid", "seller_uuid", "is_visible" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reviews");

            migrationBuilder.DropTable(
                name: "van_images");

            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "vans");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
