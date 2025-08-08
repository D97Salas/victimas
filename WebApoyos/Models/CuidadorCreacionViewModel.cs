using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models.Entities;

namespace WebApoyos.Models
{
    public class CuidadorCreacionViewModel : Cuidador
    {
        public IEnumerable<SelectListItem> TiposDocumentos { get; set; }
        public IEnumerable<SelectListItem> Actividades { get; set; }
        public IEnumerable<SelectListItem> EnfoquesTransversales { get; set; }
        public IEnumerable<SelectListItem> EnfoquesEtnicos { get; set; }

    }
}
