using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddAssemblyPoComponentTrackerToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssemblyPoComponentTracker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoId = table.Column<int>(type: "int", nullable: false),
                    PoSubId = table.Column<int>(type: "int", nullable: false),
                    AssyId = table.Column<int>(type: "int", nullable: false),
                    ComponentId = table.Column<int>(type: "int", nullable: false),
                    MaxAllowedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IssuedQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MfgPoPoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssemblyPoComponentTracker", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssemblyPoComponentTracker_Item_AssyId",
                        column: x => x.AssyId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssemblyPoComponentTracker_Item_ComponentId",
                        column: x => x.ComponentId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssemblyPoComponentTracker_MfgPoSub_PoSubId",
                        column: x => x.PoSubId,
                        principalTable: "MfgPoSub",
                        principalColumn: "PoSubId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssemblyPoComponentTracker_MfgPo_MfgPoPoId",
                        column: x => x.MfgPoPoId,
                        principalTable: "MfgPo",
                        principalColumn: "PoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssemblyPoComponentTracker_MfgPo_PoId",
                        column: x => x.PoId,
                        principalTable: "MfgPo",
                        principalColumn: "PoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyPoComponentTracker_AssyId",
                table: "AssemblyPoComponentTracker",
                column: "AssyId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyPoComponentTracker_ComponentId",
                table: "AssemblyPoComponentTracker",
                column: "ComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyPoComponentTracker_MfgPoPoId",
                table: "AssemblyPoComponentTracker",
                column: "MfgPoPoId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyPoComponentTracker_PoId",
                table: "AssemblyPoComponentTracker",
                column: "PoId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyPoComponentTracker_PoSubId",
                table: "AssemblyPoComponentTracker",
                column: "PoSubId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssemblyPoComponentTracker");
        }
    }
}
