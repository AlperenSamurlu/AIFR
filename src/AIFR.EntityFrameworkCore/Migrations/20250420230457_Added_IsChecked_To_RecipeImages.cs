using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIFR.Migrations
{
    /// <inheritdoc />
    public partial class Added_IsChecked_To_RecipeImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChecked",
                table: "RecipeImages",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChecked",
                table: "RecipeImages");
        }
    }
}
