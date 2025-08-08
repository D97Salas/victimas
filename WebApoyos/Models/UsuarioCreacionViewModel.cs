using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models.Entities;

namespace WebApoyos.Models
{
    public class UsuarioCreacionViewModel : Usuario
    {
        public IEnumerable<SelectListItem> TiposDocumentos { get; set; }
        public IEnumerable<SelectListItem> Roles { get; set; }
        public bool DeseaCambioPassword { get; set; }
    }
}
