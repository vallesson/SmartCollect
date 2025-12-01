using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectorService.Db.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "collectorzone",
                columns: table => new
                {
                    zonecode = table.Column<string>(type: "character varying", nullable: false),
                    collectorid = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("collectorzone_pk", x => new { x.collectorid, x.zonecode });
                });

            migrationBuilder.CreateTable(
                name: "counteraccount",
                columns: table => new
                {
                    Alphabet = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Number = table.Column<decimal>(type: "numeric(18)", precision: 18, nullable: false),
                    Limit = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("counteraccount_pk", x => x.Alphabet);
                });

            migrationBuilder.CreateTable(
                name: "country",
                columns: table => new
                {
                    countryisocode2 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    countryisocode3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    currencycode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    internetdomain = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pk", x => x.countryisocode2);
                });

            migrationBuilder.CreateTable(
                name: "employee",
                columns: table => new
                {
                    Idemployee = table.Column<Guid>(type: "uuid", nullable: false),
                    Ididentity = table.Column<string>(type: "character varying", nullable: false),
                    Firstname = table.Column<string>(type: "character varying", nullable: false),
                    Lastname = table.Column<string>(type: "character varying", nullable: false),
                    Email = table.Column<string>(type: "character varying", nullable: false),
                    Job = table.Column<string>(type: "character varying", nullable: true),
                    Address = table.Column<string>(type: "character varying", nullable: false),
                    Mob1 = table.Column<string>(type: "character varying", nullable: false),
                    Gender = table.Column<string>(type: "character varying", nullable: false),
                    Login = table.Column<string>(type: "character varying", nullable: false),
                    Password = table.Column<string>(type: "character varying", nullable: false),
                    Isactive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("employee_pk", x => x.Idemployee);
                });

            migrationBuilder.CreateTable(
                name: "gender",
                columns: table => new
                {
                    gendercode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    value = table.Column<string>(type: "character varying", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("gender_pk", x => x.gendercode);
                });

            migrationBuilder.CreateTable(
                name: "zone",
                columns: table => new
                {
                    zonecode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    isaffiliated = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "false")
                },
                constraints: table =>
                {
                    table.PrimaryKey("zone_pk", x => x.zonecode);
                });

            migrationBuilder.CreateTable(
                name: "collector",
                columns: table => new
                {
                    collectorid = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    collectorcode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    contactpersonlastname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    contactpersonfirstname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    gendercode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    contactpersondob = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    nationnality = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    tel1 = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    tel2 = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    email = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    mustchangepass = table.Column<bool>(type: "boolean", nullable: false),
                    photourl = table.Column<string>(type: "character varying", nullable: true),
                    creationdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    updatedate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    maxallowedamountperday = table.Column<decimal>(type: "numeric", nullable: true),
                    Ididentity = table.Column<string>(type: "character varying", nullable: false),
                    Login = table.Column<string>(type: "character varying", nullable: false),
                    Password = table.Column<string>(type: "character varying", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_collector", x => x.collectorid);
                    table.ForeignKey(
                        name: "collector_fk",
                        column: x => x.gendercode,
                        principalTable: "gender",
                        principalColumn: "gendercode");
                    table.ForeignKey(
                        name: "collector_fk_nationality",
                        column: x => x.nationnality,
                        principalTable: "country",
                        principalColumn: "countryisocode2");
                });

            migrationBuilder.CreateIndex(
                name: "collector_un",
                table: "collector",
                column: "collectorcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_collector_gendercode",
                table: "collector",
                column: "gendercode");

            migrationBuilder.CreateIndex(
                name: "IX_collector_nationnality",
                table: "collector",
                column: "nationnality");

            migrationBuilder.CreateIndex(
                name: "country_un",
                table: "country",
                column: "countryisocode3",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "country_un_internetdom",
                table: "country",
                column: "internetdomain",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "country_un_name",
                table: "country",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "zone_un",
                table: "zone",
                column: "name",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "collector");

            migrationBuilder.DropTable(
                name: "collectorzone");

            migrationBuilder.DropTable(
                name: "counteraccount");

            migrationBuilder.DropTable(
                name: "employee");

            migrationBuilder.DropTable(
                name: "zone");

            migrationBuilder.DropTable(
                name: "gender");

            migrationBuilder.DropTable(
                name: "country");
        }
    }
}
