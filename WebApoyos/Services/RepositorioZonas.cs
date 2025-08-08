using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioZonas
    {
        Task<IEnumerable<Zona>> ObtenerZonas();
        Task<Zona> ObtenerPorId(int Id_Zona);
    }
    public class RepositorioZonas : IRepositorioZonas
    {
        private readonly string connectionString;

        public RepositorioZonas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Zona>> ObtenerZonas()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Zona>(@$"SELECT id_zona, 
                                                       descripcion, activo FROM zona;");
        }

        public async Task<Zona> ObtenerPorId(int Id_Zona)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Zona>(
                                        @"SELECT id_zona, descripcion, activo 
                                        FROM zona 
                                        WHERE id_zona = @Id_Zona;",
                                        new { Id_Zona });
        }
    }
}
