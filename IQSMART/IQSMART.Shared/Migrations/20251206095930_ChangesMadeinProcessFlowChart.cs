using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class ChangesMadeinProcessFlowChart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GroupKey",
                table: "ProcessFlowChart",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubProcess",
                table: "ProcessFlowChart",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "UseSameSubProcess",
                table: "ProcessFlowChart",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "EBLength",
                table: "CompMaster",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "EBWidth",
                table: "CompMaster",
                type: "decimal(18,3)",
                precision: 18,
                scale: 3,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GroupKey",
                table: "ProcessFlowChart");

            migrationBuilder.DropColumn(
                name: "SubProcess",
                table: "ProcessFlowChart");

            migrationBuilder.DropColumn(
                name: "UseSameSubProcess",
                table: "ProcessFlowChart");

            migrationBuilder.DropColumn(
                name: "EBLength",
                table: "CompMaster");

            migrationBuilder.DropColumn(
                name: "EBWidth",
                table: "CompMaster");
        }
    }
}
