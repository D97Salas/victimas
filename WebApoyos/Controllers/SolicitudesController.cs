using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Options;
using System.Data;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class SolicitudesController : Controller
    {
        private readonly IRepositorioUsuarios repositorioUsuarios;
        private readonly IRepositorioDiscapacitados repositorioDiscapacitados;
        private readonly IRepositorioCuidadores repositorioCuidadores;
        private readonly IRepositorioParentescos repositorioParentescos;
        private readonly IRepositorioEstadosdeSolicitud repositorioEstadosdeSolicitud;
        private readonly IRepositorioProductosdeApoyo repositorioProductosdeApoyo;
        private readonly IRepositorioSolicitudes repositorioSolicitudes;
        private readonly IRepositorioSolicitudesLog repositorioSolicitudesLog;
        private readonly IObtenerSabanaDeDatos obtenerSabanaDeDatos;
        private readonly MyAppSettings _mySettings;

        public SolicitudesController(IRepositorioUsuarios repositorioUsuarios,
            IRepositorioDiscapacitados repositorioDiscapacitados, IRepositorioCuidadores repositorioCuidadores,
            IRepositorioParentescos repositorioParentescos, IRepositorioEstadosdeSolicitud repositorioEstadosdeSolicitud,
            IRepositorioProductosdeApoyo repositorioProductosdeApoyo, IRepositorioSolicitudes repositorioSolicitudes,
            IRepositorioSolicitudesLog repositorioSolicitudesLog, IOptions<MyAppSettings> MySettings,
            IObtenerSabanaDeDatos obtenerSabanaDeDatos)
        {
            this.repositorioUsuarios = repositorioUsuarios;
            this.repositorioDiscapacitados = repositorioDiscapacitados;
            this.repositorioCuidadores = repositorioCuidadores;
            this.repositorioParentescos = repositorioParentescos;
            this.repositorioEstadosdeSolicitud = repositorioEstadosdeSolicitud;
            this.repositorioProductosdeApoyo = repositorioProductosdeApoyo;
            this.repositorioSolicitudes = repositorioSolicitudes;
            this.repositorioSolicitudesLog = repositorioSolicitudesLog;
            this.obtenerSabanaDeDatos = obtenerSabanaDeDatos;
            _mySettings = MySettings.Value;
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel,
                string searchString = null, string searchString2 = null)
        {
            var listaSolicitudes = new List<Solicitud>();

            string numeroDocumentoDiscapacitadoABuscar = "";
            string numeroDocumentoCuidadorABuscar = "";

            if ((!String.IsNullOrEmpty(searchString)) && (String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString is not null)
                    {
                        numeroDocumentoDiscapacitadoABuscar = searchString;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");

                    var totalSolicitudes2 = await repositorioSolicitudes.Contar();
                    listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Solicitud>
                    {
                        Elementos = listaSolicitudes,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalSolicitudes2,
                        BaseURL = "/Solicitudes/Index"
                    };

                    return View(respuestaVM2);
                }

                listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.ObtenerPorNumeroDocumentoDiscapacitado(
                    numeroDocumentoDiscapacitadoABuscar);

                var totalSolicitudes3 = await repositorioSolicitudes.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Solicitud>
                {
                    Elementos = listaSolicitudes,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalSolicitudes3,
                    BaseURL = "/Solicitudes/Index"
                };

                return View(respuestaVM3);

            }
            else if ((String.IsNullOrEmpty(searchString)) && (!String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString2 is not null)
                    {
                        numeroDocumentoCuidadorABuscar = searchString2;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString2} no es válido... revise!");

                    var totalSolicitudes2 = await repositorioSolicitudes.Contar();
                    listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Solicitud>
                    {
                        Elementos = listaSolicitudes,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalSolicitudes2,
                        BaseURL = "/Solicitudes/Index"
                    };

                    return View(respuestaVM2);
                }

                listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.ObtenerPorNumeroDocumentoCuidador(
                    numeroDocumentoCuidadorABuscar);

                var totalSolicitudes3 = await repositorioSolicitudes.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Solicitud>
                {
                    Elementos = listaSolicitudes,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalSolicitudes3,
                    BaseURL = "/Solicitudes/Index"
                };

                return View(respuestaVM3);

            }
            else if ((!String.IsNullOrEmpty(searchString)) && (!String.IsNullOrEmpty(searchString2)))
            {
                try
                {
                    if (searchString is not null && searchString2 is not null)
                    {
                        numeroDocumentoDiscapacitadoABuscar = searchString;
                        numeroDocumentoCuidadorABuscar = searchString2;
                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString} no es válido... revise!");
                    ModelState.AddModelError("ErrorDeFormato", $"El valor: {searchString2} no es válido... revise!");

                    var totalSolicitudes2 = await repositorioSolicitudes.Contar();
                    listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Solicitud>
                    {
                        Elementos = listaSolicitudes,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalSolicitudes2,
                        BaseURL = "/Solicitudes/Index"
                    };

                    return View(respuestaVM2);
                }

                listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.ObtenerPorNumeroDocDiscapacitadoYCuidador(
                    numeroDocumentoDiscapacitadoABuscar, numeroDocumentoCuidadorABuscar);

                var totalSolicitudes3 = await repositorioSolicitudes.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Solicitud>
                {
                    Elementos = listaSolicitudes,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalSolicitudes3,
                    BaseURL = "/Solicitudes/Index"
                };

                return View(respuestaVM3);
            }

            listaSolicitudes = (List<Solicitud>)await repositorioSolicitudes.Obtener(paginacionViewModel);

            var totalSolicitudes = await repositorioSolicitudes.Contar();
            var respuestaVM = new PaginacionRespuesta<Solicitud>
            {
                Elementos = listaSolicitudes,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalSolicitudes,
                BaseURL = "/Solicitudes/Index"
            };

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFilter2"] = searchString2;

            return View(respuestaVM);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new SolicitudCreacionViewModel();

            modelo.Discapacitados = await ObtenerDiscapacitados(modelo.Id_solicitud);
            modelo.Cuidadores = await ObtenerCuidadores(modelo.Id_solicitud);
            modelo.Parentescos = await ObtenerParentescos(modelo.Id_solicitud);
            modelo.EstadosSolicitud = await ObtenerEstadosDeSolicitud(modelo.Id_solicitud);
            modelo.ProductosApoyo = await ObtenerProductosDeApoyo(modelo.Id_solicitud);
            modelo.NumeroDocDiscapacitado = "_SIN ESTABLECER";
            modelo.NumeroDocCuidador = "_SIN ESTABLECER";

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        [RequestSizeLimit(512 * 1024 * 1024)]//Solo a nivel local junto con configuración en Program.cs
        public async Task<IActionResult> Crear(SolicitudCreacionViewModel solicitudVM, IFormFile file)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
            var productoApoyo = await repositorioProductosdeApoyo.ObtenerPorId(solicitudVM.Id_productoapoyo);
            var cuidador = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
            var parentesco = await repositorioParentescos.ObtenerPorId(solicitudVM.Id_parentesco);

            if (discapacitado is null || productoApoyo is null || cuidador is null || parentesco is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");
                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                return View(solicitudVM);
            }

            if (solicitudVM.Id_discapacitado == 1 || solicitudVM.Id_estadosolicitud == 1)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                return View(solicitudVM);
            }

            var yaExisteSolicitud = await repositorioSolicitudes.Existe(solicitudVM);

            if (yaExisteSolicitud)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError("ErrorRegistroDuplicado", $"El registro ya se encuentra almacenado... revise!");

                return View(solicitudVM);
            }

            solicitudVM.Usuario_registra = repositorioUsuarios.ObtenerUsuarioId();
            solicitudVM.Fecha_registro = DateTime.Now;
            solicitudVM.Usuario_modifica = solicitudVM.Usuario_registra;
            solicitudVM.Fecha_modifica = solicitudVM.Fecha_registro;

            try
            {
                DateTime fechaActual = DateTime.Now.Date;
                if ((Convert.ToDateTime(solicitudVM.Fecha_solicitud)) > fechaActual)
                {
                    solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                    solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                    solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                    solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                    solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                    ModelState.AddModelError(nameof(solicitudVM.Fecha_solicitud),
                        $"La fecha no puede ser superior actual... verifique!");

                    if (solicitudVM.Id_discapacitado == 1)
                    {
                        ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                            $"Debe seleccionar una opción válida... verifique!");

                        solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                    }
                    else if (solicitudVM.Id_discapacitado > 1)
                    {
                        var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                        solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                    }

                    if (solicitudVM.Id_cuidador == 1)
                    {
                        solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                    }
                    else if (solicitudVM.Id_cuidador > 1)
                    {
                        var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                        solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                    }

                    if (solicitudVM.Id_estadosolicitud == 1)
                    {
                        ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                        $"El registro debe tener un estado válido... verifique!");
                    }

                    return View(solicitudVM);
                }
            }
            catch (Exception e)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError(nameof(solicitudVM.Fecha_solicitud),
                    $"Se generó un error con la fecha seleccionada... verifique!");

                return View(solicitudVM);
            }

            try
            {
                if (file != null && file.Length > 0)
                {
                    var fechaActual = DateTime.Now;
                    var fechaString = fechaActual.ToString().Replace('/', '_');
                    fechaString = fechaString.Replace(':', '_');
                    fechaString = fechaString.Replace(' ', '_');
                    var nombreArchivo = fechaString + "_" + file.FileName;
                    var path = _mySettings.UrlPathFiles;

                    var filePath = Path.Combine(path, nombreArchivo);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    solicitudVM.Nombre_Soporte = nombreArchivo;
                    solicitudVM.Url_Soporte = filePath;
                }
            }
            catch (Exception e)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError(nameof(solicitudVM.Nombre_Soporte),
                    $"Se generó un error al tratar de almacenar el archivo seleccionado... verifique!");

                return View(solicitudVM);
            }

            await repositorioSolicitudes.Crear(solicitudVM);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<ActionResult> Detalles(int id)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(id);

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(solicitud);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(int id)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(id);

            var modelo = new SolicitudCreacionViewModel();

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            /* Inicio Castea propiedades de Discapacitado a DiscapacitadoCreacionViewModel */
            modelo.Id_solicitud = solicitud.Id_solicitud;
            modelo.Fecha_solicitud = solicitud.Fecha_solicitud;
            modelo.Id_discapacitado = solicitud.Id_discapacitado;
            modelo.Id_cuidador = solicitud.Id_cuidador;
            modelo.Id_parentesco = solicitud.Id_parentesco;
            modelo.Id_estadosolicitud = solicitud.Id_estadosolicitud;
            modelo.Id_productoapoyo = solicitud.Id_productoapoyo;
            modelo.Usuario_registra = solicitud.Usuario_registra;
            modelo.Fecha_registro = solicitud.Fecha_registro;
            modelo.Usuario_modifica = solicitud.Usuario_modifica;
            modelo.Fecha_modifica = solicitud.Fecha_modifica;
            modelo.Nombre_Soporte = solicitud.Nombre_Soporte;
            modelo.Url_Soporte = solicitud.Url_Soporte;
            modelo.Observaciones = solicitud.Observaciones;
            modelo.Activo = solicitud.Activo;
            modelo.NombreDiscapacitado = solicitud.NombreDiscapacitado;
            modelo.NumeroDocDiscapacitado = solicitud.NumeroDocDiscapacitado;
            modelo.NombreCuidador = solicitud.NombreCuidador;
            modelo.NumeroDocCuidador = solicitud.NumeroDocCuidador;
            modelo.Parentesco = solicitud.Parentesco;
            modelo.EstadoSolicitud = solicitud.EstadoSolicitud;
            modelo.ProductoApoyo = solicitud.ProductoApoyo;

            /* Fin Castea propiedades de Discapacitado a DiscapacitadoCreacionViewModel */
            modelo.Discapacitados = await ObtenerDiscapacitados(modelo.Id_solicitud);
            modelo.Cuidadores = await ObtenerCuidadores(modelo.Id_solicitud);
            modelo.Parentescos = await ObtenerParentescos(modelo.Id_solicitud);
            modelo.EstadosSolicitud = await ObtenerEstadosDeSolicitud(modelo.Id_solicitud);
            modelo.ProductosApoyo = await ObtenerProductosDeApoyo(modelo.Id_solicitud);

            return View(modelo);
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]//Solo a nivel local junto con configuración en Program.cs
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(SolicitudCreacionViewModel solicitudVM, IFormFile file)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(solicitudVM.Id_solicitud);

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
            var productoApoyo = await repositorioProductosdeApoyo.ObtenerPorId(solicitudVM.Id_productoapoyo);
            var cuidador = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
            var parentesco = await repositorioParentescos.ObtenerPorId(solicitudVM.Id_parentesco);

            if (discapacitado is null || productoApoyo is null || cuidador is null || parentesco is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");
                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                return View(solicitudVM);
            }

            if (solicitudVM.Id_discapacitado == 1 || solicitudVM.Id_estadosolicitud == 1)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                return View(solicitudVM);
            }

            var yaExisteSolicitud = await repositorioSolicitudes.Existe(solicitudVM);

            if (yaExisteSolicitud)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError("ErrorRegistroDuplicado", $"El registro ya se encuentra almacenado... revise!");

                return View(solicitudVM);
            }

            solicitudVM.Usuario_modifica = repositorioUsuarios.ObtenerUsuarioId();
            solicitudVM.Fecha_modifica = DateTime.Now;

            try
            {
                DateTime fechaActual = DateTime.Now.Date;
                if ((Convert.ToDateTime(solicitudVM.Fecha_solicitud)) > fechaActual)
                {
                    solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                    solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                    solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                    solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                    solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                    ModelState.AddModelError(nameof(solicitudVM.Fecha_solicitud),
                        $"La fecha no puede ser superior actual... verifique!");

                    if (solicitudVM.Id_discapacitado == 1)
                    {
                        ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                            $"Debe seleccionar una opción válida... verifique!");

                        solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                    }
                    else if (solicitudVM.Id_discapacitado > 1)
                    {
                        var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                        solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                    }

                    if (solicitudVM.Id_cuidador == 1)
                    {
                        solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                    }
                    else if (solicitudVM.Id_cuidador > 1)
                    {
                        var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                        solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                    }

                    if (solicitudVM.Id_estadosolicitud == 1)
                    {
                        ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                        $"El registro debe tener un estado válido... verifique!");
                    }

                    return View(solicitudVM);
                }
            }
            catch (Exception e)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError(nameof(solicitudVM.Fecha_solicitud),
                    $"Se generó un error con la fecha seleccionada... verifique!");

                return View(solicitudVM);
            }

            try
            {
                if (file != null && file.Length > 0)
                {
                    var fechaActual = DateTime.Now;
                    var fechaString = fechaActual.ToString().Replace('/', '_');
                    fechaString = fechaString.Replace(':', '_');
                    fechaString = fechaString.Replace(' ', '_');
                    var nombreArchivo = fechaString + "_" + file.FileName;
                    var path = _mySettings.UrlPathFiles;

                    var filePath = Path.Combine(path, nombreArchivo);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    solicitudVM.Nombre_Soporte = nombreArchivo;
                    solicitudVM.Url_Soporte = filePath;
                }
                else
                {
                    solicitudVM.Nombre_Soporte = solicitud.Nombre_Soporte;
                    solicitudVM.Url_Soporte = solicitud.Url_Soporte;
                }
            }
            catch (Exception e)
            {
                solicitudVM.Discapacitados = await ObtenerDiscapacitados(solicitudVM.Id_solicitud);
                solicitudVM.Cuidadores = await ObtenerCuidadores(solicitudVM.Id_solicitud);
                solicitudVM.Parentescos = await ObtenerParentescos(solicitudVM.Id_solicitud);
                solicitudVM.EstadosSolicitud = await ObtenerEstadosDeSolicitud(solicitudVM.Id_solicitud);
                solicitudVM.ProductosApoyo = await ObtenerProductosDeApoyo(solicitudVM.Id_solicitud);

                if (solicitudVM.Id_discapacitado == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_discapacitado),
                        $"Debe seleccionar una opción válida... verifique!");

                    solicitudVM.NumeroDocDiscapacitado = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_discapacitado > 1)
                {
                    var discapacitado1 = await repositorioDiscapacitados.ObtenerPorId(solicitudVM.Id_discapacitado);
                    solicitudVM.NumeroDocDiscapacitado = discapacitado1.Numero_documento;
                }

                if (solicitudVM.Id_cuidador == 1)
                {
                    solicitudVM.NumeroDocCuidador = "_SIN ESTABLECER";
                }
                else if (solicitudVM.Id_cuidador > 1)
                {
                    var cuidador1 = await repositorioCuidadores.ObtenerPorId(solicitudVM.Id_cuidador);
                    solicitudVM.NumeroDocCuidador = cuidador1.Numero_documento;
                }

                if (solicitudVM.Id_estadosolicitud == 1)
                {
                    ModelState.AddModelError(nameof(solicitudVM.Id_estadosolicitud),
                    $"El registro debe tener un estado válido... verifique!");
                }

                ModelState.AddModelError(nameof(solicitudVM.Nombre_Soporte),
                    $"Se generó un error al tratar de almacenar el archivo seleccionado... verifique!");

                return View(solicitudVM);
            }

            await repositorioSolicitudes.Actualizar(solicitudVM);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(id);

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(solicitud);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarSolicitud(Solicitud solicitud)
        {
            if (solicitud is null)
            {
                return RedirectToAction("No encontrado", "Home");
            }

            Solicitud_Log solicitud_Log = new Solicitud_Log();
            solicitud_Log.Id_solicitud = solicitud.Id_solicitud;
            solicitud_Log.Usuario_borra = repositorioUsuarios.ObtenerUsuarioId();
            solicitud_Log.Fecha_borrado = DateTime.Now;

            await repositorioSolicitudes.Borrar(solicitud);

            int idSolicitudLogAActualizar = 0;

            try
            {
                idSolicitudLogAActualizar = await repositorioSolicitudesLog.ObtenerPorIdSolicitud(
                    solicitud_Log.Id_solicitud);
                if (idSolicitudLogAActualizar > 0)
                {
                    solicitud_Log.Id_solicitud_log = idSolicitudLogAActualizar;
                }
            }
            catch (Exception e)
            {
                solicitud = await repositorioSolicitudes.ObtenerPorId(solicitud.Id_solicitud);

                if (solicitud is null)
                {
                    return RedirectToAction("No encontrado", "Home");
                }

                ModelState.AddModelError("ErrorInterno",
                    "No se pudo realizar el proceso de actualización de datos!");
                return View(solicitud);
            }

            await repositorioSolicitudesLog.Actualizar(solicitud_Log);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(id);

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(solicitud);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> InactivarSolicitud(Solicitud solicitud)
        {
            solicitud = await repositorioSolicitudes.ObtenerPorId(solicitud.Id_solicitud);

            if (solicitud is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            await repositorioSolicitudes.Inactivar(solicitud);
            return RedirectToAction("Index");
        }

        /* Métodos para llenado de listados */
        private async Task<IEnumerable<SelectListItem>> ObtenerDiscapacitados(int id)
        {
            var discapacitados = await repositorioDiscapacitados.Obtener();
            var discapacitadosActivos = discapacitados.Where(x => x.Activo == true);

            if (id == 0)
            {
                return discapacitadosActivos.Select(
                        x => new SelectListItem(x.Nombre_completo, x.Id_discapacitado.ToString()));
            }
            else
            {
                return discapacitados.Select(
                        x => new SelectListItem(x.Nombre_completo, x.Id_discapacitado.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerCuidadores(int id)
        {
            var discapacitados = await repositorioCuidadores.Obtener();
            var discapacitadosActivos = discapacitados.Where(x => x.Activo == true);

            if (id == 0)
            {
                return discapacitadosActivos.Select(
                        x => new SelectListItem(x.Nombre_completo, x.Id_cuidador.ToString()));
            }
            else
            {
                return discapacitados.Select(
                        x => new SelectListItem(x.Nombre_completo, x.Id_cuidador.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerParentescos(int id)
        {
            var parentescos = await repositorioParentescos.ObtenerParentescos();
            var parentescosActivos = parentescos.Where(x => x.Activo == true);

            if (id == 0)
            {
                return parentescosActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Parentesco.ToString()));
            }
            else
            {
                return parentescos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Parentesco.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerEstadosDeSolicitud(int id)
        {
            var estadosSolicitud = await repositorioEstadosdeSolicitud.ObtenerEstadosdeSolicitud();
            var estadosSolicitudActivos = estadosSolicitud.Where(x => x.Activo == true);

            if (id == 0)
            {
                return estadosSolicitudActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Estadosolicitud.ToString()));
            }
            else
            {
                return estadosSolicitud.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Estadosolicitud.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerProductosDeApoyo(int id)
        {
            var productosApoyo = await repositorioProductosdeApoyo.ObtenerProductosdeApoyo();
            var productosApoyoActivos = productosApoyo.Where(x => x.Activo == true);

            if (id == 0)
            {
                return productosApoyoActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Productoapoyo.ToString()));
            }
            else
            {
                return productosApoyo.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Productoapoyo.ToString()));
            }
        }

        /* Métodos AJAX para cambio obtener Número de Documento de Discapacitado y Cuidador */
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> GetNoDocumentoDiscapacitado(int Id_discapacitado)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(Id_discapacitado);
            return Json(discapacitado.Numero_documento);
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> GetNoDocumentoCuidador(int Id_cuidador)
        {
            var cuidador = await repositorioCuidadores.ObtenerPorId(Id_cuidador);
            return Json(cuidador.Numero_documento);
        }

        /* Metodo para obtener archivos cargados en Solicitudes*/
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> DescargarArchivo(int idSolicitud = 0)
        {
            var solicitud = await repositorioSolicitudes.ObtenerPorId(idSolicitud);

            string nombreArchivo = "";

            if (solicitud is not null)
            {
                if (solicitud.Nombre_Soporte is not null)
                {
                    nombreArchivo = solicitud.Nombre_Soporte;
                }
            }

            var pathDownloads = _mySettings.UrlPathFilesDownloads;

            var filePath = Path.Combine(pathDownloads, nombreArchivo);

            byte[] filedata = System.IO.File.ReadAllBytes(filePath);

            return File(filedata, "application/octet-stream", nombreArchivo);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<FileResult> ExportarSabanaDatosAExcel()
        {
            var sabanaDatos = await obtenerSabanaDeDatos.Obtener();
            var nombreArchivo = $"SabanaDeDatos.xlsx";

            return GenerarExcelSabanaDeDatos(nombreArchivo, sabanaDatos);
        }

        /* Método para obtener sábana de datos */
        private FileResult GenerarExcelSabanaDeDatos(string nombreArchivo, IEnumerable<Sabana_Datos> sabanaDeDatos)
        {
            DataTable dataTable = new DataTable("SabanaDeDatos");
            dataTable.Columns.AddRange(new DataColumn[] {
                new DataColumn("Id_solicitud"),
                new DataColumn("Fecha_solicitud"),
                new DataColumn("Nombre_Persona_Apoyo"),
                new DataColumn("Genero_Persona_Apoyo"),
                new DataColumn("Tipo_documento_PA"),
                new DataColumn("Numero_documentoPA"),
                new DataColumn("Fecha_nacimiento_PA"),
                new DataColumn("Edad_Persona_Apoyo"),
                new DataColumn("Etario_Persona_Apoyo"),
                new DataColumn("Tipo_discapacidad_PA"),
                new DataColumn("Diagnostico"),
                new DataColumn("Certificado"),
                new DataColumn("Producto_apoyo"),
                new DataColumn("Escolaridad"),
                new DataColumn("Actividad"),
                new DataColumn("Direccion"),
                new DataColumn("Zona"),
                new DataColumn("Barrio"),
                new DataColumn("Comuna"),
                new DataColumn("Vereda"),
                new DataColumn("Cel_Persona_Apoyo"),
                new DataColumn("Fijo_Persona_Apoyo"),
                new DataColumn("Eps"),
                new DataColumn("Regimen"),
                new DataColumn("Cat_sisben"),
                new DataColumn("Enfoque_transversal_PA"),
                new DataColumn("Enfoque_etnico_PA"),
                new DataColumn("Nombre_cuidador"),
                new DataColumn("Tipo_documento_cu"),
                new DataColumn("Numero_documento_cu"),
                new DataColumn("Parentesco"),
                new DataColumn("Cel_cuidador"),
                new DataColumn("Fijo_cuidador"),
                new DataColumn("Enfoque_transversal_cu"),
                new DataColumn("Enfoque_etnico_cu"),
                new DataColumn("Edad_cuidador"),
                new DataColumn("Usuario_registra"),
                new DataColumn("Fecha_registro"),
                new DataColumn("Usuario_modifica"),
                new DataColumn("Fecha_modifica"),
                new DataColumn("Activo"),
                new DataColumn("Observaciones")
            });

            foreach (var registro in sabanaDeDatos)
            {
                dataTable.Rows.Add(
                    registro.Id_solicitud,
                    registro.Fecha_solicitud,
                    registro.Nombre_discapacitado,
                    registro.Genero_discapacitado,
                    registro.Tipo_documento_dis,
                    registro.Numero_documento,
                    registro.Fecha_nacimiento_disc,
                    registro.Edad_discapacitado,
                    registro.Etario_discapacitado,
                    registro.Tipo_discapacidad_dis,
                    registro.Diagnostico,
                    registro.Certificado,
                    registro.Producto_apoyo,
                    registro.Escolaridad,
                    registro.Actividad,
                    registro.Direccion,
                    registro.Zona,
                    registro.Barrio,
                    registro.Comuna,
                    registro.Vereda,
                    registro.Cel_discapacitado,
                    registro.Fijo_discapacitado,
                    registro.Eps,
                    registro.Regimen,
                    registro.Cat_sisben,
                    registro.Enfoque_transversal_dis,
                    registro.Enfoque_etnico_dis,
                    registro.Nombre_cuidador,
                    registro.Tipo_documento_cu,
                    registro.Numero_documento_cu,
                    registro.Parentesco,
                    registro.Cel_cuidador,
                    registro.Fijo_cuidador,
                    registro.Enfoque_transversal_cu,
                    registro.Enfoque_etnico_cu,
                    registro.Edad_cuidador,
                    registro.Usuario_registra,
                    registro.Fecha_registro,
                    registro.Usuario_modifica,
                    registro.Fecha_modifica,
                    registro.Activo,
                    registro.Observaciones
                    );
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dataTable);

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nombreArchivo);
                }
            }
        }
    }
}
