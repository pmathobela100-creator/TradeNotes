using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeNotes.Migrations
{
    /// <inheritdoc />
    public partial class Mirg01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Trades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    EntryPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StopLoss = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TakeProfit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Commission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Setup = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Strategy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AccountType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PropFirmName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MarketSession = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Platform = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RiskPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PreTradeNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntryOrderType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LimitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StopPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ExitOrderType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Slippage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FillQuality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DisciplineScore = table.Column<int>(type: "int", nullable: false),
                    ConfidenceLevel = table.Column<int>(type: "int", nullable: false),
                    StressLevel = table.Column<int>(type: "int", nullable: false),
                    SleepQuality = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PreTradeMeal = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Mistakes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LessonsLearned = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChartImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TradeId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Timeframe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PriceAtCapture = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Indicators = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChartImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChartImages_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChartImages_TradeId",
                table: "ChartImages",
                column: "TradeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChartImages");

            migrationBuilder.DropTable(
                name: "Trades");
        }
    }
}
