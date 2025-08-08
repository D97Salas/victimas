using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models.Entities;

namespace WebApoyos.Models
{
    public class BarrioCreacionViewModel: Barrio
    {
        public IEnumerable<SelectListItem> Comunas { get; set; }
    }
}
