using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioRegimenes
    {
        Task<IEnumerable<Regimen>> ObtenerRegimenes();
        Task<Regimen> ObtenerPorId(int Id_Regimen);
    }
    public class RepositorioRegimenes : IRepositorioRegimenes
    {
        private readonly string connectionString;

        public RepositorioRegimenes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Regimen>> ObtenerRegimenes()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Regimen>(@$"SELECT id_regimen, 
                                                       descripcion, activo FROM regimen;");
        }

        public async Task<Regimen> ObtenerPorId(int Id_Regimen)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Regimen>(
                                        @"SELECT id_regimen, descripcion, activo 
                                        FROM regimen 
                                        WHERE id_regimen = @Id_Regimen;",
                                        new { Id_Regimen });
        }
    }
}
