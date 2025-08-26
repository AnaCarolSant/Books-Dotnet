using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.BookStore.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixIsActiveToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IS_ACTIVE",
                table: "BOOKS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(bool),
                oldType: "NUMBER(1)",
                oldDefaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IS_ACTIVE",
                table: "BOOKS",
                type: "NUMBER(1)",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "NUMBER(1)",
                oldDefaultValue: 1);
        }
    }
}
