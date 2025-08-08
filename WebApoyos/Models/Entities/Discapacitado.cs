using System.ComponentModel.DataAnnotations;
using WebApoyos.Validaciones;

namespace WebApoyos.Models.Entities
{
    public class Discapacitado
    {
        public int Id_discapacitado { get; set; }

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
        [Display(Name = "Género*")]
        public int Id_genero { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Tipo Documento*")]
        public int Id_tipodocumento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [StringLength(maximumLength: 25, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Número Documento*")]
        public string Numero_documento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha Nacimiento")]
        public DateTime? Fecha_nacimiento { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Etario*")]
        public int Id_etario { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Tipo Discapacidad*")]
        public int Id_tipodiscapacidad { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 6000, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Diagnóstico")]
        public string Diagnostico { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Certificado*")]
        public int Id_certificado { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Escolaridad*")]
        public int Id_escolaridad { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Actividad*")]
        public int Id_actividad { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 512, MinimumLength = 7, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [EmailAddress(ErrorMessage = "El campo debe contener un correo electrónico válido!")]
        [Display(Name = "Correo")]
        public string Email { get; set; }

        [TextoEnMayusculas]
        [StringLength(maximumLength: 512, MinimumLength = 7, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Zona*")]
        public int Id_zona { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Comuna*")]
        public int Id_comuna { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Barrio*")]
        public int Id_barrio { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Vereda*")]
        public int Id_vereda { get; set; }

        [StringLength(maximumLength: 10, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "No. Celular")]
        public string Numero_celular { get; set; }

        [StringLength(maximumLength: 10, MinimumLength = 5, ErrorMessage = "La longitud del campo debe estar entre {2} y {1}")]
        [Display(Name = "No. Fijo")]
        public string Numero_fijo { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Eps*")]
        public int Id_eps { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Régimen*")]
        public int Id_regimen { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Sisben*")]
        public int Id_sisben { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Enfoque Transversal*")]
        public int Id_enfoquetransversal { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido!")]
        [Display(Name = "Enfoque Étnico*")]
        public int Id_enfoqueetnico { get; set; }

        public string Usuario_registra { get; set; }
        public DateTime Fecha_registro { get; set; }
        public string Usuario_modifica { get; set; }
        public DateTime Fecha_modifica { get; set; }
        public bool Activo { get; set; } = true;

        /* Campos adicionales de la relaciones */

        [Display(Name = "Género")]
        public string Genero_desc { get; set; }

        [Display(Name = "Tipo Dcto")]
        public string Tpdoc_desc_corta { get; set; }

        [Display(Name = "Nom.Tipo Dcto")]
        public string Tpdoc_descripcion { get; set; }

        [Display(Name = "Etario")]
        public string Etario_desc { get; set; }

        [Display(Name = "Tipo Discapacidad")]
        public string Tpdisc_desc { get; set; }

        [Display(Name = "Certificado")]
        public string Certificado_desc { get; set; }

        [Display(Name = "Escolaridad")]
        public string Escolaridad_desc { get; set; }

        [Display(Name = "Actividad")]
        public string Actividad_desc { get; set; }

        [Display(Name = "Zona")]
        public string Zona_desc { get; set; }

        [Display(Name = "Comuna")]
        public string Comuna_desc { get; set; }

        [Display(Name = "Barrio")]
        public string Barrio_desc { get; set; }

        [Display(Name = "Vereda")]
        public string Vereda_desc { get; set; }

        [Display(Name = "Eps")]
        public string Eps_desc { get; set; }

        [Display(Name = "Régimen")]
        public string Regimen_desc { get; set; }

        [Display(Name = "Cat. Sisben")]
        public string Sisben_desc { get; set; }

        [Display(Name = "Enfoque Transversal")]
        public string Enfoquetransversal_desc { get; set; }

        [Display(Name = "Enfoque Étnico")]
        public string Enfoqueetnico_desc { get; set; }

    }
}
