using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEstadosdeSolicitud
    {
        Task<IEnumerable<Estado_Solicitud>> ObtenerEstadosdeSolicitud();
        Task<Estado_Solicitud> ObtenerPorId(int Id_Estadosolicitud);

    }
    public class RepositorioEstadosdeSolicitud : IRepositorioEstadosdeSolicitud
    {
        private readonly string connectionString;

        public RepositorioEstadosdeSolicitud(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Estado_Solicitud>> ObtenerEstadosdeSolicitud()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Estado_Solicitud>(@$"SELECT id_estadosolicitud, 
                                                       descripcion, activo FROM estado_solicitud;");
        }

        public async Task<Estado_Solicitud> ObtenerPorId(int Id_Estadosolicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Estado_Solicitud>(
                                        @"SELECT id_estadosolicitud, descripcion, activo 
                                        FROM estado_solicitud 
                                        WHERE id_estadosolicitud = @Id_Estadosolicitud;",
                                        new { Id_Estadosolicitud });
        }
    }
}
