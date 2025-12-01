using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sotels.SmartCollect.PaymentService.Db.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReversalRequest",
                columns: table => new
                {
                    ReversalId = table.Column<Guid>(type: "uuid", nullable: false),
                    Msisdn = table.Column<string>(type: "character varying", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Createby = table.Column<string>(type: "character varying", nullable: false),
                    Description = table.Column<string>(type: "character varying", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Updateby = table.Column<string>(type: "character varying", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    ReversalStatus = table.Column<string>(type: "character varying", nullable: false),
                    Memberid = table.Column<Guid>(type: "uuid", nullable: false),
                    ActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Checksum = table.Column<string>(type: "character varying", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("reversalrequest_pk", x => x.ReversalId);
                });

            migrationBuilder.CreateTable(
                name: "SettingApiPayments",
                columns: table => new
                {
                    SettingApiPaymentId = table.Column<Guid>(type: "uuid", nullable: false),
                    CountryIsoCode = table.Column<string>(type: "character varying", nullable: false),
                    MerchantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApiKey = table.Column<string>(type: "character varying", nullable: false),
                    ReversalRate = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingApiPayments", x => x.SettingApiPaymentId);
                });

            migrationBuilder.CreateTable(
                name: "TransactionSens",
                columns: table => new
                {
                    TransactionSensCode = table.Column<string>(type: "character varying", nullable: false),
                    Name = table.Column<string>(type: "character varying", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("transactionsens_pk", x => x.TransactionSensCode);
                });

            migrationBuilder.CreateTable(
                name: "TransactionStatus",
                columns: table => new
                {
                    TransactionStatusCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("transactionstatus_pk", x => x.TransactionStatusCode);
                });

            migrationBuilder.CreateTable(
                name: "Transactiontype",
                columns: table => new
                {
                    TransactiontypeCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("transactionstype_pk", x => x.TransactiontypeCode);
                });

            migrationBuilder.CreateTable(
                name: "Transaction",
                columns: table => new
                {
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Memberid = table.Column<Guid>(type: "uuid", nullable: false),
                    Collectorid = table.Column<Guid>(type: "uuid", nullable: true),
                    Collectcycleid = table.Column<Guid>(type: "uuid", nullable: false),
                    Collectid = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    EventDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ReverseAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    CommissionAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    Transactiondate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    TransactiontypeCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Provider = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    TransactionSensCode = table.Column<string>(type: "character varying", maxLength: 8, nullable: false),
                    Checksum = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Method = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Msisdn = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    TransactionStatusCode = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    ReversalId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction", x => x.TransactionId);
                    table.ForeignKey(
                        name: "transaction_fk_reversal",
                        column: x => x.ReversalId,
                        principalTable: "ReversalRequest",
                        principalColumn: "ReversalId");
                    table.ForeignKey(
                        name: "transaction_fk_transactsens",
                        column: x => x.TransactionSensCode,
                        principalTable: "TransactionSens",
                        principalColumn: "TransactionSensCode");
                    table.ForeignKey(
                        name: "transaction_fk_transacttype",
                        column: x => x.TransactiontypeCode,
                        principalTable: "Transactiontype",
                        principalColumn: "TransactiontypeCode");
                    table.ForeignKey(
                        name: "transaction_fk_trastatus",
                        column: x => x.TransactionStatusCode,
                        principalTable: "TransactionStatus",
                        principalColumn: "TransactionStatusCode");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_ReversalId",
                table: "Transaction",
                column: "ReversalId");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TransactionSensCode",
                table: "Transaction",
                column: "TransactionSensCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TransactionStatusCode",
                table: "Transaction",
                column: "TransactionStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TransactiontypeCode",
                table: "Transaction",
                column: "TransactiontypeCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SettingApiPayments");

            migrationBuilder.DropTable(
                name: "Transaction");

            migrationBuilder.DropTable(
                name: "ReversalRequest");

            migrationBuilder.DropTable(
                name: "TransactionSens");

            migrationBuilder.DropTable(
                name: "Transactiontype");

            migrationBuilder.DropTable(
                name: "TransactionStatus");
        }
    }
}
