using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEPSs
    {
        Task<IEnumerable<Eps>> ObtenerEPSs();
        Task<Eps> ObtenerPorId(int Id_Eps);
    }
    public class RepositorioEPSs : IRepositorioEPSs
    {
        private readonly string connectionString;

        public RepositorioEPSs(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Eps>> ObtenerEPSs()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Eps>(@$"SELECT id_eps, 
                                                       descripcion, activo FROM eps;");
        }

        public async Task<Eps> ObtenerPorId(int Id_Eps)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Eps>(
                                        @"SELECT id_eps, descripcion, activo 
                                        FROM eps 
                                        WHERE id_eps = @Id_Eps;",
                                        new { Id_Eps });
        }
    }
}
