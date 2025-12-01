using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class AddTmsManagementTable : Migration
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
                name: "agencypos",
                columns: table => new
                {
                    posid = table.Column<string>(type: "character varying", nullable: false),
                    locationid = table.Column<Guid>(type: "uuid", nullable: false),
                    agencyid = table.Column<Guid>(type: "uuid", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Serialnumber = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("agencypos_pk", x => new { x.posid, x.locationid, x.agencyid });
                });

            migrationBuilder.CreateTable(
                name: "locationpos",
                columns: table => new
                {
                    posid = table.Column<string>(type: "character varying", nullable: false),
                    locationid = table.Column<Guid>(type: "uuid", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    serialnumber = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("locationpos_pk", x => new { x.posid, x.locationid });
                });

            migrationBuilder.CreateTable(
                name: "logs",
                columns: table => new
                {
                    log_id = table.Column<Guid>(type: "uuid", nullable: false),
                    profil_name = table.Column<string>(type: "character varying", nullable: false),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    action = table.Column<string>(type: "character varying", nullable: false),
                    user_name = table.Column<string>(type: "character varying", nullable: false),
                    description = table.Column<string>(type: "character varying", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("logs_pk", x => x.log_id);
                });

            migrationBuilder.CreateTable(
                name: "poshistory",
                columns: table => new
                {
                    poshistoryid = table.Column<Guid>(type: "uuid", nullable: false),
                    serialnumber = table.Column<string>(type: "character varying", nullable: false),
                    username = table.Column<string>(type: "character varying", nullable: false),
                    Action = table.Column<string>(type: "character varying", nullable: false),
                    dateaction = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    description = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poshistory", x => x.poshistoryid);
                });

            migrationBuilder.CreateTable(
                name: "statuspos",
                columns: table => new
                {
                    statusposcode = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("statuspos_pk", x => x.statusposcode);
                });

            migrationBuilder.CreateTable(
                name: "pos",
                columns: table => new
                {
                    posid = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    serialnumber = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    imei = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    statusposcode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    isaffiliated = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "false"),
                    datecreation = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    dateupdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updateby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    locationid = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pos", x => x.posid);
                    table.ForeignKey(
                        name: "pos_fk",
                        column: x => x.statusposcode,
                        principalTable: "statuspos",
                        principalColumn: "statusposcode");
                });

            migrationBuilder.CreateIndex(
                name: "IX_pos_statusposcode",
                table: "pos",
                column: "statusposcode");

            migrationBuilder.CreateIndex(
                name: "pos_un_imei",
                table: "pos",
                column: "imei");

            migrationBuilder.CreateIndex(
                name: "pos_un_serial",
                table: "pos",
                column: "serialnumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "statuspos_un",
                table: "statuspos",
                column: "value",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "agencypos");

            migrationBuilder.DropTable(
                name: "locationpos");

            migrationBuilder.DropTable(
                name: "logs");

            migrationBuilder.DropTable(
                name: "pos");

            migrationBuilder.DropTable(
                name: "poshistory");

            migrationBuilder.DropTable(
                name: "statuspos");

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
