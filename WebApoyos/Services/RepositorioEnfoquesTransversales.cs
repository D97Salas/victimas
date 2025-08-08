using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioEnfoquesTransversales
    {
        Task<IEnumerable<Enfoque_Transversal>> ObtenerEnfoquesTransversales();
        Task<Enfoque_Transversal> ObtenerPorId(int Id_Enfoquetransversal);
    }
    public class RepositorioEnfoquesTransversales : IRepositorioEnfoquesTransversales
    {
        private readonly string connectionString;

        public RepositorioEnfoquesTransversales(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Enfoque_Transversal>> ObtenerEnfoquesTransversales()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Enfoque_Transversal>(@$"SELECT id_enfoquetransversal, 
                                                       descripcion, activo FROM enfoque_transversal;");
        }

        public async Task<Enfoque_Transversal> ObtenerPorId(int Id_Enfoquetransversal)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Enfoque_Transversal>(
                                        @"SELECT id_enfoquetransversal, descripcion, activo 
                                        FROM enfoque_transversal 
                                        WHERE id_enfoquetransversal = @Id_Enfoquetransversal;",
                                        new { Id_Enfoquetransversal });
        }
    }
}
