using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Store.Persistent.Database.StoreDbContext.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryAttributeCardSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CardDisplayOrder",
                table: "CategoriesAttributes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardIcon",
                table: "CategoriesAttributes",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoriesAttributes_CategoryId_CardDisplayOrder",
                table: "CategoriesAttributes",
                columns: new[] { "CategoryId", "CardDisplayOrder" },
                unique: true,
                filter: "\"CardDisplayOrder\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CategoriesAttributes_CardDisplayOrder",
                table: "CategoriesAttributes",
                sql: "\"CardDisplayOrder\" IS NULL OR \"CardDisplayOrder\" BETWEEN 1 AND 3");

            migrationBuilder.Sql("""
                INSERT INTO "RoleAccess" ("RoleId", "ControllerName", "ActionName", "CreatedAt", "UpdatedAt")
                SELECT DISTINCT "RoleId", 'Category', 'AttributePut', NOW(), NOW()
                FROM "RoleAccess"
                WHERE "ControllerName" = 'Category' AND "ActionName" IN ('AttributePost', 'AttributeDelete')
                ON CONFLICT ("RoleId", "ControllerName", "ActionName") DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM "RoleAccess"
                WHERE "ControllerName" = 'Category' AND "ActionName" = 'AttributePut';
                """);

            migrationBuilder.DropIndex(
                name: "IX_CategoriesAttributes_CategoryId_CardDisplayOrder",
                table: "CategoriesAttributes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CategoriesAttributes_CardDisplayOrder",
                table: "CategoriesAttributes");

            migrationBuilder.DropColumn(
                name: "CardDisplayOrder",
                table: "CategoriesAttributes");

            migrationBuilder.DropColumn(
                name: "CardIcon",
                table: "CategoriesAttributes");
        }
    }
}
