namespace WebApoyos.Models.Entities
{
    public class Discapacitado_Log
    {
        public long Id_discapacitado_log { get; set; }
        public string Accion { get; set; }
        public int Id_discapacitado { get; set; }
        public string Primer_nombre { get; set; }
        public string Segundo_nombre { get; set; }
        public string Primer_apellido { get; set; }
        public string Segundo_apellido { get; set; }
        public string Nombre_completo { get; set; }
        public int Id_genero { get; set; }
        public int Id_tipodocumento { get; set; }
        public string Numero_documento { get; set; }
        public DateTime Fecha_nacimiento { get; set; }
        public int Id_etario { get; set; }
        public int Id_tipodiscapacidad { get; set; }
        public string Diagnostico { get; set; }
        public int Id_certificado { get; set; }
        public int Id_escolaridad { get; set; }
        public int Id_actividad { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public int Id_zona { get; set; }
        public int Id_comuna { get; set; }
        public int Id_barrio { get; set; }
        public int Id_vereda { get; set; }
        public string Numero_celular { get; set; }
        public string Numero_fijo { get; set; }
        public int Id_eps { get; set; }
        public int Id_regimen { get; set; }
        public int Id_sisben { get; set; }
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
