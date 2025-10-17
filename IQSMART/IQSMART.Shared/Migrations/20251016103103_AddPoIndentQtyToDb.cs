using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPoIndentQtyToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MreqNo",
                table: "MaterialReq",
                newName: "MReqNo");

            migrationBuilder.AddColumn<decimal>(
                name: "MfgPoIndentQty",
                table: "MaterialReqSub",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MfgPoIndentQty",
                table: "MaterialReqSub");

            migrationBuilder.RenameColumn(
                name: "MReqNo",
                table: "MaterialReq",
                newName: "MreqNo");
        }
    }
}
