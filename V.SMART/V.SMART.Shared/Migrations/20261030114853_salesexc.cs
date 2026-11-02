using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class salesexc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CutSize",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DSP",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FinishSize",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ForgingSize",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaterialCode",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProofSize",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RMSize",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RateKg",
                table: "MfgPoSub",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Weight",
                table: "MfgPoSub",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Screens",
                columns: new[] { "Id", "IsPrintRequired", "Navigation", "ScreenCode", "ScreenName" },
                values: new object[,]
                {
                    { 178, false, "SalesOrderExecutor", 178, "Sales Order Executor" },
                    { 179, false, "PoTracker", 179, "Po Tracker Report" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Screens",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DropColumn(
                name: "CutSize",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "DSP",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "FinishSize",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "ForgingSize",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "MaterialCode",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "ProofSize",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "RMSize",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "RateKg",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "MfgPoSub");
        }
    }
}
