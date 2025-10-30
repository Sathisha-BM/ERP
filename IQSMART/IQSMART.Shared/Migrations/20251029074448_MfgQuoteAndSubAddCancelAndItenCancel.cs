using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class MfgQuoteAndSubAddCancelAndItenCancel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ItemCancel",
                table: "MfgQuoteSub",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ItemCancelReason",
                table: "MfgQuoteSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCancel",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "ItemCancelReason",
                table: "MfgQuoteSub");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "MfgQuote");
        }
    }
}
