using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunacyCars.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ListingLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEvidence",
                table: "Image",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSold",
                table: "Cars",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "LastServiceDate",
                table: "Cars",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReportedDamage",
                table: "Cars",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CarPriceEntry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CarId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarPriceEntry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CarPriceEntry_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("INSERT INTO CarPriceEntry (CarId, Price, RecordedAt) SELECT Id, Price, SYSUTCDATETIME() FROM Cars");

            migrationBuilder.CreateIndex(
                name: "IX_CarPriceEntry_CarId",
                table: "CarPriceEntry",
                column: "CarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarPriceEntry");

            migrationBuilder.DropColumn(
                name: "IsEvidence",
                table: "Image");

            migrationBuilder.DropColumn(
                name: "IsSold",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "LastServiceDate",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "ReportedDamage",
                table: "Cars");
        }
    }
}
