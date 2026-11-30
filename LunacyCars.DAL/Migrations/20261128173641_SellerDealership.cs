using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LunacyCars.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SellerDealership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDealership",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDealership",
                table: "Users");
        }
    }
}
