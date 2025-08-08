using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEnfoquesEtnicos
    {
        Task<IEnumerable<Enfoque_Etnico>> ObtenerEnfoquesEtnicos();
        Task<Enfoque_Etnico> ObtenerPorId(int Id_Enfoqueetnico);
    }
    public class RepositorioEnfoquesEtnicos : IRepositorioEnfoquesEtnicos
    {
        private readonly string connectionString;

        public RepositorioEnfoquesEtnicos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Enfoque_Etnico>> ObtenerEnfoquesEtnicos()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Enfoque_Etnico>(@$"SELECT id_enfoqueetnico, 
                                                       descripcion, activo FROM enfoque_etnico;");
        }

        public async Task<Enfoque_Etnico> ObtenerPorId(int Id_Enfoqueetnico)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Enfoque_Etnico>(
                                        @"SELECT id_enfoqueetnico, descripcion, activo 
                                        FROM enfoque_etnico 
                                        WHERE id_enfoqueetnico = @Id_Enfoqueetnico;",
                                        new { Id_Enfoqueetnico });
        }
    }
}
