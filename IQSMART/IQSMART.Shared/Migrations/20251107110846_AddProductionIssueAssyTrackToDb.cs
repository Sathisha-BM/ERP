using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionIssueAssyTrackToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionIssueAssyTrack",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RefIssueId = table.Column<int>(type: "int", nullable: true),
                    RefJobOrderId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionIssueAssyTrack", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_JobOrder_RefJobOrderId",
                        column: x => x.RefJobOrderId,
                        principalTable: "JobOrder",
                        principalColumn: "JobId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionIssueAssyTrack_ProductionIssueAssy_RefIssueId",
                        column: x => x.RefIssueId,
                        principalTable: "ProductionIssueAssy",
                        principalColumn: "IssueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefIssueId",
                table: "ProductionIssueAssyTrack",
                column: "RefIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionIssueAssyTrack_RefJobOrderId",
                table: "ProductionIssueAssyTrack",
                column: "RefJobOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionIssueAssyTrack");
        }
    }
}
