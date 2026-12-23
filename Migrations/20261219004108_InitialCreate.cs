using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCareApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "PersonneSequence");

            migrationBuilder.CreateTable(
                name: "Proprietaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [PersonneSequence]"),
                    Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    AdressePostale = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    DateInscription = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proprietaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Veterinaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [PersonneSequence]"),
                    Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Specialite = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animaux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Espece = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Race = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Poids = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NumeroPuce = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    ProprietaireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animaux", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Animaux_Proprietaires_ProprietaireId",
                        column: x => x.ProprietaireId,
                        principalTable: "Proprietaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateHeure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Diagnostic = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TraitementPrescrit = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CoutTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Statut = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AnimalId = table.Column<int>(type: "int", nullable: false),
                    VeterinaireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultations_Animaux_AnimalId",
                        column: x => x.AnimalId,
                        principalTable: "Animaux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Consultations_Veterinaires_VeterinaireId",
                        column: x => x.VeterinaireId,
                        principalTable: "Veterinaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Animaux_NumeroPuce",
                table: "Animaux",
                column: "NumeroPuce",
                unique: true,
                filter: "[NumeroPuce] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Animaux_ProprietaireId",
                table: "Animaux",
                column: "ProprietaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_AnimalId",
                table: "Consultations",
                column: "AnimalId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_VeterinaireId",
                table: "Consultations",
                column: "VeterinaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Veterinaires_Matricule",
                table: "Veterinaires",
                column: "Matricule",
                unique: true,
                filter: "[Matricule] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultations");

            migrationBuilder.DropTable(
                name: "Animaux");

            migrationBuilder.DropTable(
                name: "Veterinaires");

            migrationBuilder.DropTable(
                name: "Proprietaires");

            migrationBuilder.DropSequence(
                name: "PersonneSequence");
        }
    }
}
