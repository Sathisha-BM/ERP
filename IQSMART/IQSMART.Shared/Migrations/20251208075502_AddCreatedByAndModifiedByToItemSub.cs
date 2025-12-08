using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByAndModifiedByToItemSub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "ItemSub",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "ItemSub",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "ItemSub",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ItemSub",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_ItemSub_ItemId",
                table: "ItemSub",
                column: "ItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemSub_Item_ItemId",
                table: "ItemSub",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemSub_Item_ItemId",
                table: "ItemSub");

            migrationBuilder.DropIndex(
                name: "IX_ItemSub_ItemId",
                table: "ItemSub");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "ItemSub");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "ItemSub");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "ItemSub");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ItemSub");
        }
    }
}
