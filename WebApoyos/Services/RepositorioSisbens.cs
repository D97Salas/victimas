using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioSisbens
    {
        Task<IEnumerable<Sisben>> ObtenerSisbens();
        Task<Sisben> ObtenerPorId(int Id_Sisben);
    }
    public class RepositorioSisbens : IRepositorioSisbens
    {
        private readonly string connectionString;

        public RepositorioSisbens(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Sisben>> ObtenerSisbens()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Sisben>(@$"SELECT id_sisben, 
                                                       descripcion, activo FROM sisben;");
        }

        public async Task<Sisben> ObtenerPorId(int Id_Sisben)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Sisben>(
                                        @"SELECT id_sisben, descripcion, activo 
                                        FROM sisben 
                                        WHERE id_sisben = @Id_Sisben;",
                                        new { Id_Sisben });
        }
    }
}
