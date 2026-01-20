using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddPoSubidToPurchaseSCNTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefPoSubId",
                table: "PurchaseSCNSub",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseSCNSub_RefPoSubId",
                table: "PurchaseSCNSub",
                column: "RefPoSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseSCNSub_PurchPoSub_RefPoSubId",
                table: "PurchaseSCNSub",
                column: "RefPoSubId",
                principalTable: "PurchPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseSCNSub_PurchPoSub_RefPoSubId",
                table: "PurchaseSCNSub");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseSCNSub_RefPoSubId",
                table: "PurchaseSCNSub");

            migrationBuilder.DropColumn(
                name: "RefPoSubId",
                table: "PurchaseSCNSub");
        }
    }
}
