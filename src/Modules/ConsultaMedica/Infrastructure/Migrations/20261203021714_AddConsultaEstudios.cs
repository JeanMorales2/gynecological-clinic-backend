using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ginecologia.Modules.ConsultaMedica.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddConsultaEstudios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "consulta_estudios",
                schema: "consulta_medica",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    consulta_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_estudio = table.Column<DateOnly>(type: "date", nullable: false),
                    datos = table.Column<string>(type: "jsonb", nullable: false),
                    realizado_por_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consulta_estudios", x => x.id);
                    table.ForeignKey(
                        name: "FK_consulta_estudios_consultas_consulta_id",
                        column: x => x.consulta_id,
                        principalSchema: "consulta_medica",
                        principalTable: "consultas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_consulta_estudios_consulta",
                schema: "consulta_medica",
                table: "consulta_estudios",
                column: "consulta_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "consulta_estudios",
                schema: "consulta_medica");
        }
    }
}
