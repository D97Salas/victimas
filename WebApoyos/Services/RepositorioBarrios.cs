using Dapper;
using Humanizer;
using System.Threading;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioBarrios
    {
        Task Actualizar(Barrio barrio);
        Task Crear(Barrio barrio);
        Task Borrar(Barrio barrio);
        Task Inactivar(Barrio barrio);
        Task<Barrio> ObtenerPorId(int Id_Barrio);
        Task<bool> Existe(string descripcion);
        Task<IEnumerable<Barrio>> Obtener(PaginacionViewModel paginacion);


        Task<int> Contar();

        Task<IEnumerable<Barrio>> ObtenerPorBarrio(string ObtenerPorBarrio);

        Task<IEnumerable<Barrio>> ObtenerBarrios();
        Task<IEnumerable<Barrio>> ObtenerBarriosPorComuna(int Id_Comuna);
        Task<Barrio> ObtenerPorIdEditar(int Id_barrio);
    }
    public class RepositorioBarrios : IRepositorioBarrios
    {
        private readonly string connectionString;

        public RepositorioBarrios(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Actualizar(Barrio barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE barrio 
                SET id_comuna = @Id_Comuna, descripcion = @Descripcion 
                WHERE id_barrio = @Id_Barrio;", barrio);
        }

        public async Task Crear(Barrio barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var id = await connection.QuerySingleAsync<int>(@$"INSERT INTO 
                barrio (id_comuna, descripcion, activo) 
                VALUES (@Id_Comuna, @Descripcion, @Activo);
                SELECT LAST_INSERT_ID();", barrio);

            barrio.Id_barrio = id;
        }

        public async Task Borrar(Barrio barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            await connection.ExecuteAsync(@"DELETE FROM barrio 
                WHERE id_barrio = @Id_barrio;", new { barrio.Id_barrio });
        }

        public async Task Inactivar(Barrio barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (barrio.Activo == true)
            {
                barrio.Activo = false;
            }
            else
            {
                barrio.Activo = true;
            }

            await connection.ExecuteAsync(@"UPDATE barrio 
                SET activo = @Activo WHERE id_barrio = @Id_Barrio;", barrio);
        }

        public async Task<Barrio> ObtenerPorId(int id_barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Barrio>(@$"
                SELECT 
                    b.id_barrio, c.descripcion as comuna, b.activo
                FROM barrio b
                INNER JOIN comuna c
                    ON b.id_comuna = c.id_comuna
                WHERE b.id_barrio = @id_barrio;", new { id_barrio });
        }

        public async Task<Barrio> ObtenerPorIdEditar(int Id_barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Barrio>(@$"
                SELECT 
                    id_barrio, id_comuna, descripcion, activo
                FROM barrio
                WHERE id_barrio = @Id_barrio;", new { Id_barrio });
        }

        public async Task<bool> Existe(string descripcion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT 1 FROM barrio 
                WHERE descripcion = @descripcion;", new { descripcion });
            return existe == 1;
        }

        public async Task<IEnumerable<Barrio>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Barrio>(@$"
                SELECT b.id_barrio, c.descripcion as comuna, b.descripcion, b.activo 
                FROM barrio b
                INNER JOIN comuna c 
                    ON b.id_comuna = c.id_comuna
                ORDER BY b.id_barrio ASC
                limit {paginacion.RecordsPorPagina} 
                offset  {paginacion.RecordsASaltar};");
        }

        public async Task<IEnumerable<Barrio>> ObtenerPorBarrio(string barrioBuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + barrioBuscar + "%";
            return await connection.QueryAsync<Barrio>(@$"SELECT id_barrio, id_comuna, descripcion, activo FROM barrio
                                                        where descripcion like @textoBuscar
                                                       order by descripcion asc;", new { textoBuscar });
        }

        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from barrio;");
        }



        public async Task<IEnumerable<Barrio>> ObtenerBarrios()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Barrio>(@$"SELECT id_barrio, id_comuna, descripcion, activo FROM barrio;");
        }

        public async Task<IEnumerable<Barrio>> ObtenerBarriosPorComuna(int Id_Comuna)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Barrio>(@$"SELECT id_barrio, id_comuna, descripcion, activo FROM barrio  
                                                       WHERE id_comuna = @Id_Comuna
                                                       ORDER BY descripcion ASC;", new { Id_Comuna });
        }


        public async Task<IEnumerable<Barrio>> ObtenerPorDescripcionBarrio(PaginacionViewModel paginacion, string Descripcion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + Descripcion + "%";
            return await connection.QueryAsync<Barrio>(@$"
                SELECT b.id_barrio, c.descripcion as comuna, b.descripcion, b.activo 
                FROM barrio b
                INNER JOIN comuna c 
                    ON b.id_comuna = c.id_comuna
                WHERE b.descripcion LIKE  @textoBuscar
                ORDER BY b.id_barrio ASC
                limit {paginacion.RecordsPorPagina} 
                offset  {paginacion.RecordsASaltar};", new { textoBuscar });
        }
        

        //public async Task<Barrio> ObtenerPorId(int id_barrio)
        //{
        //    using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

        //    return await connection.QueryFirstOrDefaultAsync<Barrio>(
        //                                                    @"SELECT id_barrio, id_comuna, descripcion, activo 
        //                                                    FROM barrio 
        //                                                    WHERE id_barrio = @Id_Barrio;", new { id_barrio });
        //}

    }
}
