using Dapper;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioActividades
    {
        Task Actualizar(Actividad actividad);
        Task Crear(Actividad actividad);
        Task Borrar(Actividad actividad);
        Task Inactivar(Actividad actividad);
        Task<Actividad> ObtenerPorId(int Id_Actividad);
        Task<int> Contar();
        Task<bool> Existe(string descripcion);
        Task<IEnumerable<Actividad>> Obtener(PaginacionViewModel paginacion);
        Task<IEnumerable<Actividad>> ObtenerPorActividad(string ObtenerPorActividad);
        Task<IEnumerable<Actividad>> ObtenerActividades();
    }

    public class RepositorioActividades : IRepositorioActividades
    {

        private readonly string connectionString;

        public RepositorioActividades(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Actualizar(Actividad actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE actividad 
                SET descripcion = @Descripcion 
                WHERE id_actividad = @Id_Actividad;", actividad);
        }
        public async Task Crear(Actividad actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@$"INSERT INTO actividad 
                    (descripcion, activo) 
                VALUES (@Descripcion, @Activo);
                SELECT LAST_INSERT_ID();", actividad);

            actividad.Id_Actividad = id;
        }

        public async Task Borrar(Actividad actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"DELETE FROM actividad 
                WHERE id_actividad = @Id_Actividad;", new { actividad.Id_Actividad });
        }

        public async Task Inactivar(Actividad actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (actividad.Activo == true)
            {
                actividad.Activo = false;
            }
            else
            {
                actividad.Activo = true;
            }

            await connection.ExecuteAsync(@"UPDATE actividad 
                SET activo = @Activo 
                WHERE id_actividad = @Id_Actividad;", actividad);
        }

        public async Task<Actividad> ObtenerPorId(int id_Actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Actividad>(@"SELECT 
                    id_actividad, descripcion, activo FROM actividad 
                WHERE id_actividad = @Id_Actividad;", new { id_Actividad });
        }

        public async Task<bool> Existe(string descripcion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT 1 
                FROM actividad 
                WHERE descripcion = @Descripcion;", new { descripcion });
            return existe == 1;
        }

        public async Task<IEnumerable<Actividad>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Actividad>(@$"SELECT id_actividad, descripcion, activo FROM actividad  
                                                       limit {paginacion.RecordsPorPagina} 
                                                       offset  {paginacion.RecordsASaltar};");

        }

        public async Task<IEnumerable<Actividad>> ObtenerPorActividad(string actividadBuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + actividadBuscar + "%";
            return await connection.QueryAsync<Actividad>(@$"SELECT id_actividad, descripcion, activo FROM actividad
                                                        where descripcion like @textoBuscar
                                                       order by descripcion asc;", new { textoBuscar });
        }

        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from actividad;");
        }

        public async Task<IEnumerable<Actividad>> ObtenerActividades()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Actividad>(@$"SELECT id_actividad, descripcion, activo FROM actividad;");
        }
    }
}
