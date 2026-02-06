using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IQSMART.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddNedFieldsToSubConGRN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReturnBy",
                table: "SubConGRN",
                newName: "PartyDC");

            migrationBuilder.AddColumn<DateTime>(
                name: "PartyDCDate",
                table: "SubConGRN",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PartyDCDate",
                table: "SubConGRN");

            migrationBuilder.RenameColumn(
                name: "PartyDC",
                table: "SubConGRN",
                newName: "ReturnBy");
        }
    }
}
