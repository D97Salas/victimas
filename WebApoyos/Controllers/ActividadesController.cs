using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class ActividadesController : Controller
    {
        private readonly IRepositorioActividades repositorioActividades;
        private readonly IRepositorioCuidadores repositorioCuidadores;
        private readonly IRepositorioDiscapacitados repositorioDiscapacitados;

        public ActividadesController(IRepositorioActividades repositorioActividades,
            IRepositorioCuidadores repositorioCuidadores,
            IRepositorioDiscapacitados repositorioDiscapacitados)
        {
            this.repositorioActividades = repositorioActividades;
            this.repositorioCuidadores = repositorioCuidadores;
            this.repositorioDiscapacitados = repositorioDiscapacitados;
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel, string searchString = null)
        {
            var listaActividades = new List<Actividad>();

            if (String.IsNullOrEmpty(searchString))
            {
                listaActividades = (List<Actividad>)await repositorioActividades.Obtener(paginacionViewModel);
            }
            else
            {
                string actividadABuscar = "";

                try
                {
                    //  Block of code to try
                    if (searchString is not null)
                    {
                        actividadABuscar = searchString;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");


                    var totalActividades2 = await repositorioActividades.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Actividad>
                    {
                        Elementos = listaActividades,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalActividades2,
                        BaseURL = "/Actividades/Index"
                    };

                    return View(respuestaVM2);
                }

                listaActividades = (List<Actividad>)await repositorioActividades.ObtenerPorActividad(actividadABuscar);

                var listaActividadesCoincidencia = new List<Actividad>();
                listaActividadesCoincidencia = listaActividades.Where(la => la.Descripcion.Contains(actividadABuscar)).ToList();
            }

            var totalActividades = await repositorioActividades.Contar();
            var respuestaVM = new PaginacionRespuesta<Actividad>
            {
                Elementos = listaActividades,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalActividades,
                BaseURL = "/Actividades/Index"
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
        public async Task<IActionResult> Crear(Actividad actividad)
        {
            actividad.Activo = true;

            if (!ModelState.IsValid)
            {
                return View(actividad);
            }

            var yaExisteActividad = await repositorioActividades.Existe(actividad.Descripcion);

            if (yaExisteActividad)
            {
                ModelState.AddModelError(nameof(actividad.Descripcion), $"La actividad: {actividad.Descripcion} ya existe.");
                return View(actividad);
            }

            await repositorioActividades.Crear(actividad);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Editar(int id)
        {
            var actividad = await repositorioActividades.ObtenerPorId(id);

            if (actividad is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(actividad);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Editar(Actividad actividad)
        {

            var actividadEditar = await repositorioActividades.ObtenerPorId(actividad.Id_Actividad);

            if (actividadEditar is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var yaExisteActividad = await repositorioActividades.Existe(actividad.Descripcion);


            if (yaExisteActividad)
            {
                ModelState.AddModelError(nameof(actividad.Descripcion), $"La actividad: {actividad.Descripcion} ya existe.");
                return View(actividad);
            }

            await repositorioActividades.Actualizar(actividad);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var actividad = await repositorioActividades.ObtenerPorId(id);

            if (actividad is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(actividad);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> InactivarActividad(Actividad actividad)
        {

            if (actividad is null)
            {
                return RedirectToAction("NoEncontrado", "Home");

            }

            await repositorioActividades.Inactivar(actividad);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var actividad = await repositorioActividades.ObtenerPorId(id);

            if (actividad is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(actividad);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarActividad(Actividad actividad)
        {
            var actividadBorrar = await repositorioActividades.ObtenerPorId(actividad.Id_Actividad);

            if (actividadBorrar is null)
            {
                return RedirectToAction("No encontrado", "Home");
            }


            if (actividadBorrar.Id_Actividad == 1)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro... verifique!");
                return View("Borrar", actividadBorrar);
            }

            var cuentaRegistrosActividadCuidador = await repositorioCuidadores.TieneRegistrosActividadID(
                actividadBorrar.Id_Actividad);

            if (cuentaRegistrosActividadCuidador > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron registros asociados... verifique!");
                return View("Borrar", actividadBorrar);
            }

            var cuentaRegistrosActividadDiscapacitado = await repositorioDiscapacitados.TieneRegistrosActividadID(
                actividadBorrar.Id_Actividad);

            if (cuentaRegistrosActividadDiscapacitado > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron registros asociados... verifique!");
                return View("Borrar", actividadBorrar);
            }

            await repositorioActividades.Borrar(actividad);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Detalles(int id)
        {
            var actividad = await repositorioActividades.ObtenerPorId(id);

            if (actividad is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(actividad);
        }
    }
}

