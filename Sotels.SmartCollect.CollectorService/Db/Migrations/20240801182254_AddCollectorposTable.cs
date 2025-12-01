using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddCollectorposTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,0)",
                oldPrecision: 18);

            migrationBuilder.CreateTable(
                name: "collectorpos",
                columns: table => new
                {
                    Collectorid = table.Column<Guid>(type: "uuid", nullable: false),
                    posid = table.Column<string>(type: "character varying", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    zonecode = table.Column<string>(type: "text", nullable: true),
                    serialnumber = table.Column<string>(type: "character varying", nullable: true),
                    agencyid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("collectorpos_pk", x => new { x.posid, x.Collectorid });
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "collectorpos");

            migrationBuilder.AlterColumn<decimal>(
                name: "Number",
                table: "counteraccount",
                type: "numeric(18,0)",
                precision: 18,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18)",
                oldPrecision: 18);
        }
    }
}
