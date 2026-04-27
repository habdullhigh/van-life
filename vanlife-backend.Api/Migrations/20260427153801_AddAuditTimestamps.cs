using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace vanlife_backend.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditTimestamps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "vans",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "vans",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "van_images",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "van_images",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "reviews",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "reviews",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddCheckConstraint(
                name: "ck_users_user_type",
                table: "users",
                sql: "user_type IN ('Admin', 'Buyer', 'Seller')");

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION set_updated_at_timestamp()
                RETURNS trigger
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    NEW.updated_at = CURRENT_TIMESTAMP;
                    RETURN NEW;
                END;
                $$;

                CREATE TRIGGER trg_users_set_updated_at
                BEFORE UPDATE ON users
                FOR EACH ROW
                EXECUTE FUNCTION set_updated_at_timestamp();

                CREATE TRIGGER trg_vans_set_updated_at
                BEFORE UPDATE ON vans
                FOR EACH ROW
                EXECUTE FUNCTION set_updated_at_timestamp();

                CREATE TRIGGER trg_van_images_set_updated_at
                BEFORE UPDATE ON van_images
                FOR EACH ROW
                EXECUTE FUNCTION set_updated_at_timestamp();

                CREATE TRIGGER trg_transactions_set_updated_at
                BEFORE UPDATE ON transactions
                FOR EACH ROW
                EXECUTE FUNCTION set_updated_at_timestamp();

                CREATE TRIGGER trg_reviews_set_updated_at
                BEFORE UPDATE ON reviews
                FOR EACH ROW
                EXECUTE FUNCTION set_updated_at_timestamp();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS trg_reviews_set_updated_at ON reviews;
                DROP TRIGGER IF EXISTS trg_transactions_set_updated_at ON transactions;
                DROP TRIGGER IF EXISTS trg_van_images_set_updated_at ON van_images;
                DROP TRIGGER IF EXISTS trg_vans_set_updated_at ON vans;
                DROP TRIGGER IF EXISTS trg_users_set_updated_at ON users;
                DROP FUNCTION IF EXISTS set_updated_at_timestamp();
                """);

            migrationBuilder.DropCheckConstraint(
                name: "ck_users_user_type",
                table: "users");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "vans");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "vans");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "van_images");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "van_images");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "users");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "users");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "reviews");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "reviews");
        }
    }
}
