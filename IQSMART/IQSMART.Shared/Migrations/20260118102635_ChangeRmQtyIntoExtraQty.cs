using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRmQtyIntoExtraQty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LineNo",
                table: "PurchPoSub");

            migrationBuilder.RenameColumn(
                name: "RMQty",
                table: "PurchaseGRNSub",
                newName: "ExtraQty");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExtraQty",
                table: "PurchaseGRNSub",
                newName: "RMQty");

            migrationBuilder.AddColumn<int>(
                name: "LineNo",
                table: "PurchPoSub",
                type: "int",
                nullable: true);
        }
    }
}
