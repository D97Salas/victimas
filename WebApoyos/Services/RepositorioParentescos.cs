using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioParentescos
    {
        Task<IEnumerable<Parentesco>> ObtenerParentescos();
        Task<Parentesco> ObtenerPorId(int Id_Parentesco);
    }

    public class RepositorioParentescos : IRepositorioParentescos
    {
        private readonly string connectionString;

        public RepositorioParentescos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Parentesco>> ObtenerParentescos()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Parentesco>(@$"SELECT id_parentesco, 
                                                       descripcion, activo FROM parentesco;");
        }

        public async Task<Parentesco> ObtenerPorId(int Id_Parentesco)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Parentesco>(
                                        @"SELECT id_parentesco, descripcion, activo 
                                        FROM parentesco 
                                        WHERE id_parentesco = @Id_Parentesco;",
                                        new { Id_Parentesco });
        }
    }
}
