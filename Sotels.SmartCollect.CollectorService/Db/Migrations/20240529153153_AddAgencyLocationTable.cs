using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddAgencyLocationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "agencyid",
                table: "zone",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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
                name: "location",
                columns: table => new
                {
                    locationid = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying", nullable: true),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location", x => x.locationid);
                });

            migrationBuilder.CreateTable(
                name: "agency",
                columns: table => new
                {
                    agencyid = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying", nullable: false),
                    locationid = table.Column<Guid>(type: "uuid", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_agency", x => x.agencyid);
                    table.ForeignKey(
                        name: "agency_fklocation",
                        column: x => x.locationid,
                        principalTable: "location",
                        principalColumn: "locationid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_zone_agencyid",
                table: "zone",
                column: "agencyid");

            migrationBuilder.CreateIndex(
                name: "agency_name",
                table: "agency",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_agency_locationid",
                table: "agency",
                column: "locationid");

            migrationBuilder.CreateIndex(
                name: "location_name",
                table: "location",
                column: "name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "zone_fk",
                table: "zone",
                column: "agencyid",
                principalTable: "agency",
                principalColumn: "agencyid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "zone_fk",
                table: "zone");

            migrationBuilder.DropTable(
                name: "agency");

            migrationBuilder.DropTable(
                name: "location");

            migrationBuilder.DropIndex(
                name: "IX_zone_agencyid",
                table: "zone");

            migrationBuilder.DropColumn(
                name: "agencyid",
                table: "zone");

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
