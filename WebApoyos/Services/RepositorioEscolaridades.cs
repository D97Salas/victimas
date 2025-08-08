using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEscolaridades
    {
        Task<IEnumerable<Escolaridad>> ObtenerEscolaridades();
        Task<Escolaridad> ObtenerPorId(int Id_Escolaridad);
    }
    public class RepositorioEscolaridades : IRepositorioEscolaridades
    {
        private readonly string connectionString;

        public RepositorioEscolaridades(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Escolaridad>> ObtenerEscolaridades()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Escolaridad>(@$"SELECT id_escolaridad, 
                                                       descripcion, activo FROM escolaridad;");
        }

        public async Task<Escolaridad> ObtenerPorId(int Id_Escolaridad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Escolaridad>(
                                        @"SELECT id_escolaridad, descripcion, activo 
                                        FROM escolaridad 
                                        WHERE id_escolaridad = @Id_Escolaridad;",
                                        new { Id_Escolaridad });
        }
    }
}
