using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IRepositorioTiposdeDocumentos
    {
        Task<IEnumerable<Tipo_Documento>> ObtenerTiposdeDocumentos();
        Task<Tipo_Documento> ObtenerPorId(int Id_Tipodocumento);
    }
    public class RepositorioTiposdeDocumentos : IRepositorioTiposdeDocumentos
    {
        private readonly string connectionString;

        public RepositorioTiposdeDocumentos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Tipo_Documento>> ObtenerTiposdeDocumentos()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Tipo_Documento>(@$"SELECT id_tipodocumento, 
                                                  descripcion_corta, descripcion, activo FROM tipo_documento;");
        }

        public async Task<Tipo_Documento> ObtenerPorId(int Id_Tipodocumento)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Tipo_Documento>(
                                        @"SELECT id_tipodocumento, descripcion_corta, descripcion, activo 
                                        FROM tipo_documento 
                                        WHERE id_tipodocumento = @Id_Tipodocumento;",
                                        new { Id_Tipodocumento });
        }

    }
}
