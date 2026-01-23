using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AssemblyPoComponentTrackerReferenceasCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId",
                table: "AssemblyPoComponentTracker");

            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPo_PoId",
                table: "AssemblyPoComponentTracker");

            migrationBuilder.DropColumn(
                name: "RefQuoteDate",
                table: "MfgPoSub");

            migrationBuilder.DropColumn(
                name: "RefQuoteNo",
                table: "MfgPoSub");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId",
                table: "AssemblyPoComponentTracker",
                column: "PoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPo_PoId",
                table: "AssemblyPoComponentTracker",
                column: "PoId",
                principalTable: "MfgPo",
                principalColumn: "PoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId",
                table: "AssemblyPoComponentTracker");

            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPo_PoId",
                table: "AssemblyPoComponentTracker");

            migrationBuilder.AddColumn<DateTime>(
                name: "RefQuoteDate",
                table: "MfgPoSub",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefQuoteNo",
                table: "MfgPoSub",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId",
                table: "AssemblyPoComponentTracker",
                column: "PoSubId",
                principalTable: "MfgPoSub",
                principalColumn: "PoSubId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyPoComponentTracker_MfgPo_PoId",
                table: "AssemblyPoComponentTracker",
                column: "PoId",
                principalTable: "MfgPo",
                principalColumn: "PoId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
