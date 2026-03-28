using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionCandidatures.Migrations
{
    /// <inheritdoc />
    public partial class EnrichCandidatProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnneesExperience",
                table: "Candidats",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Competences",
                table: "Candidats",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "Candidats",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NiveauEtudes",
                table: "Candidats",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PortfolioUrl",
                table: "Candidats",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnneesExperience",
                table: "Candidats");

            migrationBuilder.DropColumn(
                name: "Competences",
                table: "Candidats");

            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "Candidats");

            migrationBuilder.DropColumn(
                name: "NiveauEtudes",
                table: "Candidats");

            migrationBuilder.DropColumn(
                name: "PortfolioUrl",
                table: "Candidats");
        }
    }
}
