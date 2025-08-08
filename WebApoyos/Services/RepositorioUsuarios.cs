using Dapper;
using System.Security.Claims;
using WebApoyos.Models;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioUsuarios
    {
        //Task ActualizarPassUsuario(Usuario usuario);
        Task Actualizar(Usuario usuario);
        Task Borrar(Usuario usuario);
        Task<Usuario> BuscarUsuarioPorEmail(string Email);
        Task<Usuario> BuscarUsuarioPorNombreUsuario(string Nombre_usuario);
        Task<int> Contar();
        Task<int> Crear(Usuario usuario);
        //Task<bool> Existe(string Numero_documento);
        Task<bool> ExisteEmail(Usuario usuario);
        Task<bool> ExisteNombreUsuario(Usuario usuario);
        Task<bool> ExisteNumeroDocumento(Usuario usuario);
        Task Inactivar(Usuario usuario);
        Task<IEnumerable<Usuario>> Obtener();
        Task<IEnumerable<Usuario>> Obtener(PaginacionViewModel paginacion);
        Task<Usuario> ObtenerPorIdEditar(int Id_usuario);
        Task<IEnumerable<Usuario>> ObtenerPorNombreOApellidoYPorNumeroDocumentoUsuario(string nombreOApellidoABuscar, string numeroDocumentoABuscar);
        Task<IEnumerable<Usuario>> ObtenerPorNombresOApellidosUsuario(PaginacionViewModel paginacion, string nombreOApellidoABuscar);
        Task<IEnumerable<Usuario>> ObtenerPorNumeroDocumentoUsuario(string numeroDocumentoABuscar);

        //validar si se cambia...
        string ObtenerUsuarioId();
        Task<Usuario> ObtenerUsuarioId(int id_usuario);
        Task<int> TieneRegistrosUsuarioID(string Nombre_usuario);
    }
    public class RepositorioUsuarios : IRepositorioUsuarios
    {
        private readonly string connectionString;

        private readonly HttpContext httpContext;

        public RepositorioUsuarios(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            httpContext = httpContextAccessor.HttpContext;
        }

        public async Task<int> Crear(Usuario usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@"
                    INSERT INTO usuario ( 
		                primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, nombre_completo, 
                        id_tipodocumento, numero_documento, numero_celular, numero_fijo, email, id_rol,
                        nombre_usuario, contrasenia, usuario_registra, fecha_registro, usuario_modifica,
		                fecha_modifica, activo, bloqueado ) 
                    VALUES (
		                @Primer_nombre, @Segundo_nombre, @Primer_apellido, @Segundo_apellido, @Nombre_completo,
                        @Id_tipodocumento, @Numero_documento, @Numero_celular, @Numero_fijo, @Email, @Id_rol,
                        @Nombre_usuario, @Contrasenia, @Usuario_registra, @Fecha_registro, @Usuario_modifica,
                        @Fecha_modifica, @Activo, @Bloqueado );
                    SELECT LAST_INSERT_ID();", usuario);
            return id;
        }

        public async Task Actualizar(Usuario usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE usuario 
	            SET primer_nombre = @Primer_nombre, segundo_nombre = @Segundo_nombre, primer_apellido = @Primer_apellido, 
	            	segundo_apellido = @Segundo_apellido, nombre_completo = @Nombre_completo, id_tipodocumento = @Id_tipodocumento, 
	            	numero_documento = @Numero_documento, numero_celular = @Numero_celular, numero_fijo = @Numero_fijo, 
	            	email = @Email, id_rol = @Id_rol, nombre_usuario = @Nombre_usuario, contrasenia = @Contrasenia,
	            	usuario_modifica = @Usuario_modifica, fecha_modifica = @Fecha_modifica
	            WHERE id_usuario = @Id_usuario;", usuario);
        }

        public async Task Borrar(Usuario usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            await connection.ExecuteAsync(@"DELETE FROM usuario 
                                    WHERE id_usuario = @Id_usuario;",
                                    new { usuario.Id_usuario });
        }

        public async Task<Usuario> ObtenerPorIdEditar(int Id_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<Usuario>(@$"
                SELECT 
                    id_usuario, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido,
                	nombre_completo, id_tipodocumento, numero_documento, numero_celular, numero_fijo,
                	email, id_rol, nombre_usuario, CONVERT(contrasenia USING utf8) as contrasenia, usuario_registra,
                	fecha_registro, usuario_modifica, fecha_modifica, activo, bloqueado
                FROM usuario
                WHERE id_usuario =  @Id_usuario;", new { Id_usuario });
        }

        public async Task<Usuario> BuscarUsuarioPorEmail(string Email)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QuerySingleOrDefaultAsync<Usuario>(@"
                    SELECT id_usuario, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, 
                        nombre_completo, id_tipodocumento, numero_documento, numero_celular, numero_fijo, email, 
                        id_rol, nombre_usuario, usuario_registra, fecha_registro, usuario_modifica,
		                fecha_modifica, activo, bloqueado 
                    FROM usuario WHERE email = @Email", new { Email });
        }

        public async Task<Usuario> BuscarUsuarioPorNombreUsuario(string Nombre_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QuerySingleOrDefaultAsync<Usuario>(@"
                    SELECT id_usuario, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido, 
                        nombre_completo, id_tipodocumento, numero_documento, numero_celular, numero_fijo, email, 
                        id_rol, nombre_usuario, CONVERT(contrasenia USING utf8) as contrasenia, usuario_registra, 
                        fecha_registro, usuario_modifica, fecha_modifica, activo, bloqueado
                    FROM usuario WHERE nombre_usuario = @Nombre_usuario", new { Nombre_usuario });
        }

        public async Task<bool> ExisteNumeroDocumento(Usuario usuario)
        {
            bool existe = false;

            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var existeNumeroDocumento = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT 1 FROM usuario 
                WHERE id_usuario != @Id_usuario
                AND numero_documento = @Numero_documento;", usuario);

            if (existeNumeroDocumento == 1)
            {
                existe = true;
            }

            return existe;
        }

        public async Task<bool> ExisteEmail(Usuario usuario)
        {
            bool existe = false;

            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var existeEmail = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT 1 FROM usuario 
                WHERE  id_usuario != @Id_usuario
                AND email = @Email;", usuario);

            if (existeEmail == 1)
            {
                existe = true;
            }

            return existe;
        }

        public async Task<bool> ExisteNombreUsuario(Usuario usuario)
        {
            bool existe = false;

            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            var existeNombreUsuario = await connection.QueryFirstOrDefaultAsync<int>(@"
                SELECT 1 FROM usuario 
                WHERE id_usuario != @Id_usuario
                AND nombre_usuario = @Nombre_usuario;", usuario);

            if (existeNombreUsuario == 1)
            {
                existe = true;
            }

            return existe;
        }

        public async Task<int> Contar()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.ExecuteScalarAsync<int>("select count(*) from usuario;");
        }

        public async Task<IEnumerable<Usuario>> Obtener()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Usuario>(@$"
                SELECT 
                    id_usuario, primer_nombre, segundo_nombre, primer_apellido, segundo_apellido,
                    nombre_completo, id_tipodocumento, numero_documento, numero_celular, numero_fijo,
                    email, id_rol, nombre_usuario, usuario_registra, fecha_registro,
                    usuario_modifica, fecha_modifica, activo, bloqueado
                FROM usuario
                ORDER BY nombre_completo ASC;");
        }

        public async Task<IEnumerable<Usuario>> Obtener(PaginacionViewModel paginacion)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Usuario>(@$"
                    SELECT 
                        us.id_usuario, us.primer_nombre, us.segundo_nombre, us.primer_apellido, us.segundo_apellido, 
                        us.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                        us.numero_documento, us.numero_celular, us.numero_fijo, us.email, rl.descripcion as rol_usuario,
                        us.nombre_usuario, us.usuario_registra, us.fecha_registro, us.usuario_modifica, 
                        us.fecha_modifica, us.activo, bloqueado
                    FROM usuario us
                    INNER JOIN tipo_documento td 
                        ON us.id_tipodocumento = td.id_tipodocumento
                    INNER JOIN rol rl 
                        ON us.id_rol = rl.id_rol
                    ORDER BY us.id_usuario ASC
                    limit {paginacion.RecordsPorPagina}
                    offset {paginacion.RecordsASaltar};");
        }

        public async Task<IEnumerable<Usuario>> ObtenerPorNombresOApellidosUsuario(PaginacionViewModel paginacion, string nombreOApellidoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Usuario>(@$"
                SELECT 
                    us.id_usuario, us.primer_nombre, us.segundo_nombre, us.primer_apellido, us.segundo_apellido, 
                    us.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    us.numero_documento, us.numero_celular, us.numero_fijo, us.email, rl.descripcion as rol_usuario,
                    us.nombre_usuario, us.usuario_registra, us.fecha_registro, us.usuario_modifica, 
                    us.fecha_modifica, us.activo, us.bloqueado
                FROM usuario us
                INNER JOIN tipo_documento td 
                    ON us.id_tipodocumento = td.id_tipodocumento
                INNER JOIN rol rl 
                    ON us.id_rol = rl.id_rol
                WHERE us.nombre_completo LIKE  @textoBuscar
                ORDER BY us.nombre_completo ASC
                limit {paginacion.RecordsPorPagina}
                offset {paginacion.RecordsASaltar};", new { textoBuscar });
        }

        public async Task<IEnumerable<Usuario>> ObtenerPorNumeroDocumentoUsuario(string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            //var textoBuscar = numeroDocumentoABuscar;
            return await connection.QueryAsync<Usuario>(@$"
                SELECT 
                    us.id_usuario, us.primer_nombre, us.segundo_nombre, us.primer_apellido, us.segundo_apellido, 
                    us.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    us.numero_documento, us.numero_celular, us.numero_fijo, us.email, rl.descripcion as rol_usuario,
                    us.nombre_usuario, us.usuario_registra, us.fecha_registro, us.usuario_modifica, 
                    us.fecha_modifica, us.activo, us.bloqueado
                FROM usuario us
                INNER JOIN tipo_documento td 
                    ON us.id_tipodocumento = td.id_tipodocumento
                INNER JOIN rol rl 
                    ON us.id_rol = rl.id_rol
                WHERE us.numero_documento =  @numeroDocumentoABuscar
                ORDER BY us.nombre_completo ASC;", new { numeroDocumentoABuscar });
        }

        public async Task<IEnumerable<Usuario>> ObtenerPorNombreOApellidoYPorNumeroDocumentoUsuario(string nombreOApellidoABuscar,
            string numeroDocumentoABuscar)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var textoBuscar = "%" + nombreOApellidoABuscar + "%";
            return await connection.QueryAsync<Usuario>(@$"
                SELECT 
                    us.id_usuario, us.primer_nombre, us.segundo_nombre, us.primer_apellido, us.segundo_apellido, 
                    us.nombre_completo, td.descripcion_corta as abreviatura_tpdocumento, td.descripcion as nombre_tpdocumento, 
                    us.numero_documento, us.numero_celular, us.numero_fijo, us.email, rl.descripcion as rol_usuario,
                    us.nombre_usuario, us.usuario_registra, us.fecha_registro, us.usuario_modifica, 
                    us.fecha_modifica, us.activo, us.bloqueado
                FROM usuario us
                INNER JOIN tipo_documento td 
                    ON us.id_tipodocumento = td.id_tipodocumento
                INNER JOIN rol rl 
                    ON us.id_rol = rl.id_rol
                WHERE us.nombre_completo LIKE  @textoBuscar  AND us.numero_documento =  @numeroDocumentoABuscar
                ORDER BY cu.nombre_completo ASC;", new { textoBuscar, numeroDocumentoABuscar });
        }

        public string ObtenerUsuarioId()
        {
            if (httpContext.User.Identity.IsAuthenticated)
            {
                string nombreUsuario = null;
                var nombreUsuarioClaim = httpContext.User
                    .Claims.Where(x => x.Type == ClaimTypes.Name).FirstOrDefault();

                nombreUsuario = nombreUsuarioClaim.Value.ToString();

                return nombreUsuario;
            }
            else
            {
                throw new ApplicationException("Usuario NO autenticado!");
            }
        }

        public async Task<Usuario> ObtenerUsuarioId(int id_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QuerySingleOrDefaultAsync<Usuario>(@$"
                SELECT 
	                us.id_usuario, us.primer_nombre, us.segundo_nombre, primer_apellido, us.segundo_apellido,
	                us.nombre_completo, us.id_tipodocumento, tpd.descripcion Nombre_tpdocumento, 
                    tpd.descripcion_corta Abreviatura_tpdocumento, us.numero_documento, us.numero_celular, 
                    us.numero_fijo, us.email,  us.id_rol,rl.descripcion Rol_usuario, us.nombre_usuario, 
                    CONVERT(contrasenia USING utf8) as contrasenia, us.usuario_registra, us.fecha_registro, 
                    us.usuario_modifica, us.fecha_modifica, us.activo, us.bloqueado
                FROM usuario us 
                    INNER JOIN tipo_documento tpd 
                        ON us.id_tipodocumento = tpd.id_tipodocumento
                    INNER JOIN rol rl
                        ON us.id_rol = rl.id_rol
                WHERE us.id_usuario = @id_usuario;", new { id_usuario });
        }

        public async Task<int> TieneRegistrosUsuarioID(string Nombre_usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            var cuentaRegistrosUsuarios = connection.ExecuteScalarAsync<int>(@"SELECT count(*) from usuario 
                WHERE usuario_registra = @Nombre_usuario OR usuario_modifica = @Nombre_usuario;", new { Nombre_usuario });
            return await cuentaRegistrosUsuarios;
        }

        public async Task Inactivar(Usuario usuario)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);

            if (usuario.Activo == true)
            {
                usuario.Activo = false;
            }
            else
            {
                usuario.Activo = true;
            }

            await connection.ExecuteAsync(@"UPDATE usuario 
                                    SET activo = @Activo where id_usuario = @Id_usuario;", usuario);
        }
    }
}
