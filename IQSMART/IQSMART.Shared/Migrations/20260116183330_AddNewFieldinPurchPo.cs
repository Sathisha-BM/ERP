using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddNewFieldinPurchPo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCancelRemark",
                table: "PurchPoSub");

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelReason",
                table: "PurchPoSub",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCancelReason",
                table: "PurchPoSub");

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelRemark",
                table: "PurchPoSub",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
