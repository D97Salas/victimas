namespace WebApoyos.Models.Entities
{
    public class Solicitud_Log
    {
        public long Id_solicitud_log { get; set; }
        public string Accion { get; set; }
        public int Id_solicitud { get; set; }
        public DateTime Fecha_solicitud { get; set; }
        public int Id_discapacitado { get; set; }
        public int Id_cuidador { get; set; }
        public int Id_parentesco { get; set; }
        public int Id_estadosolicitud { get; set; }
        public int Id_productoapoyo { get; set; }
        public string Usuario_registra { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Usuario_modifica { get; set; }
        public DateTime Fecha_modifica { get; set; }
        public string Nombre_Soporte { get; set; }
        public string Url_Soporte { get; set; }
        public string Observaciones { get; set; }
        public bool Activo { get; set; }
        public string Usuario_borra { get; set; }
        public DateTime Fecha_borrado { get; set; }
    }
}
