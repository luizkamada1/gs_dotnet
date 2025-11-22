using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobMatchApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JOBS",
                columns: table => new
                {
                    ID_JOB = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TITLE = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "NCLOB", maxLength: 4000, nullable: true),
                    REQUIRED_SKILLS = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: true),
                    WORK_MODE = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: true),
                    LOCATION = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JOBS", x => x.ID_JOB);
                });

            migrationBuilder.InsertData(
                table: "JOBS",
                columns: new[] { "ID_JOB", "DESCRIPTION", "LOCATION", "REQUIRED_SKILLS", "TITLE", "WORK_MODE" },
                values: new object[,]
                {
                    { 1, "Atuar no desenvolvimento de APIs para plataforma de matching de vagas.", "São Paulo - SP", ".NET; C#; EF Core; REST", "Desenvolvedor .NET Júnior", "Remoto" },
                    { 2, "Analisar dados de mercado de trabalho e sugerir trilhas de desenvolvimento.", "São Paulo - SP", "SQL; Power BI; Python", "Analista de Dados Pleno", "Híbrido" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JOBS");
        }
    }
}
