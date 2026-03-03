using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class move_group_to_stock_item : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_groups_group_id",
                table: "products");

            migrationBuilder.DropIndex(
                name: "ix_products_group_id",
                table: "products");

            migrationBuilder.DropColumn(
                name: "group_id",
                table: "products");

            migrationBuilder.AddColumn<int>(
                name: "group_id",
                table: "stock_items",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_stock_items_group_id",
                table: "stock_items",
                column: "group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items");

            migrationBuilder.DropIndex(
                name: "ix_stock_items_group_id",
                table: "stock_items");

            migrationBuilder.DropColumn(
                name: "group_id",
                table: "stock_items");

            migrationBuilder.AddColumn<int>(
                name: "group_id",
                table: "products",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_products_group_id",
                table: "products",
                column: "group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_products_groups_group_id",
                table: "products",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
