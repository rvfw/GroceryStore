using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class change_stock_item_primary_key : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_stock_items_store_id_product_id",
                table: "stock_items");

            migrationBuilder.CreateIndex(
                name: "ix_stock_items_store_id_product_id_group_id",
                table: "stock_items",
                columns: new[] { "store_id", "product_id", "group_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_stock_items_store_id_product_id_group_id",
                table: "stock_items");

            migrationBuilder.CreateIndex(
                name: "ix_stock_items_store_id_product_id",
                table: "stock_items",
                columns: new[] { "store_id", "product_id" },
                unique: true);
        }
    }
}
