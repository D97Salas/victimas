using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Usuario
    {
        public int Id_usuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Primer Nombre*")]
        public string Primer_nombre { get; set; }

        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Segundo Nombre")]
        public string Segundo_nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Primer Apellido*")]
        public string Primer_apellido { get; set; }

        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Segundo Apellido")]
        public string Segundo_apellido { get; set; }

        [Display(Name = "Nombre Completo")]
        public string Nombre_completo { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Tipo Documento*")]
        public int Id_tipodocumento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 25, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Número Documento*")]
        public string Numero_documento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 25, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "No. Celular*")]
        public string Numero_celular { get; set; }

        [StringLength(maximumLength: 25, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "No. Fijo")]
        public string Numero_fijo { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 512, MinimumLength = 7, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [EmailAddress(ErrorMessage = "El campo debe contener un correo electrónico válido!")]
        [TextoEnMayusculas]
        [Display(Name = "Correo*")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Rol*")]
        public int Id_rol { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 255, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [TextoEnMayusculas]
        [Display(Name = "Usuario*")]
        public string Nombre_usuario { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 255, MinimumLength = 8, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña*")]
        public string Contrasenia { get; set; }

        public string Usuario_registra { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Usuario_modifica { get; set; }
        public DateTime Fecha_modifica { get; set; }
        public bool Activo { get; set; } = true;
        public bool Bloqueado { get; set; } = false;

        /* Campos adicionales de la relaciones */
        [Display(Name = "Tipo Dcto")]
        public string Abreviatura_tpdocumento { get; set; }

        [Display(Name = "Nombre Tipo Dcto")]
        public string Nombre_tpdocumento { get; set; }

        [Display(Name = "Rol Usuario")]
        public string Rol_usuario { get; set; }

    }
}
