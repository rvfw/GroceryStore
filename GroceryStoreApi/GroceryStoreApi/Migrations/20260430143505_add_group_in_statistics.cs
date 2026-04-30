using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class add_group_in_statistics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "group_id",
                table: "daily_sales",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "group_id",
                table: "daily_receipts",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "group_id",
                table: "daily_loss",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_daily_sales_group_id",
                table: "daily_sales",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "ix_daily_receipts_group_id",
                table: "daily_receipts",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "ix_daily_loss_group_id",
                table: "daily_loss",
                column: "group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_daily_loss_groups_group_id",
                table: "daily_loss",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_daily_receipts_groups_group_id",
                table: "daily_receipts",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_daily_sales_groups_group_id",
                table: "daily_sales",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_daily_loss_groups_group_id",
                table: "daily_loss");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_receipts_groups_group_id",
                table: "daily_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_sales_groups_group_id",
                table: "daily_sales");

            migrationBuilder.DropIndex(
                name: "ix_daily_sales_group_id",
                table: "daily_sales");

            migrationBuilder.DropIndex(
                name: "ix_daily_receipts_group_id",
                table: "daily_receipts");

            migrationBuilder.DropIndex(
                name: "ix_daily_loss_group_id",
                table: "daily_loss");

            migrationBuilder.DropColumn(
                name: "group_id",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "group_id",
                table: "daily_receipts");

            migrationBuilder.DropColumn(
                name: "group_id",
                table: "daily_loss");
        }
    }
}
