using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Certificado_Discapacidad

    {
        public int Id_Certificado { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 255, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Nombre Certificado*")]
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
