using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class BarriosController : Controller
    {
        private readonly IRepositorioBarrios repositorioBarrios;
        private readonly IRepositorioComunas repositorioComunas;
        private readonly IRepositorioDiscapacitados repositorioDiscapacitados;

        public BarriosController(IRepositorioBarrios repositorioBarrios,
            IRepositorioComunas repositorioComunas,
            IRepositorioDiscapacitados repositorioDiscapacitados)
        {
            this.repositorioBarrios = repositorioBarrios;
            this.repositorioComunas = repositorioComunas;
            this.repositorioDiscapacitados = repositorioDiscapacitados;
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel, string searchString = null)
        {
            var listaBarrios = new List<Barrio>();

            if (String.IsNullOrEmpty(searchString))
            {
                listaBarrios = (List<Barrio>)await repositorioBarrios.Obtener(paginacionViewModel);
            }
            else
            {
                string barrioABuscar = "";

                try
                {
                    //  Block of code to try
                    if (searchString is not null)
                    {
                        barrioABuscar = searchString;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");


                    var totalBarrios2 = await repositorioBarrios.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Barrio>
                    {
                        Elementos = listaBarrios,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalBarrios2,
                        BaseURL = "/Barrios/Index"
                    };

                    return View(respuestaVM2);
                }

                listaBarrios = (List<Barrio>)await repositorioBarrios.ObtenerPorBarrio(barrioABuscar);

                var listaBarriosCoincidencia = new List<Barrio>();
                listaBarriosCoincidencia = listaBarrios.Where(la => la.Descripcion.Contains(barrioABuscar)).ToList();
            }

            var totalBarrios = await repositorioBarrios.Contar();
            var respuestaVM = new PaginacionRespuesta<Barrio>
            {
                Elementos = listaBarrios,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalBarrios,
                BaseURL = "/Barrios/Index"
            };

            ViewData["CurrentFilter"] = searchString;

            return View(respuestaVM);
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Crear(Barrio barrio)
        {
            barrio.Activo = true;

            if (!ModelState.IsValid)
            {
                return View(barrio);
            }

            var yaExisteBarrio = await repositorioBarrios.Existe(barrio.Descripcion);

            if (yaExisteBarrio)
            {
                ModelState.AddModelError(nameof(barrio.Descripcion), $"El barrio: {barrio.Descripcion} ya existe.");
                return View(barrio);
            }

            await repositorioBarrios.Crear(barrio);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Editar(int id)
        {
            var barrio = await repositorioBarrios.ObtenerPorId(id);

            if (barrio is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(barrio);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Editar(Barrio barrio)
        {

            var barrioEditar = await repositorioBarrios.ObtenerPorId(barrio.Id_barrio);

            if (barrioEditar is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var yaExisteBarrio = await repositorioBarrios.Existe(barrio.Descripcion);


            if (yaExisteBarrio)
            {
                ModelState.AddModelError(nameof(barrio.Descripcion), $"El barrio: {barrio.Descripcion} ya existe.");
                return View(barrio);
            }

            await repositorioBarrios.Actualizar(barrio);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var barrio = await repositorioBarrios.ObtenerPorId(id);

            if (barrio is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(barrio);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> InactivarBarrio(Barrio barrio)
        {

            if (barrio is null)
            {
                return RedirectToAction("NoEncontrado", "Home");

            }

            await repositorioBarrios.Inactivar(barrio);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var barrio = await repositorioBarrios.ObtenerPorId(id);

            if (barrio is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(barrio);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarBarrio(Barrio barrio)
        {
            var barrioBorrar = await repositorioBarrios.ObtenerPorId(barrio.Id_barrio);

            if (barrioBorrar is null)
            {
                return RedirectToAction("No encontrado", "Home");
            }

            if (barrioBorrar.Id_barrio == 1)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro... verifique!");
                return View("Borrar", barrioBorrar);
            }

            var cuentaRegistrosBarrioDiscapacitado = await repositorioDiscapacitados.TieneRegistrosBarrioID(
                barrio.Id_barrio);

            if (cuentaRegistrosBarrioDiscapacitado > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron registros asociados... verifique!");
                return View("Borrar", barrioBorrar);
            }

            await repositorioBarrios.Borrar(barrio);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Detalles(int id)
        {
            var barrio = await repositorioBarrios.ObtenerPorId(id);

            if (barrio is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(barrio);
        }
    }
}
