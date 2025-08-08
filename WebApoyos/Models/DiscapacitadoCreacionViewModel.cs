using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models.Entities;


namespace WebApoyos.Models
{
    public class DiscapacitadoCreacionViewModel : Discapacitado
    {
        public IEnumerable<SelectListItem> Generos { get; set; }
        public IEnumerable<SelectListItem> TiposDocumentos { get; set; }
        public IEnumerable<SelectListItem> Etarios { get; set; }
        public IEnumerable<SelectListItem> TiposDiscapacidad { get; set; }
        public IEnumerable<SelectListItem> Certificados { get; set; }
        public IEnumerable<SelectListItem> Escolaridades { get; set; }
        public IEnumerable<SelectListItem> Actividades { get; set; }
        public IEnumerable<SelectListItem> Zonas { get; set; }
        public IEnumerable<SelectListItem> Comunas { get; set; }
        public IEnumerable<SelectListItem> Barrios { get; set; }
        public IEnumerable<SelectListItem> Veredas { get; set; }
        public IEnumerable<SelectListItem> Epss { get; set; }
        public IEnumerable<SelectListItem> Regimenes { get; set; }
        public IEnumerable<SelectListItem> Sisbens { get; set; }
        public IEnumerable<SelectListItem> EnfoquesTransversales { get; set; }
        public IEnumerable<SelectListItem> EnfoquesEtnicos { get; set; }
    }
}
