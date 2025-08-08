using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Tipo_Documento
    {
        public int Id_Tipodocumento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 15, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Abreviatura")]
        public string Descripcion_Corta { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 255, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Tipo Documento")]
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;
    }
}
