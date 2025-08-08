using Dapper;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioSolicitudes
    {
        /* Métodos propios del Controlador de Solicitudes*/
        Task Actualizar(Solicitud solicitud);
        Task Crear(Solicitud solicitud);
        Task Borrar(Solicitud solicitud);
        Task Inactivar(Solicitud solicitud);
        Task<Solicitud> ObtenerPorId(int Id_solicitud);
        Task<IEnumerable<Solicitud>> Obtener(PaginacionViewModel paginacion);
        Task<int> Contar();
        Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocumentoDiscapacitado(string numeroDocumentoABuscar);
        Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocumentoCuidador(string numeroDocumentoABuscar);

        Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocDiscapacitadoYCuidador(string numeroDocumentoDiscapacitadoABuscar,
            string numeroDocumentoCuidadorABuscar);
        Task<Solicitud> ObtenerPorIdEditar(int Id_solicitud);

        /* Métodos auxiliares de Cuidador y Discapacitado */
        Task<int> TieneRegistrosCuidador(int Id_Cuidador);
        Task<int> TieneRegistrosDiscapacitado(int Id_discapacitado);

        Task<bool> Existe(Solicitud solicitud);
        Task<int> TieneRegistrosUsuarioID(string Nombre_usuario);
    }
    public class RepositorioSolicitudes : IRepositorioSolicitudes
    {
        private readonly string connectionString;
        public RepositorioSolicitudes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Actualizar(Solicitud solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE solicitud 
                  SET 
                    fecha_solicitud = @Fecha_solicitud, id_discapacitado = @Id_discapacitado,
                    id_cuidador = @Id_cuidador, id_parentesco = @Id_parentesco,
                    id_estadosolicitud = @Id_estadosolicitud, id_productoapoyo = @Id_productoapoyo,
                    usuario_modifica = @Usuario_modifica, fecha_modifica = @Fecha_modifica,
                    nombre_soporte = @Nombre_Soporte, url_soporte =@Url_Soporte, observaciones = @Observaciones, 
                    activo = @Activo 
                  WHERE id_solicitud = @Id_solicitud;", solicitud);
        }

        public async Task Crear(Solicitud solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@$"INSERT INTO solicitud (
                            fecha_solicitud, id_discapacitado, id_cuidador, id_parentesco,
                            id_estadosolicitud, id_productoapoyo, usuario_registra, fecha_registro,
                            usuario_modifica, fecha_modifica, nombre_soporte, url_soporte, observaciones, activo ) 
                VALUES    ( @Fecha_solicitud, @Id_discapacitado, @Id_cuidador, @Id_parentesco,
                            @Id_estadosolicitud, @Id_productoapoyo, @Usuario_registra, @Fecha_registro,
                            @Usuario_modifica, @Fecha_modifica, @Nombre_Soporte, @Url_Soporte, @Observaciones, @Activo );
                SELECT LAST_INSERT_ID();", solicitud);
            solicitud.Id_solicitud = id;
        }

        public async Task Borrar(Solicitud solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"DELETE FROM solicitud 
                                    WHERE id_solicitud = @Id_solicitud;",
                                    new { solicitud.Id_solicitud });
        }

        public async Task Inactivar(Solicitud solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (solicitud.Activo == true)
            {
                solicitud.Activo = false;
            }
            else
            {
                solicitud.Activo = true;
            }
            await connection.ExecuteAsync(@"UPDATE solicitud 
                SET activo = @Activo where id_solicitud = @Id_solicitud;", solicitud);
        }

        public async Task<Solicitud> ObtenerPorId(int Id_solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Solicitud>(@$"
                SELECT 
                	sol.id_solicitud, sol.fecha_solicitud, sol.id_discapacitado, di.nombre_completo nombreDiscapacitado, 
                    di.numero_documento numeroDocDiscapacitado, sol.id_cuidador, cu.nombre_completo nombreCuidador, 
                    cu.numero_documento numeroDocCuidador, sol.id_parentesco, pr.descripcion parentesco, 
                    sol.id_estadosolicitud, ess.descripcion estadoSolicitud, sol.id_productoapoyo, prd.descripcion productoApoyo,
                    sol.usuario_registra, sol.fecha_registro, sol.usuario_modifica, sol.fecha_modifica, sol.nombre_soporte,
                    sol.url_soporte, sol.observaciones, sol.activo
                FROM solicitud sol
                	INNER JOIN discapacitado di
                	ON sol.id_discapacitado = di.id_discapacitado
                	INNER JOIN cuidador cu
                	ON sol.id_cuidador = cu.id_cuidador
                	INNER JOIN parentesco pr
                	ON sol.id_parentesco = pr.id_parentesco
                	INNER JOIN estado_solicitud ess
                	ON sol.id_estadosolicitud = ess.id_estadosolicitud
                	INNER JOIN producto_apoyo prd
                	ON sol.id_productoapoyo = prd.id_productoapoyo
                WHERE sol.id_solicitud =  @Id_solicitud;", new { Id_solicitud });
        }
        public async Task<Solicitud> ObtenerPorIdEditar(int Id_solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Solicitud>(@$"SELECT 
                    id_solicitud, fecha_solicitud, id_discapacitado, id_cuidador, id_parentesco, 
                    id_estadosolicitud , id_productoapoyo, usuario_registra, fecha_registro, usuario_modifica, 
                    fecha_modifica, nombre_soporte, url_soporte, observaciones, activo
                FROM solicitud
                WHERE id_solicitud =  @Id_solicitud;", new { Id_solicitud });
        }

        public async Task<IEnumerable<Solicitud>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Solicitud>(@$"
                SELECT 
                	sol.id_solicitud, sol.fecha_solicitud, sol.id_discapacitado, di.nombre_completo nombreDiscapacitado, 
                    di.numero_documento numeroDocDiscapacitado, sol.id_cuidador, cu.nombre_completo nombreCuidador, 
                    cu.numero_documento numeroDocCuidador, sol.id_parentesco, pr.descripcion parentesco, 
                    sol.id_estadosolicitud, ess.descripcion estadoSolicitud, sol.id_productoapoyo, prd.descripcion productoApoyo,
                    sol.usuario_registra, sol.fecha_registro, sol.usuario_modifica, sol.fecha_modifica, sol.nombre_soporte,
                    sol.url_soporte, sol.observaciones, sol.activo
                FROM solicitud sol
                	INNER JOIN discapacitado di
                	ON sol.id_discapacitado = di.id_discapacitado
                	INNER JOIN cuidador cu
                	ON sol.id_cuidador = cu.id_cuidador
                	INNER JOIN parentesco pr
                	ON sol.id_parentesco = pr.id_parentesco
                	INNER JOIN estado_solicitud ess
                	ON sol.id_estadosolicitud = ess.id_estadosolicitud
                	INNER JOIN producto_apoyo prd
                	ON sol.id_productoapoyo = prd.id_productoapoyo
             ORDER BY sol.id_solicitud ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};");
        }
        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from solicitud;");
        }

        public async Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocumentoCuidador(string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Solicitud>(@$"
                 SELECT 
                	sol.id_solicitud, sol.fecha_solicitud, sol.id_discapacitado, di.nombre_completo nombreDiscapacitado, 
                    di.numero_documento numeroDocDiscapacitado, sol.id_cuidador, cu.nombre_completo nombreCuidador, 
                    cu.numero_documento numeroDocCuidador, sol.id_parentesco, pr.descripcion parentesco, 
                    sol.id_estadosolicitud, ess.descripcion estadoSolicitud, sol.id_productoapoyo, prd.descripcion productoApoyo,
                    sol.usuario_registra, sol.fecha_registro, sol.usuario_modifica, sol.fecha_modifica, sol.nombre_soporte,
                    sol.url_soporte, sol.observaciones, sol.activo
                FROM solicitud sol
                	INNER JOIN discapacitado di
                	ON sol.id_discapacitado = di.id_discapacitado
                	INNER JOIN cuidador cu
                	ON sol.id_cuidador = cu.id_cuidador
                	INNER JOIN parentesco pr
                	ON sol.id_parentesco = pr.id_parentesco
                	INNER JOIN estado_solicitud ess
                	ON sol.id_estadosolicitud = ess.id_estadosolicitud
                	INNER JOIN producto_apoyo prd
                	ON sol.id_productoapoyo = prd.id_productoapoyo
                WHERE cu.numero_documento =  @numeroDocumentoABuscar
                ORDER BY sol.id_solicitud ASC;", new { numeroDocumentoABuscar });
        }
        public async Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocumentoDiscapacitado(string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Solicitud>(@$"
                 SELECT 
                	sol.id_solicitud, sol.fecha_solicitud, sol.id_discapacitado, di.nombre_completo nombreDiscapacitado, 
                    di.numero_documento numeroDocDiscapacitado, sol.id_cuidador, cu.nombre_completo nombreCuidador, 
                    cu.numero_documento numeroDocCuidador, sol.id_parentesco, pr.descripcion parentesco, 
                    sol.id_estadosolicitud, ess.descripcion estadoSolicitud, sol.id_productoapoyo, prd.descripcion productoApoyo,
                    sol.usuario_registra, sol.fecha_registro, sol.usuario_modifica, sol.fecha_modifica, sol.nombre_soporte,
                    sol.url_soporte, sol.observaciones, sol.activo
                FROM solicitud sol
                	INNER JOIN discapacitado di
                	ON sol.id_discapacitado = di.id_discapacitado
                	INNER JOIN cuidador cu
                	ON sol.id_cuidador = cu.id_cuidador
                	INNER JOIN parentesco pr
                	ON sol.id_parentesco = pr.id_parentesco
                	INNER JOIN estado_solicitud ess
                	ON sol.id_estadosolicitud = ess.id_estadosolicitud
                	INNER JOIN producto_apoyo prd
                	ON sol.id_productoapoyo = prd.id_productoapoyo
                WHERE di.numero_documento =  @numeroDocumentoABuscar
                ORDER BY sol.id_solicitud ASC;", new { numeroDocumentoABuscar });
        }
        public async Task<IEnumerable<Solicitud>> ObtenerPorNumeroDocDiscapacitadoYCuidador(string numeroDocumentoDiscapacitadoABuscar,
            string numeroDocumentoCuidadorABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Solicitud>(@$"
                 SELECT 
                	sol.id_solicitud, sol.fecha_solicitud, sol.id_discapacitado, di.nombre_completo nombreDiscapacitado, 
                    di.numero_documento numeroDocDiscapacitado, sol.id_cuidador, cu.nombre_completo nombreCuidador, 
                    cu.numero_documento numeroDocCuidador, sol.id_parentesco, pr.descripcion parentesco, 
                    sol.id_estadosolicitud, ess.descripcion estadoSolicitud, sol.id_productoapoyo, prd.descripcion productoApoyo,
                    sol.usuario_registra, sol.fecha_registro, sol.usuario_modifica, sol.fecha_modifica, sol.nombre_soporte,
                    sol.url_soporte, sol.observaciones, sol.activo
                FROM solicitud sol
                	INNER JOIN discapacitado di
                	ON sol.id_discapacitado = di.id_discapacitado
                	INNER JOIN cuidador cu
                	ON sol.id_cuidador = cu.id_cuidador
                	INNER JOIN parentesco pr
                	ON sol.id_parentesco = pr.id_parentesco
                	INNER JOIN estado_solicitud ess
                	ON sol.id_estadosolicitud = ess.id_estadosolicitud
                	INNER JOIN producto_apoyo prd
                	ON sol.id_productoapoyo = prd.id_productoapoyo
                WHERE di.numero_documento =  @numeroDocumentoDiscapacitadoABuscar 
                AND   cu.numero_documento = @numeroDocumentoCuidadorABuscar
                ORDER BY sol.id_solicitud ASC;", new { numeroDocumentoDiscapacitadoABuscar, numeroDocumentoCuidadorABuscar });
        }

        public async Task<bool> Existe(Solicitud solicitud)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT 1 FROM solicitud 
                    WHERE id_solicitud != @Id_solicitud
                    AND fecha_solicitud = @Fecha_solicitud 
                    AND id_discapacitado = @Id_discapacitado
                    AND id_cuidador = @Id_cuidador
                    AND id_parentesco = @Id_parentesco
                    AND id_estadosolicitud = @Id_estadosolicitud
                    AND id_productoapoyo = @Id_productoapoyo;", solicitud);
            return existe == 1;
        }

        public async Task<int> TieneRegistrosCuidador(int Id_Cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosCuidador = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from solicitud
                                WHERE id_cuidador = @Id_Cuidador", new { Id_Cuidador });
            return await cuentaRegistrosCuidador;
        }

        public async Task<int> TieneRegistrosDiscapacitado(int Id_discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosDiscapacitados = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from solicitud
                                WHERE id_discapacitado = @Id_discapacitado", new { Id_discapacitado });
            return await cuentaRegistrosDiscapacitados;
        }

        public async Task<int> TieneRegistrosUsuarioID(string Nombre_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosUsuarios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from solicitud 
                WHERE usuario_registra = @Nombre_usuario OR usuario_modifica = @Nombre_usuario;", new { Nombre_usuario });
            return await cuentaRegistrosUsuarios;
        }

    }
}
