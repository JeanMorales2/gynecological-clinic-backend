using Ginecologia.Modules.Autorizacion.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ginecologia.Modules.Autorizacion.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AutorizacionDbContext))]
    [Migration("20261202000000_AddEstudiosPermission")]
    public partial class AddEstudiosPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "INSERT INTO autorizacion.permission_definitions (key, descripcion) VALUES ('estudios.gestionar', 'Ver, crear y editar estudios de ultrasonido y colposcopia');");

            migrationBuilder.Sql(
                "INSERT INTO autorizacion.role_permission_grants (role, permission_key) VALUES ('Ginecologa', 'estudios.gestionar');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE FROM autorizacion.role_permission_grants WHERE permission_key = 'estudios.gestionar';");

            migrationBuilder.Sql(
                "DELETE FROM autorizacion.permission_definitions WHERE key = 'estudios.gestionar';");
        }
    }
}
