using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{

    public interface IRepositorioCertificadosdeDiscapacidad
    {
        Task<IEnumerable<Certificado_Discapacidad>> ObtenerCertificados();
        Task<Certificado_Discapacidad> ObtenerPorId(int Id_Certificado);
    }

    public class RepositorioCertificadosdeDiscapacidad : IRepositorioCertificadosdeDiscapacidad
    {

        private readonly string connectionString;

        public RepositorioCertificadosdeDiscapacidad(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Certificado_Discapacidad>> ObtenerCertificados()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Certificado_Discapacidad>(@$"SELECT id_certificado, 
                                                       descripcion, activo FROM certificado_discapacidad;");
        }

        public async Task<Certificado_Discapacidad> ObtenerPorId(int Id_Certificado)
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Certificado_Discapacidad>(
                                        @"SELECT id_certificado, descripcion, activo 
                                        FROM certificado_discapacidad 
                                        WHERE id_certificado = @Id_Certificado;",
                                        new { Id_Certificado });
        }

    }
}
