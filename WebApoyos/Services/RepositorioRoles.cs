using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioRoles
    {
        Task<IEnumerable<Rol>> ObtenerRoles();
        Task<Rol> ObtenerPorId(int Id_rol);
    }
    public class RepositorioRoles : IRepositorioRoles
    {
        private readonly string connectionString;

        public RepositorioRoles(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Rol>> ObtenerRoles()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Rol>(@$"
                SELECT 
                    id_rol, descripcion, activo 
                FROM rol;");
        }

        public async Task<Rol> ObtenerPorId(int Id_rol)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Rol>(@"
                SELECT 
                    id_rol, descripcion, activo 
                FROM rol 
                WHERE id_rol = @Id_rol;", new { Id_rol });
        }
    }
}
