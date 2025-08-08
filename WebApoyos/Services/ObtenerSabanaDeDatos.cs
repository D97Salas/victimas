using Dapper;
using WebApoyos.Models.Entities;

namespace WebApoyos.Services
{
    public interface IObtenerSabanaDeDatos
    {
        Task<IEnumerable<Sabana_Datos>> Obtener();
    }
    public class ObtenerSabanaDeDatos : IObtenerSabanaDeDatos
    {
        private readonly string connectionString;

        public ObtenerSabanaDeDatos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Sabana_Datos>> Obtener()
        {
            using var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            return await connection.QueryAsync<Sabana_Datos>(@$"SELECT 
                    id_solicitud, fecha_solicitud, nombre_discapacitado, genero_discapacitado, 
                    tipo_documento_dis, numero_documento, fecha_nacimiento_disc, edad_discapacitado, 
                    etario_discapacitado, tipo_discapacidad_dis, diagnostico, certificado, 
                    producto_apoyo, escolaridad, actividad, direccion, zona, barrio, comuna, vereda, 
                    cel_discapacitado, fijo_discapacitado, eps, regimen, cat_sisben, enfoque_transversal_dis, 
                    enfoque_etnico_dis, nombre_cuidador, tipo_documento_cu, numero_documento_cu, parentesco, 
                    cel_cuidador, fijo_cuidador, enfoque_transversal_cu, enfoque_etnico_cu, edad_cuidador, 
                    usuario_registra, fecha_registro, usuario_modifica, fecha_modifica, activo, observaciones         
                FROM sabana_datos;");

        }
    }
}
