using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class SelectedItemTypetoRC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAssyOrComp",
                table: "RouteCard");

            migrationBuilder.AddColumn<string>(
                name: "SelectedItemType",
                table: "RouteCard",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedItemType",
                table: "RouteCard");

            migrationBuilder.AddColumn<bool>(
                name: "IsAssyOrComp",
                table: "RouteCard",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
