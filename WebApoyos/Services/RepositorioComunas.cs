using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioComunas
    {
        Task<IEnumerable<Comuna>> ObtenerComunas();
        Task<Comuna> ObtenerPorId(int Id_Comuna);
    }
    public class RepositorioComunas : IRepositorioComunas
    {
        private readonly string connectionString;

        public RepositorioComunas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Comuna>> ObtenerComunas()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Comuna>(@$"SELECT id_comuna, descripcion, activo FROM comuna;");
        }

        public async Task<Comuna> ObtenerPorId(int Id_Comuna)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Comuna>(
                                        @"SELECT id_comuna, descripcion, activo 
                                        FROM comuna 
                                        WHERE id_comuna = @Id_Comuna;",
                                        new { Id_Comuna });
        }
    }
}
