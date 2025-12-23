using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScratchBankATM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "BankAccounts");

            migrationBuilder.CreateTable(
                name: "Balance",
                schema: "BankAccounts",
                columns: table => new
                {
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "GBP"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastTransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Balance", x => x.AccountId);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AggregateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AggregateType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    EventData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MonthlyCashFlow",
                schema: "BankAccounts",
                columns: table => new
                {
                    AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    MoneyIn = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MoneyInCurrency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "GBP"),
                    MoneyOut = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MoneyOutCurrency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "GBP"),
                    TransactionCount = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyCashFlow", x => new { x.AccountId, x.Year, x.Month });
                });

            migrationBuilder.CreateTable(
                name: "Snapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AggregateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AggregateType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    SnapshotData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SnapshotType = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Snapshots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_Balance_AccountNumber",
                schema: "BankAccounts",
                table: "Balance",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Events_AggregateType",
                table: "Events",
                column: "AggregateType");

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventType",
                table: "Events",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_Events_OccurredAt",
                table: "Events",
                column: "OccurredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Events_Stream",
                table: "Events",
                columns: new[] { "AggregateType", "AggregateId" });

            migrationBuilder.CreateIndex(
                name: "IX_Events_Stream_Version",
                table: "Events",
                columns: new[] { "AggregateType", "AggregateId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_Type_Event_Time",
                table: "Events",
                columns: new[] { "AggregateType", "EventType", "OccurredAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_MonthlyCashFlow_AccountId",
                schema: "BankAccounts",
                table: "MonthlyCashFlow",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_MonthlyCashFlow_Period",
                schema: "BankAccounts",
                table: "MonthlyCashFlow",
                columns: new[] { "Year", "Month" });

            migrationBuilder.CreateIndex(
                name: "IX_Snapshots_CreatedAt",
                table: "Snapshots",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Snapshots_Stream",
                table: "Snapshots",
                columns: new[] { "AggregateType", "AggregateId" });

            migrationBuilder.CreateIndex(
                name: "IX_Snapshots_Stream_Version",
                table: "Snapshots",
                columns: new[] { "AggregateType", "AggregateId", "Version" },
                unique: true);

            migrationBuilder.Sql(@"
                CREATE TABLE [dbo].[BrighterOutbox]
                (
                  [Id] [BIGINT] NOT NULL IDENTITY ,
                  [MessageId] UNIQUEIDENTIFIER NOT NULL ,
                  [Topic] NVARCHAR(255) NULL ,
                  [MessageType] NVARCHAR(32) NULL ,
                  [Timestamp] DATETIME NULL ,
                  [CorrelationId] UNIQUEIDENTIFIER NULL,
                  [ReplyTo] NVARCHAR(255) NULL,
                  [ContentType] NVARCHAR(128) NULL,
                  [Dispatched] DATETIME NULL ,
                  [HeaderBag] NTEXT NULL ,
                  [Body] NTEXT NULL ,
                  PRIMARY KEY ( [Id] )
                );

                CREATE UNIQUE NONCLUSTERED INDEX UQ_BrighterOutbox__MessageId
                ON [dbo].[BrighterOutbox](MessageId);

                CREATE NONCLUSTERED INDEX IX_BrighterOutbox__Dispatched
                ON [dbo].[BrighterOutbox](Dispatched ASC);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Balance",
                schema: "BankAccounts");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "MonthlyCashFlow",
                schema: "BankAccounts");

            migrationBuilder.DropTable(
                name: "Snapshots");

            migrationBuilder.Sql("IF OBJECT_ID('BrighterOutbox', 'U') IS NOT NULL DROP TABLE BrighterOutbox");
        }
    }
}
