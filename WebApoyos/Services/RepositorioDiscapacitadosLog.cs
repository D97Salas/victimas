using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioDiscapacitadosLog
    {
        Task Actualizar(Discapacitado_Log discapacitado_log);
        Task<Discapacitado_Log> ObtenerPorId(int Id_Discapacitado);
        Task<int> ObtenerPorIdDiscapacitado(int Id_Discapacitado);
    }
    public class RepositorioDiscapacitadosLog : IRepositorioDiscapacitadosLog
    {
        private readonly string connectionString;

        public RepositorioDiscapacitadosLog(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<Discapacitado_Log> ObtenerPorId(int Id_Discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Discapacitado_Log>(@"
                SELECT 
	                id_discapacitado_log, accion, id_discapacitado, primer_nombre
                    segundo_nombre, primer_apellido, segundo_apellido, nombre_completo,
                    id_genero, id_tipodocumento, numero_documento, fecha_nacimiento,
                    id_etario, id_tipodiscapacidad, diagnostico, id_certificado,
                    id_escolaridad, id_actividad, email, direccion, id_zona,
                    id_comuna, id_barrio, id_vereda, numero_celular, numero_fijo,
                    id_eps, id_regimen, id_sisben, id_enfoquetransversal, id_enfoqueetnico,
                    usuario_registra, fecha_registro, usuario_modifica, fecha_modifica,
                    activo, usuario_borra, fecha_borrado
                FROM discapacitado_log
                WHERE id_discapacitado = @Id_Discapacitado;", new { Id_Discapacitado });
        }

        public async Task<int> ObtenerPorIdDiscapacitado(int Id_discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = connection.ExecuteScalarAsync<int>(@"SELECT 
	                                id_discapacitado_log
                                FROM discapacitado_log
                                WHERE id_discapacitado = @Id_discapacitado AND accion LIKE '%eliminó%'
                                ORDER BY id_discapacitado_log desc 
                                LIMIT 1", new { Id_discapacitado });
            return await id;
        }

        public async Task Actualizar(Discapacitado_Log discapacitado_Log)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"
                        UPDATE discapacitado_log 
                        SET usuario_borra = @Usuario_borra, fecha_borrado = @Fecha_borrado
                        WHERE id_discapacitado_log = @Id_discapacitado_log;", discapacitado_Log);
        }
    }
}
