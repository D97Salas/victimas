using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioSolicitudesLog
    {
        Task Actualizar(Solicitud_Log solicitud_log);
        Task<Solicitud_Log> ObtenerPorId(int Id_solicitud);
        Task<int> ObtenerPorIdSolicitud(int Id_solicitud);
    }
    public class RepositorioSolicitudesLog : IRepositorioSolicitudesLog
    {
        private readonly string connectionString;

        public RepositorioSolicitudesLog(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<Solicitud_Log> ObtenerPorId(int Id_solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Solicitud_Log>(@"
                SELECT 
	                id_solicitud_log, accion, id_solicitud, fecha_solicitud, id_discapacitado,
                    id_cuidador, id_parentesco, id_estadosolicitud, id_productoapoyo, usuario_registra,
                    fecha_registro, usuario_modifica, fecha_modifica, nombre_soporte, url_soporte,
                    observaciones, activo, usuario_borra, fecha_borrado
                FROM solicitud_log
                WHERE id_solicitud = @Id_solicitud;", new { Id_solicitud });
        }

        public async Task<int> ObtenerPorIdSolicitud(int Id_solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = connection.ExecuteScalarAsync<int>(@"SELECT 
	                                id_solicitud_log
                                FROM solicitud_log
                                WHERE id_solicitud = @Id_solicitud AND accion LIKE '%eliminó%'
                                ORDER BY id_solicitud_log desc 
                                LIMIT 1;", new { Id_solicitud });
            return await id;
        }

        public async Task Actualizar(Solicitud_Log solicitud_log)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"
                        UPDATE solicitud_log 
                        SET usuario_borra = @Usuario_borra, fecha_borrado = @Fecha_borrado
                        WHERE id_solicitud_log = @Id_solicitud_log;", solicitud_log);
        }
    }
}
