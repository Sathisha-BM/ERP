using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIsLevel4FromMaterialReq : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLevel4",
                table: "MaterialReq");

            migrationBuilder.DropColumn(
                name: "Level4Sign",
                table: "MaterialReq");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLevel4",
                table: "MaterialReq",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Level4Sign",
                table: "MaterialReq",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
