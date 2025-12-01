using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.MemberService.Db.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Currency",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Symbol = table.Column<string>(type: "character varying(126)", maxLength: 126, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("currency_pk", x => x.Code);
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
                name: "country",
                columns: table => new
                {
                    countryisocode2 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    countryisocode3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    currencycode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    internetdomain = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("country_pk", x => x.countryisocode2);
                    table.ForeignKey(
                        name: "countryiso_fk",
                        column: x => x.currencycode,
                        principalTable: "Currency",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "member",
                columns: table => new
                {
                    memberid = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    membercode = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    contactpersonlastname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    contactpersonfirstname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    gendercode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    contactpersondob = table.Column<DateTime>(type: "date", nullable: true),
                    nationnality = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    tel1 = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    tel2 = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    email = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    photourl = table.Column<string>(type: "character varying", nullable: false),
                    creationdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    updatedate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedby = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    zonecode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    photo = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_member", x => x.memberid);
                    table.ForeignKey(
                        name: "member_fk",
                        column: x => x.gendercode,
                        principalTable: "gender",
                        principalColumn: "gendercode");
                    table.ForeignKey(
                        name: "member_fk_nationality",
                        column: x => x.nationnality,
                        principalTable: "country",
                        principalColumn: "countryisocode2",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "collectcycle",
                columns: table => new
                {
                    collectcycleid = table.Column<Guid>(type: "uuid", nullable: false),
                    memberid = table.Column<Guid>(type: "uuid", nullable: false),
                    stake = table.Column<decimal>(type: "numeric", nullable: true),
                    negociatedcomission = table.Column<decimal>(type: "numeric", nullable: true),
                    cyclesubscriptiondate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    cycledaycount = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "31"),
                    isclosed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_collectcycle", x => x.collectcycleid);
                    table.ForeignKey(
                        name: "collectcycle_fk",
                        column: x => x.memberid,
                        principalTable: "member",
                        principalColumn: "memberid");
                });

            migrationBuilder.CreateIndex(
                name: "IX_collectcycle_memberid",
                table: "collectcycle",
                column: "memberid");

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
                name: "IX_country_currencycode",
                table: "country",
                column: "currencycode");

            migrationBuilder.CreateIndex(
                name: "IX_member_gendercode",
                table: "member",
                column: "gendercode");

            migrationBuilder.CreateIndex(
                name: "IX_member_nationnality",
                table: "member",
                column: "nationnality");

            migrationBuilder.CreateIndex(
                name: "member_un",
                table: "member",
                column: "membercode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "collectcycle");

            migrationBuilder.DropTable(
                name: "member");

            migrationBuilder.DropTable(
                name: "gender");

            migrationBuilder.DropTable(
                name: "country");

            migrationBuilder.DropTable(
                name: "Currency");
        }
    }
}
