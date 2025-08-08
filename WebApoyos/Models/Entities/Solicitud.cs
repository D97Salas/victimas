using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Solicitud
    {
        public int Id_solicitud { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha Solicitud*")]
        public DateTime Fecha_solicitud { get; set; } = DateTime.Now.Date;

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Persona Apoyo*")]
        public int Id_discapacitado { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Cuidador*")]
        public int Id_cuidador { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Parentesco*")]
        public int Id_parentesco { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Estado Solicitud*")]
        public int Id_estadosolicitud { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Producto Apoyo*")]
        public int Id_productoapoyo { get; set; }

        public string Usuario_registra { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Usuario_modifica { get; set; }
        public DateTime Fecha_modifica { get; set; }

        [Display(Name = "Archivo Soporte")]
        public string Nombre_Soporte { get; set; }
        public string Url_Soporte { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 6000, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Observaciones")]
        public string Observaciones { get; set; }

        public bool Activo { get; set; } = true;

        /* Campos adicionales de las relaciones */
        [Display(Name = "Persona Apoyo")]
        public string NombreDiscapacitado { get; set; }

        [Display(Name = "Documento Persona Apoyo")]
        public string NumeroDocDiscapacitado { get; set; }

        [Display(Name = "Cuidador")]
        public string NombreCuidador { get; set; }

        [Display(Name = "Documento Cuidador")]
        public string NumeroDocCuidador { get; set; }

        [Display(Name = "Parentesco")]
        public string Parentesco { get; set; }

        [Display(Name = "Estado")]
        public string EstadoSolicitud { get; set; }

        [Display(Name = "Producto Apoyo")]
        public string ProductoApoyo { get; set; }

        /* Campos para consultas */

        //[Display(Name = "Buscar P.Apoyo")]
        //public string BuscarPersonaApoyo { get; set; }

        //[Display(Name = "Buscar Cuidador")]
        //public string BuscarCuidador { get; set; }
    }
}
