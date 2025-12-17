using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQtyinAnOutToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QtyIn",
                table: "RouteCardSub");

            migrationBuilder.DropColumn(
                name: "QtyOut",
                table: "RouteCardSub");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "QtyIn",
                table: "RouteCardSub",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "QtyOut",
                table: "RouteCardSub",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
