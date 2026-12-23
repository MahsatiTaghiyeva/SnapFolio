using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SnapFolio.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialProjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "Category", "Description", "DisplayOrder", "ImageUrl", "IsPublished", "ProjectUrl", "Title" },
                values: new object[,]
                {
                    { 1, "Photography", "Photography portfolio project.", 1, "assets/img/portfolio/portfolio-portrait-1.webp", true, null, "Capturing Moments" },
                    { 2, "Design", "Creative woodcraft design project.", 2, "assets/img/portfolio/portfolio-2.webp", true, null, "Woodcraft Design" },
                    { 3, "Automotive", "Automotive photography project.", 3, "assets/img/portfolio/portfolio-portrait-2.webp", true, null, "Classic Beauty" },
                    { 4, "Nature", "Nature photography project.", 4, "assets/img/portfolio/portfolio-portrait-4.webp", true, null, "Natural Growth" },
                    { 5, "Photography", "Urban photography project.", 5, "assets/img/portfolio/portfolio-5.webp", true, null, "Urban Stories" },
                    { 6, "Design", "Digital design project.", 6, "assets/img/portfolio/portfolio-6.webp", true, null, "Digital Experience" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
