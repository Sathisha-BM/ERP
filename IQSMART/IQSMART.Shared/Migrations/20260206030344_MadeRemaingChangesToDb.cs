using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MadeRemaingChangesToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RefPoSubId",
                table: "SubConGRNTrack",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubConGRNTrack_RefPoSubId",
                table: "SubConGRNTrack",
                column: "RefPoSubId");

            migrationBuilder.AddForeignKey(
                name: "FK_SubConGRNTrack_PurchPoSub_RefPoSubId",
                table: "SubConGRNTrack",
                column: "RefPoSubId",
                principalTable: "PurchPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubConGRNTrack_PurchPoSub_RefPoSubId",
                table: "SubConGRNTrack");

            migrationBuilder.DropIndex(
                name: "IX_SubConGRNTrack_RefPoSubId",
                table: "SubConGRNTrack");

            migrationBuilder.DropColumn(
                name: "RefPoSubId",
                table: "SubConGRNTrack");
        }
    }
}
