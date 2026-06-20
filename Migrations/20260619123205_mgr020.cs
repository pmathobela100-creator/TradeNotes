using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeNotes.Migrations
{
    /// <inheritdoc />
    public partial class mgr020 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmotionalState",
                table: "Trades",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImpulseControl",
                table: "Trades",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "JournaledTrade",
                table: "Trades",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ReviewedRules",
                table: "Trades",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RiskTolerance",
                table: "Trades",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TookBreaks",
                table: "Trades",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmotionalState",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ImpulseControl",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "JournaledTrade",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "ReviewedRules",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "RiskTolerance",
                table: "Trades");

            migrationBuilder.DropColumn(
                name: "TookBreaks",
                table: "Trades");
        }
    }
}
