using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddAssemblyModifyAndAssemblyModifySub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssemblyModify",
                columns: table => new
                {
                    AssyModifyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecNo = table.Column<int>(type: "int", nullable: false),
                    AssyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssemblyModify", x => x.AssyModifyId);
                    table.ForeignKey(
                        name: "FK_AssemblyModify_AssmblyDef_AssyId",
                        column: x => x.AssyId,
                        principalTable: "AssmblyDef",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssemblyModifySub",
                columns: table => new
                {
                    AssyModifysubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssymodifyId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    UtilityQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssemblyModifySub", x => x.AssyModifysubId);
                    table.ForeignKey(
                        name: "FK_AssemblyModifySub_AssemblyModify_AssymodifyId",
                        column: x => x.AssymodifyId,
                        principalTable: "AssemblyModify",
                        principalColumn: "AssyModifyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssemblyModifySub_Item_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Item",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModify_AssyId",
                table: "AssemblyModify",
                column: "AssyId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModifySub_AssymodifyId",
                table: "AssemblyModifySub",
                column: "AssymodifyId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModifySub_ItemId",
                table: "AssemblyModifySub",
                column: "ItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssemblyModifySub");

            migrationBuilder.DropTable(
                name: "AssemblyModify");
        }
    }
}
