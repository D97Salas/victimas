using Dapper;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioDiscapacitados
    {
        Task Actualizar(Discapacitado discapacitado);
        Task Crear(Discapacitado discapacitado);
        Task Borrar(Discapacitado discapacitado);
        Task Inactivar(Discapacitado discapacitado);
        Task<Discapacitado> ObtenerPorId(int Id_discapacitado);
        Task<bool> Existe(string Numero_documento);
        Task<IEnumerable<Discapacitado>> Obtener(PaginacionViewModel paginacion);
        Task<int> Contar();
        Task<IEnumerable<Discapacitado>> ObtenerPorNombresOApellidosDiscapacitado(PaginacionViewModel paginacion, string nombreOApellidoABuscar);
        Task<IEnumerable<Discapacitado>> ObtenerPorNumeroDocumentoDiscapacitado(string numeroDocumentoABuscar);
        Task<IEnumerable<Discapacitado>> ObtenerPorNombreOApellidoYPorNumeroDocumentoDiscapacitado(string nombreOApellidoABuscar,
            string numeroDocumentoABuscar);
        Task<Discapacitado> ObtenerPorIdEditar(int Id_discapacitado);
        Task<IEnumerable<Discapacitado>> Obtener();
        Task<int> TieneRegistrosUsuarioID(string Nombre_usuario);
        Task<int> TieneRegistrosGeneroID(int id_genero);
        Task<int> TieneRegistrosTipoDocumentoID(int id_tipodocumento);
        Task<int> TieneRegistrosEtarioID(int id_etario);
        Task<int> TieneRegistrosTipoDiscapacidadID(int id_tipodiscapacidad);
        Task<int> TieneRegistrosCertificadoDiscapacidadID(int id_certificado);
        Task<int> TieneRegistrosEscolaridadID(int id_escolaridad);
        Task<int> TieneRegistrosActividadID(int id_actividad);
        Task<int> TieneRegistrosZonaID(int id_zona);
        Task<int> TieneRegistrosComunaID(int id_comuna);
        Task<int> TieneRegistrosBarrioID(int id_barrio);
        Task<int> TieneRegistrosVeredaID(int id_vereda);
        Task<int> TieneRegistrosEpsID(int id_eps);
        Task<int> TieneRegistrosRegimenID(int id_regimen);
        Task<int> TieneRegistrosEnfoqueTransversalID(int id_enfoquetransversal);
        Task<int> TieneRegistrosEnfoqueEtnicoID(int id_enfoqueetnico);
    }
    public class RepositorioDiscapacitados : IRepositorioDiscapacitados
    {
        private readonly string connectionString;
        public RepositorioDiscapacitados(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task Actualizar(Discapacitado discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE discapacitado 
                    SET primer_nombre = @Primer_nombre, segundo_nombre = @Segundo_nombre, 
                        primer_apellido = @Primer_apellido, segundo_apellido = @Segundo_apellido,
                        nombre_completo = @Nombre_completo, id_genero = @Id_genero, 
                        id_tipodocumento = @Id_tipodocumento, numero_documento = @Numero_documento, 
                        fecha_nacimiento = @Fecha_nacimiento,  id_etario = @Id_etario,
                        id_tipodiscapacidad = @Id_tipodiscapacidad, diagnostico = @Diagnostico,
                        id_certificado = @Id_certificado, id_escolaridad = @Id_escolaridad,
                        id_actividad = @Id_actividad, email = @Email,  
                        direccion = @Direccion, id_zona = @Id_zona, 
                        id_comuna = @Id_comuna, id_barrio = @Id_barrio,
                        id_vereda = @Id_vereda, numero_celular = @Numero_celular, 
                        numero_fijo = @Numero_fijo, id_eps = @Id_eps, 
                        id_regimen = @Id_regimen, id_sisben = @Id_sisben, 
                        id_enfoquetransversal = @Id_enfoquetransversal, id_enfoqueetnico = @Id_enfoqueetnico, 
                        usuario_modifica = @Usuario_modifica, fecha_modifica = @Fecha_modifica, 
                        activo = @Activo
                    WHERE id_discapacitado = @Id_discapacitado;", discapacitado);
        }

        public async Task Crear(Discapacitado discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var id = await connection.QuerySingleAsync<int>(@$"INSERT INTO discapacitado 
                        (primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, nombre_completo, 
                        id_genero, id_tipodocumento, numero_documento, fecha_nacimiento, id_etario, 
                        id_tipodiscapacidad, diagnostico, id_certificado, id_escolaridad, id_actividad, 
                        email, direccion, id_zona, id_comuna, id_barrio, id_vereda, numero_celular,
                        numero_fijo, id_eps, id_regimen, id_sisben, id_enfoquetransversal, id_enfoqueetnico,
                        usuario_registra, fecha_registro, usuario_modifica, fecha_modifica, activo) 
                VALUES  (@Primer_nombre, @Segundo_nombre, @Primer_apellido, @Segundo_apellido,
                        @Nombre_completo, @Id_genero, @Id_tipodocumento, @Numero_documento, 
                        @Fecha_nacimiento,  @Id_etario, @Id_tipodiscapacidad, @Diagnostico,
                        @Id_certificado, @Id_escolaridad, @Id_actividad, @Email,  
                        @Direccion, @Id_zona, @Id_comuna, @Id_barrio,
                        @Id_vereda, @Numero_celular, @Numero_fijo, @Id_eps, 
                        @Id_regimen, @Id_sisben, @Id_enfoquetransversal, @Id_enfoqueetnico, 
                        @Usuario_registra, @Fecha_registro, @Usuario_modifica, @Fecha_modifica, 
                        @Activo);
                SELECT LAST_INSERT_ID();", discapacitado);

            discapacitado.Id_discapacitado = id;
        }

        public async Task Borrar(Discapacitado discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            await connection.ExecuteAsync(@"DELETE FROM discapacitado 
                                    WHERE id_discapacitado = @Id_discapacitado;",
                                    new { discapacitado.Id_discapacitado });
        }

        public async Task Inactivar(Discapacitado discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (discapacitado.Activo == true)
            {
                discapacitado.Activo = false;
            }
            else
            {
                discapacitado.Activo = true;
            }

            await connection.ExecuteAsync(@"UPDATE discapacitado 
                                    SET activo = @Activo where id_discapacitado = @Id_discapacitado;", discapacitado);
        }

        public async Task<Discapacitado> ObtenerPorId(int Id_discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Discapacitado>(@$"
                SELECT 
	                di.id_discapacitado, di.primer_nombre, di.segundo_nombre, di.primer_apellido, di.segundo_apellido, 
                    di.nombre_completo, ge.descripcion genero_desc,  td.descripcion_corta tpdoc_desc_corta, 
                    td.descripcion tpdoc_descripcion, di.numero_documento, di.fecha_nacimiento, et.descripcion etario_desc, 
                    tpd.descripcion tpdisc_desc, di.diagnostico, crt.descripcion certificado_desc, esc.descripcion escolaridad_desc, 
                    ac.descripcion actividad_desc, di.email, di.direccion, zn.descripcion zona_desc, cm.descripcion comuna_desc, 
                    brr.descripcion barrio_desc, vrd.descripcion vereda_desc, di.numero_celular, di.numero_fijo, ep.descripcion eps_desc,
                    rgm.descripcion regimen_desc, sbn.descripcion sisben_desc, etr.descripcion enfoquetransversal_desc, 
                    eet.descripcion enfoqueetnico_desc, di.usuario_registra, di.fecha_registro, di.usuario_modifica, di.fecha_modifica, 
                    di.activo
                FROM discapacitado di
                    INNER JOIN genero ge
                    	ON di.id_genero = ge.id_genero
                    INNER JOIN tipo_documento td 
                        ON di.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN etario et
                    	ON di.id_etario = et.id_etario
                    INNER JOIN tipo_discapacidad tpd
                    	ON di.id_tipodiscapacidad = tpd.id_tipodiscapacidad
                    INNER JOIN certificado_discapacidad crt
                    	ON di.id_certificado = crt.id_certificado
                    INNER JOIN escolaridad esc
                    	ON di.id_escolaridad = esc.id_escolaridad
                    INNER JOIN actividad ac 
                        ON di.id_actividad = ac.id_actividad
                    INNER JOIN zona zn
                    	ON di.id_zona = zn.id_zona
                    INNER JOIN comuna cm
                    	ON di.id_comuna = cm.id_comuna
                    INNER JOIN barrio brr
                    	ON di.id_barrio = brr.id_barrio
                    INNER JOIN vereda vrd
                    	ON di.id_vereda = vrd.id_vereda
                    INNER JOIN eps ep
                    	ON di.id_eps = ep.id_eps
                    INNER JOIN regimen rgm
                    	ON di.id_regimen = rgm.id_regimen
                    INNER JOIN sisben sbn
                    	ON di.id_sisben = sbn.id_sisben
                    INNER JOIN enfoque_transversal etr 
                        ON di.id_enfoquetransversal = etr.id_enfoquetransversal
                    INNER JOIN enfoque_etnico eet 
                            ON di.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE di.id_discapacitado =  @Id_discapacitado;", new { Id_discapacitado });
        }

        public async Task<Discapacitado> ObtenerPorIdEditar(int Id_discapacitado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Discapacitado>(@$"
                SELECT 
                    id_discapacitado, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido,
	                nombre_completo, id_genero, id_tipodocumento, numero_documento, fecha_nacimiento,
	                id_etario, id_tipodiscapacidad, diagnostico, id_certificado, id_escolaridad, 
	                id_actividad, email, direccion, id_zona, id_comuna, id_barrio, id_vereda,
	                numero_celular, numero_fijo, id_eps, id_regimen, id_sisben, id_enfoquetransversal,
	                id_enfoqueetnico, usuario_registra, fecha_registro, usuario_modifica, fecha_modifica,
	                activo
                FROM discapacitado
                WHERE id_discapacitado =  @Id_discapacitado;", new { Id_discapacitado });
        }

        public async Task<bool> Existe(string Numero_documento)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var existe = await connection.QueryFirstOrDefaultAsync<int>(@"SELECT 1 FROM discapacitado 
                                                                WHERE numero_documento = @Numero_documento;",
                                                                new { Numero_documento });
            return existe == 1;
        }
        public async Task<IEnumerable<Discapacitado>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Discapacitado>(@$"
                SELECT 
	                di.id_discapacitado, di.primer_nombre, di.segundo_nombre, di.primer_apellido, di.segundo_apellido, 
                    di.nombre_completo, ge.descripcion genero_desc,  td.descripcion_corta tpdoc_desc_corta, 
                    td.descripcion tpdoc_descripcion, di.numero_documento, di.fecha_nacimiento, et.descripcion etario_desc, 
                    tpd.descripcion tpdisc_desc, di.diagnostico, crt.descripcion certificado_desc, esc.descripcion escolaridad_desc, 
                    ac.descripcion actividad_desc, di.email, di.direccion, zn.descripcion zona_desc, cm.descripcion comuna_desc, 
                    brr.descripcion barrio_desc, vrd.descripcion vereda_desc, di.numero_celular, di.numero_fijo, ep.descripcion eps_desc,
                    rgm.descripcion regimen_desc, sbn.descripcion sisben_desc, etr.descripcion enfoquetransversal_desc, 
                    eet.descripcion enfoqueetnico_desc, di.usuario_registra, di.fecha_registro, di.usuario_modifica, di.fecha_modifica, 
                    di.activo
                FROM discapacitado di
                    INNER JOIN genero ge
                    	ON di.id_genero = ge.id_genero
                    INNER JOIN tipo_documento td 
                        ON di.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN etario et
                    	ON di.id_etario = et.id_etario
                    INNER JOIN tipo_discapacidad tpd
                    	ON di.id_tipodiscapacidad = tpd.id_tipodiscapacidad
                    INNER JOIN certificado_discapacidad crt
                    	ON di.id_certificado = crt.id_certificado
                    INNER JOIN escolaridad esc
                    	ON di.id_escolaridad = esc.id_escolaridad
                    INNER JOIN actividad ac 
                        ON di.id_actividad = ac.id_actividad
                    INNER JOIN zona zn
                    	ON di.id_zona = zn.id_zona
                    INNER JOIN comuna cm
                    	ON di.id_comuna = cm.id_comuna
                    INNER JOIN barrio brr
                    	ON di.id_barrio = brr.id_barrio
                    INNER JOIN vereda vrd
                    	ON di.id_vereda = vrd.id_vereda
                    INNER JOIN eps ep
                    	ON di.id_eps = ep.id_eps
                    INNER JOIN regimen rgm
                    	ON di.id_regimen = rgm.id_regimen
                    INNER JOIN sisben sbn
                    	ON di.id_sisben = sbn.id_sisben
                    INNER JOIN enfoque_transversal etr 
                        ON di.id_enfoquetransversal = etr.id_enfoquetransversal
                    INNER JOIN enfoque_etnico eet 
                            ON di.id_enfoqueetnico = eet.id_enfoqueetnico
             ORDER BY di.id_discapacitado ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};");
        }

        public async Task<IEnumerable<Discapacitado>> Obtener()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Discapacitado>(@$"
                SELECT 
                    id_discapacitado, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido,
	                nombre_completo, id_genero, id_tipodocumento, numero_documento, fecha_nacimiento,
	                id_etario, id_tipodiscapacidad, diagnostico, id_certificado, id_escolaridad, 
	                id_actividad, email, direccion, id_zona, id_comuna, id_barrio, id_vereda,
	                numero_celular, numero_fijo, id_eps, id_regimen, id_sisben, id_enfoquetransversal,
	                id_enfoqueetnico, usuario_registra, fecha_registro, usuario_modifica, fecha_modifica,
	                activo
                FROM discapacitado
                ORDER BY nombre_completo ASC;");
        }

        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from discapacitado;");
        }

        public async Task<IEnumerable<Discapacitado>> ObtenerPorNombresOApellidosDiscapacitado(PaginacionViewModel paginacion,
            string nombreOApellidoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Discapacitado>(@$"
                SELECT 
                	di.id_discapacitado, di.primer_nombre, di.segundo_nombre, di.primer_apellido, di.segundo_apellido, 
                    di.nombre_completo, ge.descripcion genero_desc,  td.descripcion_corta tpdoc_desc_corta, 
                    td.descripcion tpdoc_descripcion, di.numero_documento, di.fecha_nacimiento, et.descripcion etario_desc, 
                    tpd.descripcion tpdisc_desc, di.diagnostico, crt.descripcion certificado_desc, esc.descripcion escolaridad_desc, 
                    ac.descripcion actividad_desc, di.email, di.direccion, zn.descripcion zona_desc, cm.descripcion comuna_desc, 
                    brr.descripcion barrio_desc, vrd.descripcion vereda_desc, di.numero_celular, di.numero_fijo, ep.descripcion eps_desc,
                    rgm.descripcion regimen_desc, sbn.descripcion sisben_desc, etr.descripcion enfoquetransversal_desc, 
                    eet.descripcion enfoqueetnico_desc, di.usuario_registra, di.fecha_registro, di.usuario_modifica, di.fecha_modifica, 
                    di.activo
                FROM discapacitado di
                    INNER JOIN genero ge
                    	ON di.id_genero = ge.id_genero
                    INNER JOIN tipo_documento td 
                        ON di.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN etario et
                    	ON di.id_etario = et.id_etario
                    INNER JOIN tipo_discapacidad tpd
                    	ON di.id_tipodiscapacidad = tpd.id_tipodiscapacidad
                    INNER JOIN certificado_discapacidad crt
                    	ON di.id_certificado = crt.id_certificado
                    INNER JOIN escolaridad esc
                    	ON di.id_escolaridad = esc.id_escolaridad
                    INNER JOIN actividad ac 
                        ON di.id_actividad = ac.id_actividad
                    INNER JOIN zona zn
                    	ON di.id_zona = zn.id_zona
                    INNER JOIN comuna cm
                    	ON di.id_comuna = cm.id_comuna
                    INNER JOIN barrio brr
                    	ON di.id_barrio = brr.id_barrio
                    INNER JOIN vereda vrd
                    	ON di.id_vereda = vrd.id_vereda
                    INNER JOIN eps ep
                    	ON di.id_eps = ep.id_eps
                    INNER JOIN regimen rgm
                    	ON di.id_regimen = rgm.id_regimen
                    INNER JOIN sisben sbn
                    	ON di.id_sisben = sbn.id_sisben
                    INNER JOIN enfoque_transversal etr 
                        ON di.id_enfoquetransversal = etr.id_enfoquetransversal
                    INNER JOIN enfoque_etnico eet 
                        ON di.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE di.nombre_completo LIKE  @textoBuscar
                ORDER BY di.nombre_completo ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};", new { textoBuscar });
        }

        public async Task<IEnumerable<Discapacitado>> ObtenerPorNumeroDocumentoDiscapacitado(string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            //var textoBuscar = numeroDocumentoABuscar;
            return await connection.QueryAsync<Discapacitado>(@$"
                SELECT 
                	di.id_discapacitado, di.primer_nombre, di.segundo_nombre, di.primer_apellido, di.segundo_apellido, 
                    di.nombre_completo, ge.descripcion genero_desc,  td.descripcion_corta tpdoc_desc_corta, 
                    td.descripcion tpdoc_descripcion, di.numero_documento, di.fecha_nacimiento, et.descripcion etario_desc, 
                    tpd.descripcion tpdisc_desc, di.diagnostico, crt.descripcion certificado_desc, esc.descripcion escolaridad_desc, 
                    ac.descripcion actividad_desc, di.email, di.direccion, zn.descripcion zona_desc, cm.descripcion comuna_desc, 
                    brr.descripcion barrio_desc, vrd.descripcion vereda_desc, di.numero_celular, di.numero_fijo, ep.descripcion eps_desc,
                    rgm.descripcion regimen_desc, sbn.descripcion sisben_desc, etr.descripcion enfoquetransversal_desc, 
                    eet.descripcion enfoqueetnico_desc, di.usuario_registra, di.fecha_registro, di.usuario_modifica, di.fecha_modifica, 
                    di.activo
                FROM discapacitado di
                INNER JOIN genero ge
                	ON di.id_genero = ge.id_genero
                INNER JOIN tipo_documento td 
                    ON di.id_tipodocumento = td.id_tipodocumento
                INNER JOIN etario et
                	ON di.id_etario = et.id_etario
                INNER JOIN tipo_discapacidad tpd
                	ON di.id_tipodiscapacidad = tpd.id_tipodiscapacidad
                INNER JOIN certificado_discapacidad crt
                	ON di.id_certificado = crt.id_certificado
                INNER JOIN escolaridad esc
                	ON di.id_escolaridad = esc.id_escolaridad
                INNER JOIN actividad ac 
                    ON di.id_actividad = ac.id_actividad
                INNER JOIN zona zn
                	ON di.id_zona = zn.id_zona
                INNER JOIN comuna cm
                	ON di.id_comuna = cm.id_comuna
                INNER JOIN barrio brr
                	ON di.id_barrio = brr.id_barrio
                INNER JOIN vereda vrd
                	ON di.id_vereda = vrd.id_vereda
                INNER JOIN eps ep
                	ON di.id_eps = ep.id_eps
                INNER JOIN regimen rgm
                	ON di.id_regimen = rgm.id_regimen
                INNER JOIN sisben sbn
                	ON di.id_sisben = sbn.id_sisben
                INNER JOIN enfoque_transversal etr 
                    ON di.id_enfoquetransversal = etr.id_enfoquetransversal
                INNER JOIN enfoque_etnico eet 
                    ON di.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE di.numero_documento =  @numeroDocumentoABuscar
                ORDER BY di.nombre_completo ASC;", new { numeroDocumentoABuscar });
        }

        public async Task<IEnumerable<Discapacitado>> ObtenerPorNombreOApellidoYPorNumeroDocumentoDiscapacitado(string nombreOApellidoABuscar,
            string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Discapacitado>(@$"
                SELECT 
	                di.id_discapacitado, di.primer_nombre, di.segundo_nombre, di.primer_apellido, di.segundo_apellido, 
                    di.nombre_completo, ge.descripcion genero_desc,  td.descripcion_corta tpdoc_desc_corta, 
                    td.descripcion tpdoc_descripcion, di.numero_documento, di.fecha_nacimiento, et.descripcion etario_desc, 
                    tpd.descripcion tpdisc_desc, di.diagnostico, crt.descripcion certificado_desc, esc.descripcion escolaridad_desc, 
                    ac.descripcion actividad_desc, di.email, di.direccion, zn.descripcion zona_desc, cm.descripcion comuna_desc, 
                    brr.descripcion barrio_desc, vrd.descripcion vereda_desc, di.numero_celular, di.numero_fijo, ep.descripcion eps_desc,
                    rgm.descripcion regimen_desc, sbn.descripcion sisben_desc, etr.descripcion enfoquetransversal_desc, 
                    eet.descripcion enfoqueetnico_desc, di.usuario_registra, di.fecha_registro, di.usuario_modifica, di.fecha_modifica, 
                    di.activo
                FROM discapacitado di
                    INNER JOIN genero ge
                    	ON di.id_genero = ge.id_genero
                    INNER JOIN tipo_documento td 
                        ON di.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN etario et
                    	ON di.id_etario = et.id_etario
                    INNER JOIN tipo_discapacidad tpd
                    	ON di.id_tipodiscapacidad = tpd.id_tipodiscapacidad
                    INNER JOIN certificado_discapacidad crt
                    	ON di.id_certificado = crt.id_certificado
                    INNER JOIN escolaridad esc
                    	ON di.id_escolaridad = esc.id_escolaridad
                    INNER JOIN actividad ac 
                        ON di.id_actividad = ac.id_actividad
                    INNER JOIN zona zn
                    	ON di.id_zona = zn.id_zona
                    INNER JOIN comuna cm
                    	ON di.id_comuna = cm.id_comuna
                    INNER JOIN barrio brr
                    	ON di.id_barrio = brr.id_barrio
                    INNER JOIN vereda vrd
                    	ON di.id_vereda = vrd.id_vereda
                    INNER JOIN eps ep
                    	ON di.id_eps = ep.id_eps
                    INNER JOIN regimen rgm
                    	ON di.id_regimen = rgm.id_regimen
                    INNER JOIN sisben sbn
                    	ON di.id_sisben = sbn.id_sisben
                    INNER JOIN enfoque_transversal etr 
                        ON di.id_enfoquetransversal = etr.id_enfoquetransversal
                    INNER JOIN enfoque_etnico eet 
                            ON di.id_enfoqueetnico = eet.id_enfoqueetnico
                WHERE di.nombre_completo LIKE  @textoBuscar  AND cu.numero_documento =  @numeroDocumentoABuscar
                ORDER BY di.nombre_completo ASC;", new { textoBuscar, numeroDocumentoABuscar });
        }

        public async Task<int> TieneRegistrosUsuarioID(string Nombre_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosUsuarios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE usuario_registra = @Nombre_usuario OR usuario_modifica = @Nombre_usuario;", new { Nombre_usuario });
            return await cuentaRegistrosUsuarios;
        }

        /* Validaciones ids de parámetros asociadas a otras tablas */

        /* valida id_genero genero */
        public async Task<int> TieneRegistrosGeneroID(int id_genero)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosGeneros = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_genero = @id_genero;", new { id_genero });

            return await cuentaRegistrosGeneros;
        }

        /* valida id_tipodocumento tipo_documento */
        public async Task<int> TieneRegistrosTipoDocumentoID(int id_tipodocumento)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosTiposDeDocumentos = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_tipodocumento = @id_tipodocumento;", new { id_tipodocumento });

            return await cuentaRegistrosTiposDeDocumentos;
        }

        /* valida id_etario etario */
        public async Task<int> TieneRegistrosEtarioID(int id_etario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEtarios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_etario = @id_etario;", new { id_etario });

            return await cuentaRegistrosEtarios;
        }

        /* valida id_tipodiscapacidad tipo_discapacidad */
        public async Task<int> TieneRegistrosTipoDiscapacidadID(int id_tipodiscapacidad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosTiposDeDiscapacidades = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_tipodiscapacidad = @id_tipodiscapacidad;", new { id_tipodiscapacidad });

            return await cuentaRegistrosTiposDeDiscapacidades;
        }

        /* valida id_certificado certificado_discapacidad */
        public async Task<int> TieneRegistrosCertificadoDiscapacidadID(int id_certificado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosCertificadosDiscapacidad = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_certificado = @id_certificado;", new { id_certificado });

            return await cuentaRegistrosCertificadosDiscapacidad;
        }

        /* valida id_escolaridad escolaridad */
        public async Task<int> TieneRegistrosEscolaridadID(int id_escolaridad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEscolaridades = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_escolaridad = @id_escolaridad;", new { id_escolaridad });

            return await cuentaRegistrosEscolaridades;
        }

        /* valida id_actividad actividad */
        public async Task<int> TieneRegistrosActividadID(int id_actividad)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosActividades = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_actividad = @id_actividad;", new { id_actividad });

            return await cuentaRegistrosActividades;
        }

        /* valida id_zona zona */
        public async Task<int> TieneRegistrosZonaID(int id_zona)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosZonas = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_zona = @id_zona;", new { id_zona });

            return await cuentaRegistrosZonas;
        }

        /* valida id_comuna comuna */
        public async Task<int> TieneRegistrosComunaID(int id_comuna)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosComunas = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_comuna = @id_comuna;", new { id_comuna });

            return await cuentaRegistrosComunas;
        }

        /* valida id_barrio barrio */
        public async Task<int> TieneRegistrosBarrioID(int id_barrio)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosBarrios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_barrio = @id_barrio;", new { id_barrio });

            return await cuentaRegistrosBarrios;
        }

        /* valida id_vereda vereda */
        public async Task<int> TieneRegistrosVeredaID(int id_vereda)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosVeredas = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_vereda = @id_vereda;", new { id_vereda });

            return await cuentaRegistrosVeredas;
        }

        /* valida id_eps eps */
        public async Task<int> TieneRegistrosEpsID(int id_eps)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEps = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_eps = @id_eps;", new { id_eps });

            return await cuentaRegistrosEps;
        }

        /* valida id_regimen regimen */
        public async Task<int> TieneRegistrosRegimenID(int id_regimen)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosRegimen = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_regimen = @id_regimen;", new { id_regimen });

            return await cuentaRegistrosRegimen;
        }

        /* valida id_enfoquetransversal enfoque_transversal */
        public async Task<int> TieneRegistrosEnfoqueTransversalID(int id_enfoquetransversal)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEnfoquesTransversales = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_enfoquetransversal = @id_enfoquetransversal;", new { id_enfoquetransversal });

            return await cuentaRegistrosEnfoquesTransversales;
        }

        /* valida id_enfoqueetnico enfoque_etnico */
        public async Task<int> TieneRegistrosEnfoqueEtnicoID(int id_enfoqueetnico)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosEnfoquesEtnicos = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from discapacitado 
                WHERE id_enfoqueetnico = @id_enfoqueetnico;", new { id_enfoqueetnico });

            return await cuentaRegistrosEnfoquesEtnicos;
        }

    }
}
