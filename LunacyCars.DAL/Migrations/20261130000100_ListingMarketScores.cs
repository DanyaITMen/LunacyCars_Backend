using LunacyCars.DAL.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LunacyCars.DAL.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261130000100_ListingMarketScores")]
public sealed class ListingMarketScores : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE dbo.ListingMarketScores (
            CarId int NOT NULL PRIMARY KEY REFERENCES dbo.Cars(Id) ON DELETE CASCADE,
            InputHash char(64) NOT NULL,
            Result nvarchar(max) NOT NULL
        )
        """);

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "ListingMarketScores", schema: "dbo");
}
