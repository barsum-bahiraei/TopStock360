using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Store.Persistent.Database.StoreDbContext.Migrations
{
    /// <inheritdoc />
    public partial class AddAttributeSingleSelectOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM \"ProductsAttributes\" WHERE BTRIM(\"Value\") = ''; ");

            migrationBuilder.CreateTable(
                name: "AttributeOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AttributeId = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttributeOptions_Attributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "Attributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttributeOptions_AttributeId_DisplayOrder",
                table: "AttributeOptions",
                columns: new[] { "AttributeId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_AttributeOptions_AttributeId_Value",
                table: "AttributeOptions",
                columns: new[] { "AttributeId", "Value" },
                unique: true);

            migrationBuilder.Sql("""
                UPDATE "Attributes"
                SET "Type" = 10, "UpdatedAt" = NOW()
                WHERE "Name" = 'سازنده پردازنده گرافیکی مجزا';

                INSERT INTO "AttributeOptions" ("AttributeId", "Value", "DisplayOrder", "CreatedAt", "UpdatedAt")
                SELECT a."Id", option."Value", option."DisplayOrder", NOW(), NOW()
                FROM "Attributes" AS a
                CROSS JOIN (VALUES ('NVIDIA', 0), ('AMD', 1), ('Intel', 2)) AS option("Value", "DisplayOrder")
                WHERE a."Name" = 'سازنده پردازنده گرافیکی مجزا'
                ON CONFLICT ("AttributeId", "Value") DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "Attributes"
                SET "Type" = 0, "UpdatedAt" = NOW()
                WHERE "Type" = 10;
                """);

            migrationBuilder.DropTable(
                name: "AttributeOptions");
        }
    }
}
