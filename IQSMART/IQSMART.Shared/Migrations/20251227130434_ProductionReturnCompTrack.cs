using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ProductionReturnCompTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionReturnCompTrack",
                columns: table => new
                {
                    TrackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefReturnSubId = table.Column<int>(type: "int", nullable: false),
                    RefRcSubId = table.Column<int>(type: "int", nullable: true),
                    RefIssueSubId = table.Column<int>(type: "int", nullable: true),
                    ItemIdIn = table.Column<int>(type: "int", nullable: true),
                    QtyIn = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemIdOut = table.Column<int>(type: "int", nullable: true),
                    QtyOut = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionReturnCompTrack", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompTrack_Item_ItemIdIn",
                        column: x => x.ItemIdIn,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompTrack_Item_ItemIdOut",
                        column: x => x.ItemIdOut,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompTrack_ProductionIssueCompSub_RefIssueSubId",
                        column: x => x.RefIssueSubId,
                        principalTable: "ProductionIssueCompSub",
                        principalColumn: "IssueSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompTrack_ProductionReturnCompSub_RefReturnSubId",
                        column: x => x.RefReturnSubId,
                        principalTable: "ProductionReturnCompSub",
                        principalColumn: "ReturnSubId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductionReturnCompTrack_RouteCardSub_RefRcSubId",
                        column: x => x.RefRcSubId,
                        principalTable: "RouteCardSub",
                        principalColumn: "RCSubId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_ItemIdIn",
                table: "ProductionReturnCompTrack",
                column: "ItemIdIn");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_ItemIdOut",
                table: "ProductionReturnCompTrack",
                column: "ItemIdOut");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_RefIssueSubId",
                table: "ProductionReturnCompTrack",
                column: "RefIssueSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_RefRcSubId",
                table: "ProductionReturnCompTrack",
                column: "RefRcSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionReturnCompTrack_RefReturnSubId",
                table: "ProductionReturnCompTrack",
                column: "RefReturnSubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionReturnCompTrack");
        }
    }
}
