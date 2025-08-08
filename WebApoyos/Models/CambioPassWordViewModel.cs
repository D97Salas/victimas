using System.ComponentModel.DataAnnotations;

namespace WebApoyos.Models
{
    public class CambioPassWordViewModel
    {
        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 255, MinimumLength = 8, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña Actual*")]
        public string ContraseniaActual { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 255, MinimumLength = 8, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva Contraseña*")]
        public string ContraseniaNueva { get; set; }

        [StringLength(maximumLength: 255, MinimumLength = 8, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmación de Contraseña")]
        [Compare("ContraseniaNueva", ErrorMessage = "La contraseña nueva y su confirmación no coinciden... revise!")]
        public string ContraseniaNuevaValidacion { get; set; }

    }
}
