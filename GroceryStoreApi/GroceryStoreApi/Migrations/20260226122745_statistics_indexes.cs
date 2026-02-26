using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class statistics_indexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "store_id",
                table: "daily_sales",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "store_id",
                table: "daily_receipts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "store_id",
                table: "daily_loss",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_daily_sales_store_id_date",
                table: "daily_sales",
                columns: new[] { "store_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_daily_receipts_store_id_date",
                table: "daily_receipts",
                columns: new[] { "store_id", "date" });

            migrationBuilder.CreateIndex(
                name: "ix_daily_loss_store_id_date",
                table: "daily_loss",
                columns: new[] { "store_id", "date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_daily_sales_store_id_date",
                table: "daily_sales");

            migrationBuilder.DropIndex(
                name: "ix_daily_receipts_store_id_date",
                table: "daily_receipts");

            migrationBuilder.DropIndex(
                name: "ix_daily_loss_store_id_date",
                table: "daily_loss");

            migrationBuilder.DropColumn(
                name: "store_id",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "store_id",
                table: "daily_receipts");

            migrationBuilder.DropColumn(
                name: "store_id",
                table: "daily_loss");
        }
    }
}
