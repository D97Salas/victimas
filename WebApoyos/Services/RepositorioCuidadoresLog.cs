using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioCuidadoresLog
    {
        Task Actualizar(Cuidador_Log cuidador_log);
        Task<Cuidador_Log> ObtenerPorId(int Id_Cuidador);
        Task<int> ObtenerPorIdCuidador(int Id_Cuidador);
    }
    public class RepositorioCuidadoresLog : IRepositorioCuidadoresLog
    {
        private readonly string connectionString;

        public RepositorioCuidadoresLog(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<Cuidador_Log> ObtenerPorId(int Id_Cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Cuidador_Log>(@"
                SELECT 
	                id_cuidador_log, accion, id_cuidador, primer_nombre, segundo_nombre
	                primer_apellido, segundo_apellido, nombre_completo, id_tipodocumento,
	                numero_documento, fecha_nacimiento, numero_celular, numero_fijo, email,
	                id_actividad, id_enfoquetransversal, id_enfoqueetnico, usuario_registra,
	                fecha_registro, usuario_modifica, fecha_modifica, activo, usuario_borra,
	                fecha_borrado
                FROM cuidador_log
                WHERE id_cuidador = @Id_Cuidador;", new { Id_Cuidador });
        }

        public async Task<int> ObtenerPorIdCuidador(int Id_Cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = connection.ExecuteScalarAsync<int>(@"SELECT 
	                                id_cuidador_log
                                FROM cuidador_log
                                WHERE id_cuidador = @Id_Cuidador AND accion LIKE '%eliminó%'
                                ORDER BY id_cuidador_log desc 
                                LIMIT 1", new { Id_Cuidador });
            return await id;
        }

        public async Task Actualizar(Cuidador_Log cuidador_log)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"
                        UPDATE cuidador_log 
                        SET usuario_borra = @Usuario_borra, fecha_borrado = @Fecha_borrado
                        WHERE id_cuidador_log = @Id_Cuidador_Log;", cuidador_log);
        }
    }
}
