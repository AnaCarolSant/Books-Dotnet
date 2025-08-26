using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.BookStore.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BOOKS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "RAW(16)", nullable: false, defaultValueSql: "SYS_GUID()"),
                    ISBN = table.Column<string>(type: "NVARCHAR2(20)", maxLength: 20, nullable: false),
                    TITLE = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    AUTHOR = table.Column<string>(type: "NVARCHAR2(300)", maxLength: 300, nullable: false),
                    PUBLISHER = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    PUBLICATION_DATE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PRICE = table.Column<decimal>(type: "DECIMAL(10,2)", precision: 10, scale: 2, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false),
                    CATEGORY = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    STOCK_QUANTITY = table.Column<int>(type: "NUMBER(10)", nullable: false, defaultValue: 0),
                    CREATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "SYSTIMESTAMP"),
                    UPDATED_AT = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false, defaultValueSql: "SYSTIMESTAMP"),
                    IS_ACTIVE = table.Column<bool>(type: "NUMBER(1)", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BOOKS", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IDX_BOOKS_AUTHOR",
                table: "BOOKS",
                column: "AUTHOR");

            migrationBuilder.CreateIndex(
                name: "IDX_BOOKS_CATEGORY",
                table: "BOOKS",
                column: "CATEGORY");

            migrationBuilder.CreateIndex(
                name: "UK_BOOKS_ISBN",
                table: "BOOKS",
                column: "ISBN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BOOKS");
        }
    }
}
