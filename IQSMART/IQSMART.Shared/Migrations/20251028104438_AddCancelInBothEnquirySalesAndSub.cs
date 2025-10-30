using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCancelInBothEnquirySalesAndSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ItemCancel",
                table: "EnquirySalesSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelReason",
                table: "EnquirySalesSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "EnquirySales",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCancel",
                table: "EnquirySalesSub");

            migrationBuilder.DropColumn(
                name: "ItemCancelReason",
                table: "EnquirySalesSub");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "EnquirySales");
        }
    }
}
