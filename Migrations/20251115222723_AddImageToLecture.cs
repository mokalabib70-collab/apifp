using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearningSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddImageToLecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "Content",
                table: "Lecture",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "Content",
                table: "Lecture");
        }
    }
}
