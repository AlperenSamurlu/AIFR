using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace AIFR.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeVectorTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:vector", ",,");

            migrationBuilder.CreateTable(
                name: "RecipeVectors",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    ContentVector = table.Column<Vector>(type: "vector(384)", nullable: false),
                    VectorModel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeVectors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeVectors_Recipes_Id",
                        column: x => x.Id,
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS ix_recipevectors_contentvector 
                ON ""RecipeVectors"" 
                USING ivfflat (""ContentVector"" vector_cosine_ops)
                WITH (lists = 1000);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DROP INDEX IF EXISTS ix_recipevectors_contentvector;");

            migrationBuilder.DropTable(
                name: "RecipeVectors");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:vector", ",,");
        }
    }
}
