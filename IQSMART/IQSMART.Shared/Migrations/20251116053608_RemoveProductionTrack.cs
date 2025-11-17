using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProductionTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionIssueAssyTrack");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionIssueAssyTrack",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    RefIssueId = table.Column<int>(type: "int", nullable: true),
                    RefIssueSubId = table.Column<int>(type: "int", nullable: true),
                    RefJobOrderId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IssuedQty = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionIssueAssyTrack", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_JobOrder_RefJobOrderId",
                        column: x => x.RefJobOrderId,
                        principalTable: "JobOrder",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_ProductionIssueAssySub_RefIssueSubId",
                        column: x => x.RefIssueSubId,
                        principalTable: "ProductionIssueAssySub",
                        principalColumn: "IssueSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_ProductionIssueAssy_RefIssueId",
                        column: x => x.RefIssueId,
                        principalTable: "ProductionIssueAssy",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_ItemId",
                table: "ProductionIssueAssyTrack",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefIssueId",
                table: "ProductionIssueAssyTrack",
                column: "RefIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefIssueSubId",
                table: "ProductionIssueAssyTrack",
                column: "RefIssueSubId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefJobOrderId",
                table: "ProductionIssueAssyTrack",
                column: "RefJobOrderId");
        }
    }
}
