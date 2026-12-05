using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BanchoNET.Core.Migrations
{
    /// <inheritdoc />
    public partial class ScoreFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProfileDefaultMaxLength",
                table: "Stats",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ProfileDefaultMaxStars",
                table: "Stats",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProfileDefaultMinLength",
                table: "Stats",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ProfileDefaultMinStars",
                table: "Stats",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "ClockRate",
                table: "Scores",
                type: "numeric(6,3)",
                nullable: false,
                defaultValue: 1f);

            migrationBuilder.AddColumn<float>(
                name: "StarRating",
                table: "Scores",
                type: "numeric(9,3)",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "Scores" SET "ClockRate" = 1.5 WHERE (';' || "ModKeys") LIKE '%;DT;%' OR (';' || "ModKeys") LIKE '%;NC;%';
                UPDATE "Scores" SET "ClockRate" = 0.75 WHERE (';' || "ModKeys") LIKE '%;HT;%' OR (';' || "ModKeys") LIKE '%;DC;%';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileDefaultMaxLength",
                table: "Stats");

            migrationBuilder.DropColumn(
                name: "ProfileDefaultMaxStars",
                table: "Stats");

            migrationBuilder.DropColumn(
                name: "ProfileDefaultMinLength",
                table: "Stats");

            migrationBuilder.DropColumn(
                name: "ProfileDefaultMinStars",
                table: "Stats");

            migrationBuilder.DropColumn(
                name: "ClockRate",
                table: "Scores");

            migrationBuilder.DropColumn(
                name: "StarRating",
                table: "Scores");
        }
    }
}
