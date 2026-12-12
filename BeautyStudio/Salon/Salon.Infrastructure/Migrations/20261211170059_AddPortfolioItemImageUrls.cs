using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salon.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPortfolioItemImageUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThumbnailUrl",
                table: "PortfolioItems");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "PortfolioItems",
                newName: "ImageUrl1");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl2",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl3",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl4",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl5",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl6",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl2",
                table: "PortfolioItems");

            migrationBuilder.DropColumn(
                name: "ImageUrl3",
                table: "PortfolioItems");

            migrationBuilder.DropColumn(
                name: "ImageUrl4",
                table: "PortfolioItems");

            migrationBuilder.DropColumn(
                name: "ImageUrl5",
                table: "PortfolioItems");

            migrationBuilder.DropColumn(
                name: "ImageUrl6",
                table: "PortfolioItems");

            migrationBuilder.RenameColumn(
                name: "ImageUrl1",
                table: "PortfolioItems",
                newName: "ImageUrl");

            migrationBuilder.AddColumn<string>(
                name: "ThumbnailUrl",
                table: "PortfolioItems",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
