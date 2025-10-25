using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAssemblyModifySub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify");

            migrationBuilder.DropTable(
                name: "AssemblyModifySub");

            migrationBuilder.AlterColumn<int>(
                name: "AssyId",
                table: "AssemblyModify",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "Cancel",
                table: "AssemblyModify",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "AssemblyModify",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "AssemblyModify",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "AssemblyModify",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "AssemblyModify",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "AssemblyModify",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UtilityQty",
                table: "AssemblyModify",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModify_ItemId",
                table: "AssemblyModify",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify",
                column: "AssyId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_Item_ItemId",
                table: "AssemblyModify",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify");

            migrationBuilder.DropForeignKey(
                name: "FK_AssemblyModify_Item_ItemId",
                table: "AssemblyModify");

            migrationBuilder.DropIndex(
                name: "IX_AssemblyModify_ItemId",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "Cancel",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "AssemblyModify");

            migrationBuilder.DropColumn(
                name: "UtilityQty",
                table: "AssemblyModify");

            migrationBuilder.AlterColumn<int>(
                name: "AssyId",
                table: "AssemblyModify",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "AssemblyModifySub",
                columns: table => new
                {
                    AssyModifysubId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssymodifyId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Cancel = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UtilityQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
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
                name: "IX_AssemblyModifySub_AssymodifyId",
                table: "AssemblyModifySub",
                column: "AssymodifyId");

            migrationBuilder.CreateIndex(
                name: "IX_AssemblyModifySub_ItemId",
                table: "AssemblyModifySub",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssemblyModify_AssmblyDef_AssyId",
                table: "AssemblyModify",
                column: "AssyId",
                principalTable: "AssmblyDef",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
