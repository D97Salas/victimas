using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEtarios
    {
        Task<IEnumerable<Etario>> ObtenerEtarios();
        Task<Etario> ObtenerPorId(int Id_Etario);
    }
    public class RepositorioEtarios : IRepositorioEtarios
    {
        private readonly string connectionString;

        public RepositorioEtarios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Etario>> ObtenerEtarios()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Etario>(@$"SELECT id_etario, 
                                                       descripcion, activo FROM etario;");
        }

        public async Task<Etario> ObtenerPorId(int Id_Etario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Etario>(
                                        @"SELECT id_etario, descripcion, activo 
                                        FROM etario 
                                        WHERE id_etario = @Id_Etario;",
                                        new { Id_Etario });
        }
    }
}
