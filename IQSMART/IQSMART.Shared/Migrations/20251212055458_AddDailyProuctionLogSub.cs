using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyProuctionLogSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionLogSub",
                columns: table => new
                {
                    LogSubId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LogId = table.Column<long>(type: "bigint", nullable: false),
                    LogSettingId = table.Column<int>(type: "int", nullable: false),
                    ProductionStopageSettingsId = table.Column<int>(type: "int", nullable: true),
                    StopageTime = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionLogSub", x => x.LogSubId);
                    table.ForeignKey(
                        name: "FK_ProductionLogSub_ProductionLogSetting_ProductionStopageSettingsId",
                        column: x => x.ProductionStopageSettingsId,
                        principalTable: "ProductionLogSetting",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionLogSub_ProductionLog_LogId",
                        column: x => x.LogId,
                        principalTable: "ProductionLog",
                        principalColumn: "LogId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLogSub_LogId",
                table: "ProductionLogSub",
                column: "LogId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionLogSub_ProductionStopageSettingsId",
                table: "ProductionLogSub",
                column: "ProductionStopageSettingsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionLogSub");
        }
    }
}
