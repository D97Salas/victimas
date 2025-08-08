using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioUsuariosLog
    {
        Task Actualizar(Usuario_Log usuario_log);
        Task<Usuario_Log> ObtenerPorId(int Id_usuario);
        Task<int> ObtenerPorIdUsuario(int Id_usuario);
    }
    public class RepositorioUsuariosLog : IRepositorioUsuariosLog
    {
        private readonly string connectionString;

        public RepositorioUsuariosLog(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<Usuario_Log> ObtenerPorId(int Id_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Usuario_Log>(@"
                SELECT 
	                id_usuario_log, accion, id_usuario, primer_nombre, segundo_nombre, primer_apellido,
                    segundo_apellido, nombre_completo, id_tipodocumento, numero_documento,
                    numero_celular, numero_fijo, email, id_rol, nombre_usuario, contrasenia,
                    usuario_registra, fecha_registro, usuario_modifica, fecha_modifica,
                    activo, bloqueado, usuario_borra, fecha_borrado
                FROM usuario_log
                WHERE id_usuario = @Id_usuario;", new { Id_usuario });
        }

        public async Task<int> ObtenerPorIdUsuario(int Id_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = connection.ExecuteScalarAsync<int>(@"SELECT 
	                                id_usuario_log
                                FROM usuario_log
                                WHERE id_usuario = @Id_usuario AND accion LIKE '%eliminó%'
                                ORDER BY id_usuario_log desc 
                                LIMIT 1", new { Id_usuario });
            return await id;
        }

        public async Task Actualizar(Usuario_Log usuario_log)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"
                        UPDATE usuario_log 
                        SET usuario_borra = @Usuario_borra, fecha_borrado = @Fecha_borrado
                        WHERE id_usuario_log = @Id_Usuario_Log;", usuario_log);
        }

    }
}
