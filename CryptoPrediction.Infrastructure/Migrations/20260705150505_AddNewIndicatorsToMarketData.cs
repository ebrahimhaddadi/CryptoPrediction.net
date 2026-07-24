using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CryptoPrediction.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNewIndicatorsToMarketData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SMA_20",
                table: "MarketData",
                newName: "RSI");

            migrationBuilder.RenameColumn(
                name: "RSI_14",
                table: "MarketData",
                newName: "MACD");

            migrationBuilder.AddColumn<decimal>(
                name: "EMA_20",
                table: "MarketData",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EMA_20",
                table: "MarketData");

            migrationBuilder.RenameColumn(
                name: "RSI",
                table: "MarketData",
                newName: "SMA_20");

            migrationBuilder.RenameColumn(
                name: "MACD",
                table: "MarketData",
                newName: "RSI_14");
        }
    }
}
