using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddZoneposTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Serialnumber",
                table: "agencypos",
                newName: "serialnumber");

            migrationBuilder.AddColumn<int>(
                name: "parentid",
                table: "location",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,0)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<string>(
                name: "serialnumber",
                table: "agencypos",
                type: "character varying",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "zonepos",
                columns: table => new
                {
                    posid = table.Column<string>(type: "character varying", nullable: false),
                    zonecode = table.Column<string>(type: "text", nullable: false),
                    agencyid = table.Column<Guid>(type: "uuid", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    serialnumber = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("zonepos_pk", x => new { x.posid, x.zonecode, x.agencyid });
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "zonepos");

            migrationBuilder.DropColumn(
                name: "parentid",
                table: "location");

            migrationBuilder.RenameColumn(
                name: "serialnumber",
                table: "agencypos",
                newName: "Serialnumber");

            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18,0)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18)",
                oldPrecision: 18);

            migrationBuilder.AlterColumn<string>(
                name: "Serialnumber",
                table: "agencypos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying",
                oldNullable: true);
        }
    }
}
