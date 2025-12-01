using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.CollectService.Db.Migrations
{
    public partial class AddActivityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "activity",
                columns: table => new
                {
                    activityId = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying", nullable: false),
                    isPeriodic = table.Column<bool>(type: "boolean", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    description = table.Column<string>(type: "character varying", nullable: false),
                    startDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    endDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    isTontine = table.Column<bool>(type: "boolean", nullable: false),
                    periode = table.Column<int>(type: "integer", nullable: false),
                    createBy = table.Column<string>(type: "character varying", nullable: false),
                    updateBy = table.Column<string>(type: "character varying", nullable: false),
                    updateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activity", x => x.activityId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity");
        }
    }
}
