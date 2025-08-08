using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Barrio
    {
        public int Id_barrio { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Comuna*")]
        public int Id_Comuna { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 255, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Barrio*")]
        public string Descripcion { get; set; }
        public bool Activo { get; set; } = true;

        /* Campos adicionales de la relaciones */
        [Display(Name = "Comuna")]
        public string Comuna { get; set; }
    }
}
