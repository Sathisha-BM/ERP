using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRcSubIdToStockAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductionLogId",
                table: "StockIssue");

            migrationBuilder.AddColumn<int>(
                name: "RcSubID",
                table: "StockAdd",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RcSubID",
                table: "StockAdd");

            migrationBuilder.AddColumn<long>(
                name: "ProductionLogId",
                table: "StockIssue",
                type: "bigint",
                nullable: true);
        }
    }
}
