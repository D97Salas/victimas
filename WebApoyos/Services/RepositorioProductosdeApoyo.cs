using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioProductosdeApoyo
    {
        Task<IEnumerable<Producto_Apoyo>> ObtenerProductosdeApoyo();
        Task<Producto_Apoyo> ObtenerPorId(int Id_Productoapoyo);
    }

    public class RepositorioProductosdeApoyo : IRepositorioProductosdeApoyo
    {
        private readonly string connectionString;

        public RepositorioProductosdeApoyo(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Producto_Apoyo>> ObtenerProductosdeApoyo()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Producto_Apoyo>(@$"SELECT id_productoapoyo, 
                                                       descripcion, activo FROM producto_apoyo;");
        }

        public async Task<Producto_Apoyo> ObtenerPorId(int Id_Productoapoyo)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Producto_Apoyo>(
                                        @"SELECT id_productoapoyo, descripcion, activo 
                                        FROM producto_apoyo 
                                        WHERE id_productoapoyo = @Id_Productoapoyo;",
                                        new { Id_Productoapoyo });
        }
    }

}
