using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Store.Persistent.Database.StoreDbContext.Migrations
{
    /// <inheritdoc />
    public partial class PrioritizeProductDetailAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DetailDisplayOrder",
                table: "CategoriesAttributes",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoriesAttributes_CategoryId_DetailDisplayOrder",
                table: "CategoriesAttributes",
                columns: new[] { "CategoryId", "DetailDisplayOrder" },
                unique: true,
                filter: "\"DetailDisplayOrder\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CategoriesAttributes_DetailDisplayOrder",
                table: "CategoriesAttributes",
                sql: "\"DetailDisplayOrder\" IS NULL OR \"DetailDisplayOrder\" > 0");

            migrationBuilder.Sql("""
                WITH selected AS (
                    SELECT ca."Id", ca."CategoryId", ca."AttributeId",
                        CASE a."Name"
                            WHEN 'مدل پردازنده' THEN 1
                            WHEN 'نسل پردازنده' THEN 2
                            WHEN 'ظرفیت حافظه داخلی SSD (گیگابایت)' THEN 3
                            WHEN 'ظرفیت پردازنده رم' THEN 4
                            WHEN 'حافظه رم' THEN 4
                        END AS "Position"
                    FROM "CategoriesAttributes" AS ca
                    JOIN "Attributes" AS a ON a."Id" = ca."AttributeId"
                ), ranked AS (
                    SELECT "Id", "Position",
                        ROW_NUMBER() OVER (PARTITION BY "CategoryId", "Position" ORDER BY "AttributeId") AS "Rank"
                    FROM selected
                    WHERE "Position" IS NOT NULL
                )
                UPDATE "CategoriesAttributes" AS ca
                SET "DetailDisplayOrder" = ranked."Position", "UpdatedAt" = NOW()
                FROM ranked
                WHERE ca."Id" = ranked."Id" AND ranked."Rank" = 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CategoriesAttributes_CategoryId_DetailDisplayOrder",
                table: "CategoriesAttributes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CategoriesAttributes_DetailDisplayOrder",
                table: "CategoriesAttributes");

            migrationBuilder.DropColumn(
                name: "DetailDisplayOrder",
                table: "CategoriesAttributes");
        }
    }
}
