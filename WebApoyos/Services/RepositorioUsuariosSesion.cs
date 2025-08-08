using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioUsuariosSesion
    {
        Task Actualizar(Usuario_Sesion usuario_sesion);
        Task Crear(Usuario_Sesion usuarioSesion);
        Task<Usuario_Sesion> ObtenerPorId(int Id_Usuariosesion);
        Task<int> ObtenerPorIdUsuarioSesion(int Id_usuario);
    }
    public class RepositorioUsuariosSesion : IRepositorioUsuariosSesion
    {
        private readonly string connectionString;

        public RepositorioUsuariosSesion(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Crear(Usuario_Sesion usuarioSesion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@$"
                INSERT INTO usuario_sesion (
                    id_usuario, nombre_usuario, fecha_iniciosesion, fecha_finsesion, sesion_valida, activo ) 
                VALUES    ( 
                    @Id_usuario, @Nombre_Usuario, @Fecha_Iniciosesion, @Fecha_Finsesion, @Sesion_Valida, @Activo );
                SELECT LAST_INSERT_ID();", usuarioSesion);
            usuarioSesion.Id_Usuariosesion = id;
        }

        public async Task<int> ObtenerPorIdUsuarioSesion(int Id_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = connection.ExecuteScalarAsync<int>(@"SELECT 
                            id_usuariosesion
                        FROM usuario_sesion
                        WHERE   id_usuario = @Id_usuario AND fecha_finsesion IS NULL AND sesion_valida = true
                        ORDER BY id_usuariosesion desc 
                        LIMIT 1;", new { Id_usuario });
            return await id;
        }

        public async Task Actualizar(Usuario_Sesion usuario_sesion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"
                        UPDATE usuario_sesion 
                        SET fecha_finsesion = @Fecha_Finsesion
                        WHERE id_usuariosesion = @Id_Usuariosesion;", usuario_sesion);
        }

        public async Task<Usuario_Sesion> ObtenerPorId(int Id_Usuariosesion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Usuario_Sesion>(@"
                SELECT 
	                id_usuariosesion, id_usuario, nombre_usuario, fecha_iniciosesion, 
                    fecha_finsesion, sesion_valida, sesion_valida 
                FROM usuario_sesion
                WHERE
                	id_usuariosesion = @Id_Usuariosesion;", new { Id_Usuariosesion });
        }

    }
}
