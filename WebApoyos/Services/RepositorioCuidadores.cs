using Dapper;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioCuidadores
    {
        Task Actualizar(Cuidador cuidador);
        Task Crear(Cuidador cuidador);
        Task Borrar(Cuidador cuidador);
        Task Inactivar(Cuidador cuidador);
        Task<Cuidador> ObtenerPorId(int Id_cuidador);
        Task<bool> Existe(string Numero_documento);
        Task<IEnumerable<Cuidador>> Obtener(PaginacionViewModel paginacion);
        Task<int> Contar();
        Task<IEnumerable<Cuidador>> ObtenerPorNombresOApellidosCuidador(PaginacionViewModel paginacion, string nombreOApellidoABuscar);
        Task<IEnumerable<Cuidador>> ObtenerPorNumeroDocumentoCuidador(string numeroDocumentoABuscar);
        Task<IEnumerable<Cuidador>> ObtenerPorNombreOApellidoYPorNumeroDocumentoCuidador(string nombreOApellidoABuscar,
            string numeroDocumentoABuscar);
        Task<Cuidador> ObtenerPorIdEditar(int Id_cuidador);
        Task<IEnumerable<Cuidador>> Obtener();
        Task<int> TieneRegistrosUsuarioID(string Nombre_usuario);
        Task<int> TieneRegistrosActividadID(int id_actividad);
        Task<int> TieneRegistrosEnfoqueEtnicoID(int id_enfoqueetnico);
        Task<int> TieneRegistrosEnfoqueTransversalID(int id_enfoquetransversal);
        Task<int> TieneRegistrosTipoDocumentoID(int id_tipodocumento);
    }
    public class RepositorioCuidadores : IRepositorioCuidadores
    {
        private readonly string connectionString;
        public RepositorioCuidadores(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Actualizar(Cuidador cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE cuidador 
                    SET primer_nombre = @Primer_nombre, segundo_nombre = @Segundo_nombre, 
                        primer_apellido = @Primer_apellido, segundo_apellido = @Segundo_apellido,
                        nombre_completo = @Nombre_completo, id_tipodocumento = @Id_tipodocumento, 
                        numero_documento = @Numero_documento, fecha_nacimiento = @Fecha_nacimiento, 
                        numero_celular = @Numero_celular, numero_fijo = @Numero_fijo, email = @Email, 
                        id_actividad = @Id_actividad, id_enfoquetransversal = @Id_enfoquetransversal, 
                        id_enfoqueetnico = @Id_enfoqueetnico, usuario_modifica = @Usuario_modifica, 
                        fecha_modifica = @Fecha_modifica, activo = @Activo
                    WHERE id_cuidador = @Id_cuidador;", cuidador);
        }

        public async Task Crear(Cuidador cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var id = await connection.QuerySingleAsync<int>(@$"INSERT INTO cuidador ( 
                        primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, nombre_completo, 
                        id_tipodocumento, numero_documento, fecha_nacimiento, numero_celular, numero_fijo, 
                        email, id_actividad, id_enfoquetransversal, id_enfoqueetnico, usuario_registra, 
                        fecha_registro, usuario_modifica, fecha_modifica, activo) 
                VALUES ( @Primer_nombre, @Segundo_nombre, @Primer_apellido, @Segundo_apellido, @Nombre_completo,
                        @Id_tipodocumento, @Numero_documento, @Fecha_nacimiento, @Numero_celular, @Numero_fijo,
                        @Email, @Id_actividad, @Id_enfoquetransversal, @Id_enfoqueetnico, @Usuario_registra,
                        @Fecha_registro, @Usuario_modifica, @Fecha_modifica, @Activo);
                SELECT LAST_INSERT_ID();", cuidador);

            cuidador.Id_cuidador = id;
        }

        public async Task Borrar(Cuidador cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            await connection.ExecuteAsync(@"DELETE FROM cuidador 
                                    WHERE id_cuidador = @Id_cuidador;",
                                    new { cuidador.Id_cuidador });
        }

        public async Task Inactivar(Cuidador cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (cuidador.Activo == true)
            {
                cuidador.Activo = false;
            }
            else
            {
                cuidador.Activo = true;
            }

            await connection.ExecuteAsync(@"UPDATE cuidador 
                                    SET activo = @Activo where id_cuidador = @Id_cuidador;", cuidador);
        }

        public async Task<Cuidador> ObtenerPorId(int Id_cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Cuidador>(@$"
                SELECT 
                    cu.id_cuidador, cu.primer_nombre, cu.segundo_nombre, cu.primer_apellido, cu.segundo_apellido, 
                    cu.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    cu.numero_documento, cu.fecha_nacimiento, cu.numero_celular, cu.numero_fijo, cu.email, ac.descripcion as actividad, 
                    et.descripcion enfoque_transversal, eet.descripcion enfoque_etnico, cu.usuario_registra, cu.fecha_registro, 
                    cu.usuario_modifica, cu.fecha_modifica, cu.activo
                FROM cuidador cu
                INNER JOIN tipo_documento td 
                    ON cu.id_tipodocumento = td.id_tipodocumento
                INNER JOIN actividad ac 
                    ON cu.id_actividad = ac.id_actividad
                INNER JOIN enfoque_transversal et 
                    ON cu.id_enfoquetransversal = et.id_enfoquetransversal
                INNER JOIN enfoque_etnico eet 
                        ON cu.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE cu.id_cuidador =  @Id_cuidador;", new { Id_cuidador });
        }

        public async Task<Cuidador> ObtenerPorIdEditar(int Id_cuidador)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Cuidador>(@$"
                SELECT 
                    id_cuidador, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, 
                    nombre_completo, id_tipodocumento, numero_documento, fecha_nacimiento, numero_celular,
                    numero_fijo, email, id_actividad, id_enfoquetransversal, id_enfoqueetnico, 
                    usuario_registra, fecha_registro, usuario_modifica, fecha_modifica, activo
                FROM cuidador
                WHERE id_cuidador =  @Id_cuidador;", new { Id_cuidador });
        }

        public async Task<bool> Existe(string Numero_documento)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT 1 FROM cuidador 
                                                                WHERE numero_documento = @Numero_documento;",
                                                                new { Numero_documento });
            return existe == 1;
        }
        public async Task<IEnumerable<Cuidador>> Obtener()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Cuidador>(@$"
                SELECT 
                    id_cuidador, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, 
                    nombre_completo, id_tipodocumento, numero_documento, fecha_nacimiento, numero_celular,
                    numero_fijo, email, id_actividad, id_enfoquetransversal, id_enfoqueetnico, 
                    usuario_registra, fecha_registro, usuario_modifica, fecha_modifica, activo
                FROM cuidador
                ORDER BY nombre_completo ASC;");
        }

        public async Task<IEnumerable<Cuidador>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Cuidador>(@$"
                    SELECT 
                        cu.id_cuidador, cu.primer_nombre, cu.segundo_nombre, cu.primer_apellido, cu.segundo_apellido, 
                        cu.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                        cu.numero_documento, cu.fecha_nacimiento, cu.numero_celular, cu.numero_fijo, cu.email, ac.descripcion as actividad, 
                        et.descripcion enfoque_transversal, eet.descripcion enfoque_etnico, cu.usuario_registra, cu.fecha_registro, 
                        cu.usuario_modifica, cu.fecha_modifica, cu.activo
                    FROM cuidador cu
                    INNER JOIN tipo_documento td 
                        ON cu.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN actividad ac 
                        ON cu.id_actividad = ac.id_actividad
                    INNER JOIN enfoque_transversal et 
                        ON cu.id_enfoquetransversal = et.id_enfoquetransversal
                    INNER JOIN enfoque_etnico eet 
                        ON cu.id_enfoqueetnico = eet.id_enfoqueetnico
                    ORDER BY cu.id_cuidador ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};");
        }

        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from cuidador;");
        }

        public async Task<IEnumerable<Cuidador>> ObtenerPorNombresOApellidosCuidador(PaginacionViewModel paginacion, string nombreOApellidoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Cuidador>(@$"
                SELECT 
                    cu.id_cuidador, cu.primer_nombre, cu.segundo_nombre, cu.primer_apellido, cu.segundo_apellido, 
                    cu.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    cu.numero_documento, cu.fecha_nacimiento, cu.numero_celular, cu.numero_fijo, cu.email, ac.descripcion as actividad, 
                    et.descripcion enfoque_transversal, eet.descripcion enfoque_etnico, cu.usuario_registra, cu.fecha_registro, 
                    cu.usuario_modifica, cu.fecha_modifica, cu.activo
                FROM cuidador cu
                INNER JOIN tipo_documento td 
                    ON cu.id_tipodocumento = td.id_tipodocumento
                INNER JOIN actividad ac 
                    ON cu.id_actividad = ac.id_actividad
                INNER JOIN enfoque_transversal et 
                    ON cu.id_enfoquetransversal = et.id_enfoquetransversal
                INNER JOIN enfoque_etnico eet 
                        ON cu.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE cu.nombre_completo LIKE  @textoBuscar
                ORDER BY cu.nombre_completo ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};", new { textoBuscar });
        }

        public async Task<IEnumerable<Cuidador>> ObtenerPorNumeroDocumentoCuidador(string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            //var textoBuscar = numeroDocumentoABuscar;
            return await connection.QueryAsync<Cuidador>(@$"
                SELECT 
                    cu.id_cuidador, cu.primer_nombre, cu.segundo_nombre, cu.primer_apellido, cu.segundo_apellido, 
                    cu.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    cu.numero_documento, cu.fecha_nacimiento, cu.numero_celular, cu.numero_fijo, cu.email, ac.descripcion as actividad, 
                    et.descripcion enfoque_transversal, eet.descripcion enfoque_etnico, cu.usuario_registra, cu.fecha_registro, 
                    cu.usuario_modifica, cu.fecha_modifica, cu.activo
                FROM cuidador cu
                INNER JOIN tipo_documento td 
                    ON cu.id_tipodocumento = td.id_tipodocumento
                INNER JOIN actividad ac 
                    ON cu.id_actividad = ac.id_actividad
                INNER JOIN enfoque_transversal et 
                    ON cu.id_enfoquetransversal = et.id_enfoquetransversal
                INNER JOIN enfoque_etnico eet 
                        ON cu.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE cu.numero_documento =  @numeroDocumentoABuscar
                ORDER BY cu.nombre_completo ASC;", new { numeroDocumentoABuscar });
        }

        public async Task<IEnumerable<Cuidador>> ObtenerPorNombreOApellidoYPorNumeroDocumentoCuidador(string nombreOApellidoABuscar,
            string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Cuidador>(@$"
                SELECT 
                    cu.id_cuidador, cu.primer_nombre, cu.segundo_nombre, cu.primer_apellido, cu.segundo_apellido, 
                    cu.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    cu.numero_documento, cu.fecha_nacimiento, cu.numero_celular, cu.numero_fijo, cu.email, ac.descripcion as actividad, 
                    et.descripcion enfoque_transversal, eet.descripcion enfoque_etnico, cu.usuario_registra, cu.fecha_registro, 
                    cu.usuario_modifica, cu.fecha_modifica, cu.activo
                FROM cuidador cu
                INNER JOIN tipo_documento td 
                    ON cu.id_tipodocumento = td.id_tipodocumento
                INNER JOIN actividad ac 
                    ON cu.id_actividad = ac.id_actividad
                INNER JOIN enfoque_transversal et 
                    ON cu.id_enfoquetransversal = et.id_enfoquetransversal
                INNER JOIN enfoque_etnico eet 
                        ON cu.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE cu.nombre_completo LIKE  @textoBuscar  AND cu.numero_documento =  @numeroDocumentoABuscar
                ORDER BY cu.nombre_completo ASC;", new { textoBuscar, numeroDocumentoABuscar });
        }

        public async Task<int> TieneRegistrosUsuarioID(string Nombre_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosUsuarios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from cuidador 
                WHERE usuario_registra = @Nombre_usuario OR usuario_modifica = @Nombre_usuario;", new { Nombre_usuario });
            return await cuentaRegistrosUsuarios;
        }

        /* Validaciones ids de parámetros asociadas a otras tablas */

        /* valida id tipo_documento */
        public async Task<int> TieneRegistrosTipoDocumentoID(int id_tipodocumento)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosTiposDeDocumentos = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from cuidador 
                WHERE id_tipodocumento = @id_tipodocumento;", new { id_tipodocumento });

            return await cuentaRegistrosTiposDeDocumentos;
        }

        /* valida id actividad */
        public async Task<int> TieneRegistrosActividadID(int id_actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosActividades = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from cuidador 
                WHERE id_actividad = @id_actividad;", new { id_actividad });

            return await cuentaRegistrosActividades;
        }

        /* valida id enfoque_transversal */
        public async Task<int> TieneRegistrosEnfoqueTransversalID(int id_enfoquetransversal)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEnfoquesTransversales = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from cuidador 
                WHERE id_enfoquetransversal = @id_enfoquetransversal;", new { id_enfoquetransversal });

            return await cuentaRegistrosEnfoquesTransversales;
        }

        /* valida id enfoque_etnico */
        public async Task<int> TieneRegistrosEnfoqueEtnicoID(int id_enfoqueetnico)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEnfoquesEtnicos = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from cuidador 
                WHERE id_enfoqueetnico = @id_enfoqueetnico;", new { id_enfoqueetnico });

            return await cuentaRegistrosEnfoquesEtnicos;
        }

    }
}
