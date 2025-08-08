namespace WebApoyos.Models.Entities
{
    public class Usuario_Sesion
    {
        public int Id_Usuariosesion { get; set; }
        public int Id_usuario { get; set; }
        public string Nombre_Usuario { get; set; }
        public DateTime Fecha_Iniciosesion { get; set; }
        public DateTime? Fecha_Finsesion { get; set; }
        public bool Sesion_Valida { get; set; } = true;
        public bool Activo { get; set; } = true;
    }
}
