using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioGeneros
    {
        Task<IEnumerable<Genero>> ObtenerGeneros();
        Task<Genero> ObtenerPorId(int Id_Genero);
    }
    public class RepositorioGeneros : IRepositorioGeneros
    {
        private readonly string connectionString;

        public RepositorioGeneros(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Genero>> ObtenerGeneros()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Genero>(@$"SELECT id_genero, 
                                                       descripcion, activo FROM genero;");
        }

        public async Task<Genero> ObtenerPorId(int Id_Genero)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Genero>(
                                        @"SELECT id_genero, descripcion, activo 
                                        FROM genero 
                                        WHERE id_genero = @Id_Genero;",
                                        new { Id_Genero });
        }
    }
}
