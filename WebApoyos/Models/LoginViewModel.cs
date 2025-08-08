using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Se requiere un NOMBRE de usuario válido!")]
        [StringLength(maximumLength: 52, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Nombre Usuario*")]
        public string Nombre_usuario { get; set; }

        [Required(ErrorMessage = "Se requiere una CONTRASEÑA de Usuario válida!")]
        [StringLength(maximumLength: 25, MinimumLength = 8, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña*")]
        public string Contrasenia { get; set; }

        [Display(Name = "Recuérdame")]
        public bool Recuerdame { get; set; }
    }
}
