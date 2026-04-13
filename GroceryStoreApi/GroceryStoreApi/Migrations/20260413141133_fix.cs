using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_daily_loss_stock_items_stock_item_id",
                table: "daily_loss");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_receipts_stock_items_stock_item_id",
                table: "daily_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_sales_stock_items_stock_item_id",
                table: "daily_sales");

            migrationBuilder.DropForeignKey(
                name: "fk_products_categories_category_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_grades_grade_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_producers_producer_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items");

            migrationBuilder.DropIndex(
                name: "ix_daily_sales_stock_item_id",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "income",
                table: "daily_sales");

            migrationBuilder.RenameColumn(
                name: "stock_item_id",
                table: "daily_sales",
                newName: "product_id");

            migrationBuilder.RenameColumn(
                name: "stock_item_id",
                table: "daily_receipts",
                newName: "product_id");

            migrationBuilder.RenameIndex(
                name: "ix_daily_receipts_stock_item_id",
                table: "daily_receipts",
                newName: "ix_daily_receipts_product_id");

            migrationBuilder.RenameColumn(
                name: "stock_item_id",
                table: "daily_loss",
                newName: "product_id");

            migrationBuilder.RenameIndex(
                name: "ix_daily_loss_stock_item_id",
                table: "daily_loss",
                newName: "ix_daily_loss_product_id");

            migrationBuilder.AlterColumn<decimal>(
                name: "cost",
                table: "stock_items",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<int>(
                name: "weight_g",
                table: "products",
                type: "integer",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "volume_ml",
                table: "products",
                type: "integer",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "store_id",
                table: "groups",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "unit_cost",
                table: "daily_sales",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "unit_price",
                table: "daily_sales",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "cost",
                table: "daily_receipts",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddColumn<decimal>(
                name: "unit_cost",
                table: "daily_loss",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "ix_stock_items_store_id_product_id",
                table: "stock_items",
                columns: new[] { "store_id", "product_id" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_StockItems_Cost_Positive",
                table: "stock_items",
                sql: "cost >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StockItems_Count_Positive",
                table: "stock_items",
                sql: "count >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_VolumeMl_Positive",
                table: "products",
                sql: "volume_ml >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_WeightG_Positive",
                table: "products",
                sql: "weight_g > 0");

            migrationBuilder.CreateIndex(
                name: "ix_groups_store_id",
                table: "groups",
                column: "store_id");

            migrationBuilder.CreateIndex(
                name: "ix_daily_sales_product_id_date",
                table: "daily_sales",
                columns: new[] { "product_id", "date" });

            migrationBuilder.AddForeignKey(
                name: "fk_daily_loss_products_product_id",
                table: "daily_loss",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_daily_receipts_products_product_id",
                table: "daily_receipts",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_daily_sales_products_product_id",
                table: "daily_sales",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_daily_sales_stores_store_id",
                table: "daily_sales",
                column: "store_id",
                principalTable: "stores",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_groups_stores_store_id",
                table: "groups",
                column: "store_id",
                principalTable: "stores",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_products_categories_category_id",
                table: "products",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_products_grades_grade_id",
                table: "products",
                column: "grade_id",
                principalTable: "grades",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_products_producers_producer_id",
                table: "products",
                column: "producer_id",
                principalTable: "producers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_daily_loss_products_product_id",
                table: "daily_loss");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_receipts_products_product_id",
                table: "daily_receipts");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_sales_products_product_id",
                table: "daily_sales");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_sales_stores_store_id",
                table: "daily_sales");

            migrationBuilder.DropForeignKey(
                name: "fk_groups_stores_store_id",
                table: "groups");

            migrationBuilder.DropForeignKey(
                name: "fk_products_categories_category_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_grades_grade_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_producers_producer_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items");

            migrationBuilder.DropIndex(
                name: "ix_stock_items_store_id_product_id",
                table: "stock_items");

            migrationBuilder.DropCheckConstraint(
                name: "CK_StockItems_Cost_Positive",
                table: "stock_items");

            migrationBuilder.DropCheckConstraint(
                name: "CK_StockItems_Count_Positive",
                table: "stock_items");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_VolumeMl_Positive",
                table: "products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_WeightG_Positive",
                table: "products");

            migrationBuilder.DropIndex(
                name: "ix_groups_store_id",
                table: "groups");

            migrationBuilder.DropIndex(
                name: "ix_daily_sales_product_id_date",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "store_id",
                table: "groups");

            migrationBuilder.DropColumn(
                name: "unit_cost",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "unit_price",
                table: "daily_sales");

            migrationBuilder.DropColumn(
                name: "unit_cost",
                table: "daily_loss");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "daily_sales",
                newName: "stock_item_id");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "daily_receipts",
                newName: "stock_item_id");

            migrationBuilder.RenameIndex(
                name: "ix_daily_receipts_product_id",
                table: "daily_receipts",
                newName: "ix_daily_receipts_stock_item_id");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "daily_loss",
                newName: "stock_item_id");

            migrationBuilder.RenameIndex(
                name: "ix_daily_loss_product_id",
                table: "daily_loss",
                newName: "ix_daily_loss_stock_item_id");

            migrationBuilder.AlterColumn<decimal>(
                name: "cost",
                table: "stock_items",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AlterColumn<float>(
                name: "weight_g",
                table: "products",
                type: "real",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "volume_ml",
                table: "products",
                type: "real",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "income",
                table: "daily_sales",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "cost",
                table: "daily_receipts",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.CreateIndex(
                name: "ix_daily_sales_stock_item_id",
                table: "daily_sales",
                column: "stock_item_id");

            migrationBuilder.AddForeignKey(
                name: "fk_daily_loss_stock_items_stock_item_id",
                table: "daily_loss",
                column: "stock_item_id",
                principalTable: "stock_items",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_daily_receipts_stock_items_stock_item_id",
                table: "daily_receipts",
                column: "stock_item_id",
                principalTable: "stock_items",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_daily_sales_stock_items_stock_item_id",
                table: "daily_sales",
                column: "stock_item_id",
                principalTable: "stock_items",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_products_categories_category_id",
                table: "products",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_products_grades_grade_id",
                table: "products",
                column: "grade_id",
                principalTable: "grades",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_products_producers_producer_id",
                table: "products",
                column: "producer_id",
                principalTable: "producers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_stock_items_groups_group_id",
                table: "stock_items",
                column: "group_id",
                principalTable: "groups",
                principalColumn: "id");
        }
    }
}
