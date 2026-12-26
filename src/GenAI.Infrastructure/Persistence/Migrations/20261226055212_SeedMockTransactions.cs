using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GenAI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedMockTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MockTransactions",
                columns: new[] { "Id", "Amount", "CreatedAt", "CurrencyCode", "DestinationCountry", "Status", "TransactionReference", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 500m, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "USD", "USA", "Processing", "TXN1001", new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 750m, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "GBP", "UK", "Completed", "TXN1002", new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 1200m, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "CAD", "Canada", "Pending", "TXN1003", new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 900m, new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "AUD", "Australia", "Failed", "TXN1004", new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MockTransactions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MockTransactions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MockTransactions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MockTransactions",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
