using GroceryStoreApi.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

namespace GroceryStoreApi.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261129120000_add_store_access")]
public class AddStoreAccess : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_users", item => item.id));

        migrationBuilder.CreateIndex("ix_users_email", "users", "email", unique: true);

        migrationBuilder.AddColumn<int>(
            name: "owner_id", table: "stores", type: "integer", nullable: true);

        migrationBuilder.CreateIndex("ix_stores_owner_id", "stores", "owner_id");

        migrationBuilder.AddForeignKey(
            name: "fk_stores_users_owner_id", table: "stores", column: "owner_id",
            principalTable: "users", principalColumn: "id", onDelete: ReferentialAction.Restrict);

        migrationBuilder.CreateTable(
            name: "store_members",
            columns: table => new
            {
                store_id = table.Column<int>(type: "integer", nullable: false),
                user_id = table.Column<int>(type: "integer", nullable: false),
                role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_store_members", item => new { item.store_id, item.user_id });
                table.ForeignKey("fk_store_members_stores_store_id", item => item.store_id, "stores", "id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("fk_store_members_users_user_id", item => item.user_id, "users", "id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("ix_store_members_user_id", "store_members", "user_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("store_members");
        migrationBuilder.DropForeignKey("fk_stores_users_owner_id", "stores");
        migrationBuilder.DropIndex("ix_stores_owner_id", "stores");
        migrationBuilder.DropColumn("owner_id", "stores");
        migrationBuilder.DropTable("users");
    }
}
