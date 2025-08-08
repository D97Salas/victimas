namespace WebApoyos.Models.Entities
{
    public class Cuidador_Log
    {

        public long Id_Cuidador_Log { get; set; }
        public string Accion { get; set; }
        public int Id_Cuidador { get; set; }
        public string Primer_nombre { get; set; }
        public string Segundo_nombre { get; set; }
        public string Primer_apellido { get; set; }
        public string Segundo_apellido { get; set; }
        public string Nombre_completo { get; set; }
        public int Id_tipodocumento { get; set; }
        public string Numero_documento { get; set; }
        public DateTime Fecha_nacimiento { get; set; }
        public string Numero_celular { get; set; }
        public string Numero_fijo { get; set; }
        public string Email { get; set; }
        public int Id_actividad { get; set; }
        public int Id_enfoquetransversal { get; set; }
        public int Id_enfoqueetnico { get; set; }
        public string Usuario_registra { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Usuario_modifica { get; set; }
        public DateTime Fecha_modifica { get; set; }
        public bool Activo { get; set; }
        public string Usuario_borra { get; set; }
        public DateTime Fecha_borrado { get; set; }
    }
}
