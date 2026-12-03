using Ginecologia.Modules.Autorizacion.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ginecologia.Modules.Autorizacion.Infrastructure.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AutorizacionDbContext))]
    [Migration("20261203100000_UpdateNotificacionesPermissionDescription")]
    public partial class UpdateNotificacionesPermissionDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE autorizacion.permission_definitions SET descripcion = 'Ver las notificaciones (cumpleaños del día) y enviar promociones por WhatsApp' WHERE key = 'notificaciones.gestionar';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE autorizacion.permission_definitions SET descripcion = 'Gestionar notificaciones y probar el envío de correos' WHERE key = 'notificaciones.gestionar';");
        }
    }
}
