using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectService.Db.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "collect",
                columns: table => new
                {
                    collectid = table.Column<Guid>(type: "uuid", nullable: false),
                    memberid = table.Column<Guid>(type: "uuid", nullable: false),
                    collectorid = table.Column<Guid>(type: "uuid", nullable: false),
                    syncdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    syncedby = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    collectdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    collectcycleid = table.Column<Guid>(type: "uuid", nullable: false),
                    collectedamount = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "zone",
                columns: table => new
                {
                    zonecode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("zone_pk", x => x.zonecode);
                });

            migrationBuilder.CreateIndex(
                name: "zone_un",
                table: "zone",
                column: "name",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "collect");

            migrationBuilder.DropTable(
                name: "zone");
        }
    }
}
