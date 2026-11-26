using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace V.SMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class stockExchang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "SharadaRouteCard",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CommercialTerms",
                table: "MfgQuote",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToItemId",
                table: "MaterialIssNoteSub",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ToUnitPrice",
                table: "MaterialIssNoteSub",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsStkExchange",
                table: "MaterialIssNote",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "StoreAddId",
                table: "MaterialIssNote",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNoteSub_ToItemId",
                table: "MaterialIssNoteSub",
                column: "ToItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssNote_StoreAddId",
                table: "MaterialIssNote",
                column: "StoreAddId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssNote_Stores_StoreAddId",
                table: "MaterialIssNote",
                column: "StoreAddId",
                principalTable: "Stores",
                principalColumn: "StoreId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssNoteSub_Item_ToItemId",
                table: "MaterialIssNoteSub",
                column: "ToItemId",
                principalTable: "Item",
                principalColumn: "ItemId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssNote_Stores_StoreAddId",
                table: "MaterialIssNote");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssNoteSub_Item_ToItemId",
                table: "MaterialIssNoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssNoteSub_ToItemId",
                table: "MaterialIssNoteSub");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssNote_StoreAddId",
                table: "MaterialIssNote");

            migrationBuilder.DropColumn(
                name: "Priority",
                table: "SharadaRouteCard");

            migrationBuilder.DropColumn(
                name: "CommercialTerms",
                table: "MfgQuote");

            migrationBuilder.DropColumn(
                name: "ToItemId",
                table: "MaterialIssNoteSub");

            migrationBuilder.DropColumn(
                name: "ToUnitPrice",
                table: "MaterialIssNoteSub");

            migrationBuilder.DropColumn(
                name: "IsStkExchange",
                table: "MaterialIssNote");

            migrationBuilder.DropColumn(
                name: "StoreAddId",
                table: "MaterialIssNote");
        }
    }
}
