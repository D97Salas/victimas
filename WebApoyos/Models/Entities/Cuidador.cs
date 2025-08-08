using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Cuidador
    {
        public int Id_cuidador { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Primer Nombre*")]
        public string Primer_nombre { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Segundo Nombre")]
        public string Segundo_nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [TextoEnMayusculas]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Primer Apellido*")]
        public string Primer_apellido { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 120, MinimumLength = 3, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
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
        [DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha Nacimiento")]
        public DateTime? Fecha_nacimiento { get; set; }

        [StringLength(maximumLength: 10, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "No. Celular")]
        public string Numero_celular { get; set; }

        [StringLength(maximumLength: 10, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "No. Fijo")]
        public string Numero_fijo { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 512, MinimumLength = 7, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [EmailAddress(ErrorMessage = "El campo debe contener un correo electrónico válido!")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Actividad*")]
        public int Id_actividad { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Enfoque Transversal*")]
        public int Id_enfoquetransversal { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Enfoque Étnico*")]
        public int Id_enfoqueetnico { get; set; }

        [Display(Name = "Usuario Registra")]
        public string Usuario_registra { get; set; }

        [Display(Name = "Fecha Registro")]

        public DateTime Fecha_registro { get; set; }

        [Display(Name = "Usuario Modifica")]
        public string Usuario_modifica { get; set; }

        [Display(Name = "Fecha Modifica")]
        public DateTime Fecha_modifica { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        /* Campos adicionales de la relaciones */
        [Display(Name = "Tipo Dcto")]
        public string Abreviatura_tpdocumento { get; set; }

        [Display(Name = "Nombre Tipo Dcto")]
        public string Nombre_tpdocumento { get; set; }

        [Display(Name = "Actividad")]
        public string Actividad { get; set; }

        [Display(Name = "Enfoque Transversal")]
        public string Enfoque_transversal { get; set; }

        [Display(Name = "Enfoque Étnico")]
        public string Enfoque_etnico { get; set; }
    }
}
