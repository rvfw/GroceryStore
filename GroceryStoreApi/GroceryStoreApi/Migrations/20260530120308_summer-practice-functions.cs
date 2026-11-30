using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GroceryStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class summerpracticefunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.AddColumn<int>(
                name: "warehouse_volume_ml",
                table: "stores",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "shelf_life_days",
                table: "products",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "stock_batches",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    store_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    group_id = table.Column<int>(type: "integer", nullable: true),
                    received_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expires_on = table.Column<DateOnly>(type: "date", nullable: true),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_cost = table.Column<decimal>(type: "numeric(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_stock_batches", x => x.id);
                    table.CheckConstraint("CK_StockBatches_Quantity_Positive", "quantity >= 0");
                    table.CheckConstraint("CK_StockBatches_UnitCost_Positive", "unit_cost >= 0");
                    table.ForeignKey(
                        name: "fk_stock_batches_groups_group_id",
                        column: x => x.group_id,
                        principalTable: "groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_stock_batches_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_stock_batches_stores_store_id",
                        column: x => x.store_id,
                        principalTable: "stores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_ShelfLifeDays_Positive",
                table: "products",
                sql: "shelf_life_days >= 0");

            migrationBuilder.CreateIndex(
                name: "ix_stock_batches_expires_on",
                table: "stock_batches",
                column: "expires_on");

            migrationBuilder.CreateIndex(
                name: "ix_stock_batches_group_id",
                table: "stock_batches",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "ix_stock_batches_product_id",
                table: "stock_batches",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_stock_batches_store_id",
                table: "stock_batches",
                column: "store_id");

            migrationBuilder.CreateIndex(
                name: "ix_stock_batches_store_id_product_id_group_id_expires_on",
                table: "stock_batches",
                columns: new[] { "store_id", "product_id", "group_id", "expires_on" });

            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM pg_constraint
                        WHERE conname = 'fk_daily_loss_stores_store_id'
                          AND conrelid = 'daily_loss'::regclass
                    ) THEN
                        ALTER TABLE daily_loss
                        ADD CONSTRAINT fk_daily_loss_stores_store_id
                        FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE RESTRICT;
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM pg_constraint
                        WHERE conname = 'fk_daily_receipts_stores_store_id'
                          AND conrelid = 'daily_receipts'::regclass
                    ) THEN
                        ALTER TABLE daily_receipts
                        ADD CONSTRAINT fk_daily_receipts_stores_store_id
                        FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE RESTRICT;
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_daily_loss_stores_store_id",
                table: "daily_loss");

            migrationBuilder.DropForeignKey(
                name: "fk_daily_receipts_stores_store_id",
                table: "daily_receipts");

            migrationBuilder.DropTable(
                name: "stock_batches");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_ShelfLifeDays_Positive",
                table: "products");

            migrationBuilder.DropColumn(
                name: "warehouse_volume_ml",
                table: "stores");

            migrationBuilder.DropColumn(
                name: "shelf_life_days",
                table: "products");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");
        }
    }
}
