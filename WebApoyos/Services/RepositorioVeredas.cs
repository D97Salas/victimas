using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioVeredas
    {
        Task<IEnumerable<Vereda>> ObtenerVeredas();
        Task<Vereda> ObtenerPorId(int Id_Vereda);
    }
    public class RepositorioVeredas : IRepositorioVeredas
    {
        private readonly string connectionString;

        public RepositorioVeredas(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Vereda>> ObtenerVeredas()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Vereda>(@$"SELECT id_vereda, 
                                                       descripcion, activo FROM vereda;");
        }

        public async Task<Vereda> ObtenerPorId(int Id_Vereda)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Vereda>(
                                        @"SELECT id_vereda, descripcion, activo 
                                        FROM vereda 
                                        WHERE id_vereda = @Id_Vereda;",
                                        new { Id_Vereda });
        }
    }
}
