using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models.Entities;

namespace WebApoyos.Models
{
    public class SolicitudCreacionViewModel : Solicitud
    {
        public IEnumerable<SelectListItem> Discapacitados { get; set; }
        public IEnumerable<SelectListItem> Cuidadores { get; set; }
        public IEnumerable<SelectListItem> Parentescos { get; set; }
        public IEnumerable<SelectListItem> EstadosSolicitud { get; set; }
        public IEnumerable<SelectListItem> ProductosApoyo { get; set; }
        public FileContentResult file { get; set; }
    }
}
