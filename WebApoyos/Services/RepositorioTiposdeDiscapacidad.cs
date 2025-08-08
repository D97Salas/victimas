using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioTiposdeDiscapacidad
    {
        Task<IEnumerable<Tipo_Discapacidad>> ObtenerTiposdeDiscapacidad();
        Task<Tipo_Discapacidad> ObtenerPorId(int Id_Tipodiscapacidad);
    }
    public class RepositorioTiposdeDiscapacidad : IRepositorioTiposdeDiscapacidad
    {
        private readonly string connectionString;

        public RepositorioTiposdeDiscapacidad(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Tipo_Discapacidad>> ObtenerTiposdeDiscapacidad()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Tipo_Discapacidad>(@$"SELECT id_tipodiscapacidad, 
                                                       descripcion, activo FROM tipo_discapacidad;");
        }
        public async Task<Tipo_Discapacidad> ObtenerPorId(int Id_Tipodiscapacidad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Tipo_Discapacidad>(
                                        @"SELECT id_tipodiscapacidad, descripcion, activo 
                                        FROM tipo_discapacidad 
                                        WHERE id_tipodiscapacidad = @Id_Tipodiscapacidad;",
                                        new { Id_Tipodiscapacidad });
        }
    }
}
