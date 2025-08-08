using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class CuidadoresController : Controller
    {
        private readonly IRepositorioUsuarios repositorioUsuarios;
        private readonly IRepositorioCuidadores repositorioCuidadores;
        private readonly IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos;
        private readonly IRepositorioActividades repositorioActividades;
        private readonly IRepositorioEnfoquesTransversales repositorioEnfoquesTransversales;
        private readonly IRepositorioEnfoquesEtnicos repositorioEnfoquesEtnicos;
        private readonly IRepositorioSolicitudes repositorioSolicitudes;
        private readonly IRepositorioCuidadoresLog repositorioCuidadoresLog;
        private readonly IMapper mapper;
        public CuidadoresController(IRepositorioUsuarios repositorioUsuarios,
            IRepositorioCuidadores repositorioCuidadores,
            IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos,
            IRepositorioActividades repositorioActividades,
            IRepositorioEnfoquesTransversales repositorioEnfoquesTransversales,
            IRepositorioEnfoquesEtnicos repositorioEnfoquesEtnicos,
            IRepositorioSolicitudes repositorioSolicitudes,
            IRepositorioCuidadoresLog repositorioCuidadoresLog,
            IMapper mapper)
        {
            this.repositorioUsuarios = repositorioUsuarios;
            this.repositorioCuidadores = repositorioCuidadores;
            this.repositorioTiposDeDocumentos = repositorioTiposDeDocumentos;
            this.repositorioActividades = repositorioActividades;
            this.repositorioEnfoquesTransversales = repositorioEnfoquesTransversales;
            this.repositorioEnfoquesEtnicos = repositorioEnfoquesEtnicos;
            this.repositorioSolicitudes = repositorioSolicitudes;
            this.repositorioCuidadoresLog = repositorioCuidadoresLog;
            this.mapper = mapper;
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel,
            string searchString = null, string searchString2 = null)
        {
            var listaCuidadores = new List<Cuidador>();

            string nombreOApellidoABuscar = "";
            string numeroDocumentoABuscar = "";

            if ((!String.IsNullOrEmpty(searchString)) && (String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString is not null)
                    {
                        nombreOApellidoABuscar = searchString;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");

                    var totalCuidadores2 = await repositorioCuidadores.Contar();
                    listaCuidadores = (List<Cuidador>)await repositorioCuidadores.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Cuidador>
                    {
                        Elementos = listaCuidadores,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalCuidadores2,
                        BaseURL = "/Cuidadores/Index"
                    };

                    return View(respuestaVM2);
                }

                listaCuidadores = (List<Cuidador>)await repositorioCuidadores.ObtenerPorNombresOApellidosCuidador(
                    paginacionViewModel, nombreOApellidoABuscar);

                var totalCuidadores3 = await repositorioCuidadores.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Cuidador>
                {
                    Elementos = listaCuidadores,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalCuidadores3,
                    BaseURL = "/Cuidadores/Index"
                };

                return View(respuestaVM3);

            }
            else if ((String.IsNullOrEmpty(searchString)) && (!String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString2 is not null)
                    {
                        numeroDocumentoABuscar = searchString2;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString2} no es válido... revise!");

                    var totalCuidadores2 = await repositorioCuidadores.Contar();
                    listaCuidadores = (List<Cuidador>)await repositorioCuidadores.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Cuidador>
                    {
                        Elementos = listaCuidadores,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalCuidadores2,
                        BaseURL = "/Cuidadores/Index"
                    };

                    return View(respuestaVM2);
                }

                listaCuidadores = (List<Cuidador>)await repositorioCuidadores.ObtenerPorNumeroDocumentoCuidador(
                    numeroDocumentoABuscar);

                var totalCuidadores3 = await repositorioCuidadores.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Cuidador>
                {
                    Elementos = listaCuidadores,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalCuidadores3,
                    BaseURL = "/Cuidadores/Index"
                };

                return View(respuestaVM3);

            }
            else if ((!String.IsNullOrEmpty(searchString)) && (!String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString is not null && searchString2 is not null)
                    {
                        nombreOApellidoABuscar = searchString;
                        numeroDocumentoABuscar = searchString2;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString2} no es válido... revise!");

                    listaCuidadores = (List<Cuidador>)await repositorioCuidadores.Obtener(paginacionViewModel);
                    var totalCuidadores2 = await repositorioCuidadores.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Cuidador>
                    {
                        Elementos = listaCuidadores,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalCuidadores2,
                        BaseURL = "/Cuidadores/Index"
                    };

                    return View(respuestaVM2);
                }

                listaCuidadores = (List<Cuidador>)await repositorioCuidadores.ObtenerPorNombreOApellidoYPorNumeroDocumentoCuidador(
                    nombreOApellidoABuscar,
                    numeroDocumentoABuscar);

                var totalCuidadores3 = await repositorioCuidadores.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Cuidador>
                {
                    Elementos = listaCuidadores,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalCuidadores3,
                    BaseURL = "/Cuidadores/Index"
                };

                return View(respuestaVM3);
            }

            listaCuidadores = (List<Cuidador>)await repositorioCuidadores.Obtener(paginacionViewModel);

            var totalCuidadores = await repositorioCuidadores.Contar();
            var respuestaVM = new PaginacionRespuesta<Cuidador>
            {
                Elementos = listaCuidadores,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalCuidadores,
                BaseURL = "/Cuidadores/Index"
            };

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFilter2"] = searchString2;

            return View(respuestaVM);
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new CuidadorCreacionViewModel();

            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(modelo.Id_cuidador);
            modelo.Actividades = await ObtenerActividades(modelo.Id_cuidador);
            modelo.EnfoquesTransversales = await ObtenerEnfoquesTransversales(modelo.Id_cuidador);
            modelo.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(modelo.Id_cuidador);
            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> Crear(CuidadorCreacionViewModel cuidadorVM)
        {
            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(cuidadorVM.Id_tipodocumento);
            var actividad = await repositorioActividades.ObtenerPorId(cuidadorVM.Id_actividad);
            var enfoqueTransversal = await repositorioEnfoquesTransversales.ObtenerPorId(cuidadorVM.Id_enfoquetransversal);
            var enfoqueEtnico = await repositorioEnfoquesEtnicos.ObtenerPorId(cuidadorVM.Id_enfoqueetnico);

            if (tipoDocumento is null || actividad is null || enfoqueTransversal is null || enfoqueEtnico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                return View(cuidadorVM);
            }

            cuidadorVM.Nombre_completo = UtilityFunctions.NombreCompleto(cuidadorVM.Primer_nombre, cuidadorVM.Segundo_nombre,
                cuidadorVM.Primer_apellido, cuidadorVM.Segundo_apellido);

            cuidadorVM.Usuario_registra = repositorioUsuarios.ObtenerUsuarioId();
            cuidadorVM.Fecha_registro = DateTime.Now;
            cuidadorVM.Usuario_modifica = cuidadorVM.Usuario_registra;
            cuidadorVM.Fecha_modifica = cuidadorVM.Fecha_registro;

            var yaExisteCuidador = await repositorioCuidadores.Existe(cuidadorVM.Numero_documento);

            if (yaExisteCuidador)
            {
                cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                ModelState.AddModelError(nameof(cuidadorVM.Numero_documento),
                    $"El Número de Documento: {cuidadorVM.Numero_documento} ya existe... verifique!");
                return View(cuidadorVM);
            }

            DateTime fechaActual = DateTime.Now.Date;

            if (cuidadorVM.Fecha_nacimiento is not null)
            {
                if ((Convert.ToDateTime(cuidadorVM.Fecha_nacimiento)) >= fechaActual)
                {
                    cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                    cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                    ModelState.AddModelError(nameof(cuidadorVM.Fecha_nacimiento),
                        $"La fecha de nacimiento: {cuidadorVM.Fecha_nacimiento} no puede ser igual o superior a la fecha actual... verifique!");
                    return View(cuidadorVM);
                }
            }

            await repositorioCuidadores.Crear(cuidadorVM);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<ActionResult> Detalles(int id)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorId(id);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(cuidador);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(int id)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorIdEditar(id);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var modelo = mapper.Map<CuidadorCreacionViewModel>(cuidador);

            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidador.Id_cuidador);
            modelo.Actividades = await ObtenerActividades(cuidador.Id_cuidador);
            modelo.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidador.Id_cuidador);
            modelo.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidador.Id_cuidador);

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(CuidadorCreacionViewModel cuidadorVM)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorId(cuidadorVM.Id_cuidador);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(cuidadorVM.Id_tipodocumento);
            var actividad = await repositorioActividades.ObtenerPorId(cuidadorVM.Id_actividad);
            var enfoqueTransversal = await repositorioEnfoquesTransversales.ObtenerPorId(cuidadorVM.Id_enfoquetransversal);
            var enfoqueEtnico = await repositorioEnfoquesEtnicos.ObtenerPorId(cuidadorVM.Id_enfoqueetnico);

            if (tipoDocumento is null || actividad is null || enfoqueTransversal is null || enfoqueEtnico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                return View(cuidadorVM);
            }

            cuidadorVM.Nombre_completo = UtilityFunctions.NombreCompleto(cuidadorVM.Primer_nombre, cuidadorVM.Segundo_nombre,
                cuidadorVM.Primer_apellido, cuidadorVM.Segundo_apellido);

            cuidadorVM.Usuario_modifica = repositorioUsuarios.ObtenerUsuarioId();
            cuidadorVM.Fecha_modifica = DateTime.Now;

            if (cuidadorVM.Numero_documento != cuidador.Numero_documento)
            {
                var yaExisteCuidador = await repositorioCuidadores.Existe(cuidadorVM.Numero_documento);

                if (yaExisteCuidador)
                {
                    cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                    cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                    ModelState.AddModelError(nameof(cuidadorVM.Numero_documento),
                        $"El Número de Documento: {cuidadorVM.Numero_documento} ya existe... verifique!");
                    return View(cuidadorVM);
                }
            }

            DateTime fechaActual = DateTime.Now.Date;

            if (cuidadorVM.Fecha_nacimiento is not null)
            {
                if (Convert.ToDateTime(cuidadorVM.Fecha_nacimiento) >= fechaActual)
                {
                    cuidadorVM.TiposDocumentos = await ObtenerTiposDeDocumentos(cuidadorVM.Id_cuidador);
                    cuidadorVM.Actividades = await ObtenerActividades(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(cuidadorVM.Id_cuidador);
                    cuidadorVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(cuidadorVM.Id_cuidador);

                    ModelState.AddModelError(nameof(cuidadorVM.Fecha_nacimiento),
                        $"La fecha de nacimiento: {cuidadorVM.Fecha_nacimiento} no puede ser igual o superior a la fecha actual... verifique!");
                    return View(cuidadorVM);
                }
            }

            await repositorioCuidadores.Actualizar(cuidadorVM);

            return RedirectToAction("Index");
        }


        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorId(id);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(cuidador);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarCuidador(Cuidador cuidador)
        {
            if (cuidador is null)
            {
                return RedirectToAction("No encontrado", "Home");
            }

            if (cuidador.Id_cuidador == 1)
            {
                cuidador = await repositorioCuidadores.ObtenerPorId(cuidador.Id_cuidador);
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Borrar", cuidador);
            }

            var cuentaRegistrosCuidadorSolicitudes = await repositorioSolicitudes.TieneRegistrosCuidador(
                cuidador.Id_cuidador);

            if (cuentaRegistrosCuidadorSolicitudes > 0)
            {
                cuidador = await repositorioCuidadores.ObtenerPorId(cuidador.Id_cuidador);
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Borrar", cuidador);
            }

            Cuidador_Log cuidador_Log = new Cuidador_Log();
            cuidador_Log.Id_Cuidador = cuidador.Id_cuidador;
            cuidador_Log.Usuario_borra = repositorioUsuarios.ObtenerUsuarioId();
            cuidador_Log.Fecha_borrado = DateTime.Now;

            await repositorioCuidadores.Borrar(cuidador);

            int idCuidadorLogAActualizar = 0;

            try
            {
                idCuidadorLogAActualizar = await repositorioCuidadoresLog.ObtenerPorIdCuidador(cuidador_Log.Id_Cuidador);
                if (idCuidadorLogAActualizar > 0)
                {
                    cuidador_Log.Id_Cuidador_Log = idCuidadorLogAActualizar;
                }
            }
            catch (Exception e)
            {
                cuidador = await repositorioCuidadores.ObtenerPorId(cuidador.Id_cuidador);

                if (cuidador is null)
                {
                    return RedirectToAction("No encontrado", "Home");
                }

                ModelState.AddModelError("ErrorInterno",
                    "No se pudo realizar el proceso de actualización de datos!");
                return View(cuidador);
            }

            await repositorioCuidadoresLog.Actualizar(cuidador_Log);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorId(id);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(cuidador);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> InactivarCuidador(Cuidador cuidador)
        {
            cuidador = await repositorioCuidadores.ObtenerPorId(cuidador.Id_cuidador);

            if (cuidador is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (cuidador.Id_cuidador == 1)
            {
                cuidador = await repositorioCuidadores.ObtenerPorId(cuidador.Id_cuidador);
                ModelState.AddModelError("ErrorInactivar",
                    "No se puede inactivar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Inactivar", cuidador);
            }

            await repositorioCuidadores.Inactivar(cuidador);
            return RedirectToAction("Index");
        }

        /* Métodos para llenado de listados */
        private async Task<IEnumerable<SelectListItem>> ObtenerTiposDeDocumentos(int id)
        {
            var tiposDeDocumentos = await repositorioTiposDeDocumentos.ObtenerTiposdeDocumentos();
            var tiposDeDocumentosActivos = tiposDeDocumentos.Where(x => x.Activo == true);

            if (id == 0)
            {
                return tiposDeDocumentosActivos.Select(
                        x => new SelectListItem(x.Descripcion_Corta, x.Id_Tipodocumento.ToString()));
            }
            else
            {
                return tiposDeDocumentos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Tipodocumento.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerActividades(int id)
        {
            var actividades = await repositorioActividades.ObtenerActividades();
            var actividadesActivas = actividades.Where(x => x.Activo == true);

            if (id == 0)
            {
                return actividadesActivas.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Actividad.ToString()));
            }
            else
            {
                return actividades.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Actividad.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerEnfoquesTransversales(int id)
        {
            var enfoquesTrasnversales = await repositorioEnfoquesTransversales.ObtenerEnfoquesTransversales();
            var enfoquesTrasnversalesActivos = enfoquesTrasnversales.Where(x => x.Activo == true);

            if (id == 0)
            {
                return enfoquesTrasnversalesActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Enfoquetransversal.ToString()));
            }
            else
            {
                return enfoquesTrasnversales.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Enfoquetransversal.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerEnfoquesEtnicos(int id)
        {
            var enfoquesEtnicos = await repositorioEnfoquesEtnicos.ObtenerEnfoquesEtnicos();
            var enfoquesEtnicosActivos = enfoquesEtnicos.Where(x => x.Activo == true);

            if (id == 0)
            {
                return enfoquesEtnicosActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Enfoqueetnico.ToString()));
            }
            else
            {
                return enfoquesEtnicos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Enfoqueetnico.ToString()));
            }
        }
    }
}
