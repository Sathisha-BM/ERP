using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQtyReqToMaterailReqTabel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancellationRemarks",
                table: "PurchPo");

            migrationBuilder.DropColumn(
                name: "QtyReq",
                table: "MaterialReqSub");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CancellationRemarks",
                table: "PurchPo",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "QtyReq",
                table: "MaterialReqSub",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
