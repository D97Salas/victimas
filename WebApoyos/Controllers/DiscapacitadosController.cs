using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class DiscapacitadosController : Controller
    {
        private readonly IRepositorioUsuarios repositorioUsuarios;
        private readonly IRepositorioDiscapacitados repositorioDiscapacitados;
        private readonly IRepositorioGeneros repositorioGeneros;
        private readonly IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos;
        private readonly IRepositorioEtarios repositorioEtarios;
        private readonly IRepositorioTiposdeDiscapacidad repositorioTiposdeDiscapacidad;
        private readonly IRepositorioCertificadosdeDiscapacidad repositorioCertificadosdeDiscapacidad;
        private readonly IRepositorioEscolaridades repositorioEscolaridades;
        private readonly IRepositorioActividades repositorioActividades;
        private readonly IRepositorioZonas repositorioZonas;
        private readonly IRepositorioComunas repositorioComunas;
        private readonly IRepositorioBarrios repositorioBarrios;
        private readonly IRepositorioVeredas repositorioVeredas;
        private readonly IRepositorioEPSs repositorioEPSs;
        private readonly IRepositorioRegimenes repositorioRegimenes;
        private readonly IRepositorioSisbens repositorioSisbens;
        private readonly IRepositorioEnfoquesTransversales repositorioEnfoquesTransversales;
        private readonly IRepositorioEnfoquesEtnicos repositorioEnfoquesEtnicos;
        private readonly IRepositorioSolicitudes repositorioSolicitudes;
        private readonly IRepositorioDiscapacitadosLog repositorioDiscapacitadosLog;
        private readonly IMapper mapper;
        public DiscapacitadosController(IRepositorioUsuarios repositorioUsuarios,
            IRepositorioDiscapacitados repositorioDiscapacitados, IRepositorioGeneros repositorioGeneros,
            IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos, IRepositorioEtarios repositorioEtarios,
            IRepositorioTiposdeDiscapacidad repositorioTiposdeDiscapacidad,
            IRepositorioCertificadosdeDiscapacidad repositorioCertificadosdeDiscapacidad,
            IRepositorioEscolaridades repositorioEscolaridades, IRepositorioActividades repositorioActividades,
            IRepositorioZonas repositorioZonas, IRepositorioComunas repositorioComunas,
            IRepositorioBarrios repositorioBarrios, IRepositorioVeredas repositorioVeredas,
            IRepositorioEPSs repositorioEPSs, IRepositorioRegimenes repositorioRegimenes,
            IRepositorioSisbens repositorioSisbens, IRepositorioEnfoquesTransversales repositorioEnfoquesTransversales,
            IRepositorioEnfoquesEtnicos repositorioEnfoquesEtnicos, IRepositorioSolicitudes repositorioSolicitudes,
            IRepositorioDiscapacitadosLog repositorioDiscapacitadosLog,
            IMapper mapper)
        {
            this.repositorioUsuarios = repositorioUsuarios;
            this.repositorioDiscapacitados = repositorioDiscapacitados;
            this.repositorioGeneros = repositorioGeneros;
            this.repositorioTiposDeDocumentos = repositorioTiposDeDocumentos;
            this.repositorioEtarios = repositorioEtarios;
            this.repositorioTiposdeDiscapacidad = repositorioTiposdeDiscapacidad;
            this.repositorioCertificadosdeDiscapacidad = repositorioCertificadosdeDiscapacidad;
            this.repositorioEscolaridades = repositorioEscolaridades;
            this.repositorioActividades = repositorioActividades;
            this.repositorioZonas = repositorioZonas;
            this.repositorioComunas = repositorioComunas;
            this.repositorioBarrios = repositorioBarrios;
            this.repositorioVeredas = repositorioVeredas;
            this.repositorioEPSs = repositorioEPSs;
            this.repositorioRegimenes = repositorioRegimenes;
            this.repositorioSisbens = repositorioSisbens;
            this.repositorioEnfoquesTransversales = repositorioEnfoquesTransversales;
            this.repositorioEnfoquesEtnicos = repositorioEnfoquesEtnicos;
            this.repositorioSolicitudes = repositorioSolicitudes;
            this.repositorioDiscapacitadosLog = repositorioDiscapacitadosLog;
            this.mapper = mapper;
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel,
            string searchString = null, string searchString2 = null)
        {
            var listaDiscapacitados = new List<Discapacitado>();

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

                    var totalDiscapacitados2 = await repositorioDiscapacitados.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Discapacitado>
                    {
                        Elementos = listaDiscapacitados,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalDiscapacitados2,
                        BaseURL = "/Discapacitados/Index"
                    };

                    return View(respuestaVM2);
                }

                listaDiscapacitados = (List<Discapacitado>)await repositorioDiscapacitados.ObtenerPorNombresOApellidosDiscapacitado(
                    paginacionViewModel, nombreOApellidoABuscar);

                var totalDiscapacitados3 = await repositorioDiscapacitados.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Discapacitado>
                {
                    Elementos = listaDiscapacitados,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalDiscapacitados3,
                    BaseURL = "/Discapacitados/Index"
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

                    var totalDiscapacitados2 = await repositorioDiscapacitados.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Discapacitado>
                    {
                        Elementos = listaDiscapacitados,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalDiscapacitados2,
                        BaseURL = "/Discapacitados/Index"
                    };

                    return View(respuestaVM2);
                }

                listaDiscapacitados = (List<Discapacitado>)await repositorioDiscapacitados.ObtenerPorNumeroDocumentoDiscapacitado(
                    numeroDocumentoABuscar);

                var totalDiscapacitados3 = await repositorioDiscapacitados.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Discapacitado>
                {
                    Elementos = listaDiscapacitados,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalDiscapacitados3,
                    BaseURL = "/Discapacitados/Index"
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

                    var totalDiscapacitados2 = await repositorioDiscapacitados.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Discapacitado>
                    {
                        Elementos = listaDiscapacitados,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalDiscapacitados2,
                        BaseURL = "/Discapacitados/Index"
                    };

                    return View(respuestaVM2);
                }

                listaDiscapacitados = (List<Discapacitado>)await repositorioDiscapacitados.ObtenerPorNombreOApellidoYPorNumeroDocumentoDiscapacitado(
                    nombreOApellidoABuscar, numeroDocumentoABuscar);

                var totalDiscapacitados3 = await repositorioDiscapacitados.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Discapacitado>
                {
                    Elementos = listaDiscapacitados,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalDiscapacitados3,
                    BaseURL = "/Discapacitados/Index"
                };

                return View(respuestaVM3);
            }

            listaDiscapacitados = (List<Discapacitado>)await repositorioDiscapacitados.Obtener(paginacionViewModel);

            var totalDiscapacitados = await repositorioDiscapacitados.Contar();
            var respuestaVM = new PaginacionRespuesta<Discapacitado>
            {
                Elementos = listaDiscapacitados,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalDiscapacitados,
                BaseURL = "/Discapacitados/Index"
            };

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFilter2"] = searchString2;

            return View(respuestaVM);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new DiscapacitadoCreacionViewModel();

            modelo.Generos = await ObtenerGeneros(modelo.Id_discapacitado);
            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(modelo.Id_discapacitado);
            modelo.Etarios = await ObtenerEtarios(modelo.Id_discapacitado);
            modelo.TiposDiscapacidad = await ObtenerTiposDiscapacidad(modelo.Id_discapacitado);
            modelo.Certificados = await ObtenerCertificadosDiscapacidad(modelo.Id_discapacitado);
            modelo.Escolaridades = await ObtenerEscolaridades(modelo.Id_discapacitado);
            modelo.Actividades = await ObtenerActividades(modelo.Id_discapacitado);
            modelo.Zonas = await ObtenerZonas(modelo.Id_discapacitado);
            modelo.Comunas = await ObtenerComunas(modelo.Id_discapacitado);
            /* Barrio por defecto por Comuna por defecto */
            int idComuna = 1;
            modelo.Barrios = await ObtenerBarriosPorComuna(idComuna);
            modelo.Veredas = await ObtenerVeredas(modelo.Id_discapacitado);
            modelo.Epss = await ObtenerEPSs(modelo.Id_discapacitado);
            modelo.Regimenes = await ObtenerRegimenes(modelo.Id_discapacitado);
            modelo.Sisbens = await ObtenerSisbens(modelo.Id_discapacitado);
            modelo.EnfoquesTransversales = await ObtenerEnfoquesTransversales(modelo.Id_discapacitado);
            modelo.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(modelo.Id_discapacitado);
            modelo.Diagnostico = "";
            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<IActionResult> Crear(DiscapacitadoCreacionViewModel discapacitadoVM)
        {
            var genero = await repositorioGeneros.ObtenerPorId(discapacitadoVM.Id_genero);
            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(discapacitadoVM.Id_tipodocumento);
            var etario = await repositorioEtarios.ObtenerPorId(discapacitadoVM.Id_etario);
            var tipoDiscapacidad = await repositorioTiposdeDiscapacidad.ObtenerPorId(discapacitadoVM.Id_tipodiscapacidad);
            var certificado = await repositorioCertificadosdeDiscapacidad.ObtenerPorId(discapacitadoVM.Id_certificado);
            var escolaridad = await repositorioEscolaridades.ObtenerPorId(discapacitadoVM.Id_escolaridad);
            var actividad = await repositorioActividades.ObtenerPorId(discapacitadoVM.Id_actividad);
            var zona = await repositorioZonas.ObtenerPorId(discapacitadoVM.Id_zona);
            var comuna = await repositorioComunas.ObtenerPorId(discapacitadoVM.Id_comuna);
            var barrio = await repositorioBarrios.ObtenerPorId(discapacitadoVM.Id_barrio);
            var vereda = await repositorioVeredas.ObtenerPorId(discapacitadoVM.Id_vereda);
            var eps = await repositorioEPSs.ObtenerPorId(discapacitadoVM.Id_eps);
            var regimen = await repositorioRegimenes.ObtenerPorId(discapacitadoVM.Id_regimen);
            var sisben = await repositorioSisbens.ObtenerPorId(discapacitadoVM.Id_sisben);
            var enfoqueTransversal = await repositorioEnfoquesTransversales.ObtenerPorId(discapacitadoVM.Id_enfoquetransversal);
            var enfoqueEtnico = await repositorioEnfoquesEtnicos.ObtenerPorId(discapacitadoVM.Id_enfoqueetnico);

            if (genero is null || tipoDocumento is null || etario is null || tipoDiscapacidad is null || certificado is null
                || escolaridad is null || actividad is null || zona is null || comuna is null || barrio is null
                || vereda is null || eps is null || regimen is null || sisben is null
                || enfoqueTransversal is null || enfoqueEtnico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                return View(discapacitadoVM);
            }

            discapacitadoVM.Nombre_completo = UtilityFunctions.NombreCompleto(discapacitadoVM.Primer_nombre, discapacitadoVM.Segundo_nombre,
                discapacitadoVM.Primer_apellido, discapacitadoVM.Segundo_apellido);

            discapacitadoVM.Usuario_registra = repositorioUsuarios.ObtenerUsuarioId();
            discapacitadoVM.Fecha_registro = DateTime.Now;
            discapacitadoVM.Usuario_modifica = discapacitadoVM.Usuario_registra;
            discapacitadoVM.Fecha_modifica = discapacitadoVM.Fecha_registro;

            var yaExisteCuidador = await repositorioDiscapacitados.Existe(discapacitadoVM.Numero_documento);

            if (yaExisteCuidador)
            {
                discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                ModelState.AddModelError(nameof(discapacitadoVM.Numero_documento),
                    $"El Número de Documento: {discapacitadoVM.Numero_documento} ya existe... verifique!");

                return View(discapacitadoVM);
            }

            DateTime fechaActual = DateTime.Now.Date;

            if (discapacitadoVM.Fecha_nacimiento is not null)
            {
                if ((Convert.ToDateTime(discapacitadoVM.Fecha_nacimiento)) >= fechaActual)
                {
                    discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                    discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                    ModelState.AddModelError(nameof(discapacitadoVM.Fecha_nacimiento),
                        $"La fecha de nacimiento: {discapacitadoVM.Fecha_nacimiento} no puede ser igual o superior a la fecha actual... verifique!");
                    return View(discapacitadoVM);
                }
            }

            await repositorioDiscapacitados.Crear(discapacitadoVM);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<ActionResult> Detalles(int id)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(id);

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(discapacitado);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(int id)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorIdEditar(id);

            var modelo = new DiscapacitadoCreacionViewModel();

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            /* Inicio Castea propiedades de Discapacitado a DiscapacitadoCreacionViewModel */
            modelo.Id_discapacitado = discapacitado.Id_discapacitado;
            modelo.Primer_nombre = discapacitado.Primer_nombre;
            modelo.Segundo_nombre = discapacitado.Segundo_nombre;
            modelo.Primer_apellido = discapacitado.Primer_apellido;
            modelo.Segundo_apellido = discapacitado.Segundo_apellido;
            modelo.Id_genero = discapacitado.Id_genero;
            modelo.Id_tipodocumento = discapacitado.Id_tipodocumento;
            modelo.Numero_documento = discapacitado.Numero_documento;
            modelo.Fecha_nacimiento = discapacitado.Fecha_nacimiento;
            modelo.Id_etario = discapacitado.Id_etario;
            modelo.Id_tipodiscapacidad = discapacitado.Id_tipodiscapacidad;
            modelo.Diagnostico = discapacitado.Diagnostico;
            modelo.Id_certificado = discapacitado.Id_certificado;
            modelo.Id_escolaridad = discapacitado.Id_escolaridad;
            modelo.Id_actividad = discapacitado.Id_actividad;
            modelo.Email = discapacitado.Email;
            modelo.Direccion = discapacitado.Direccion;
            modelo.Id_zona = discapacitado.Id_zona;
            modelo.Id_comuna = discapacitado.Id_comuna;
            modelo.Id_barrio = discapacitado.Id_barrio;
            modelo.Id_vereda = discapacitado.Id_vereda;
            modelo.Numero_celular = discapacitado.Numero_celular;
            modelo.Numero_fijo = discapacitado.Numero_fijo;
            modelo.Id_eps = discapacitado.Id_eps;
            modelo.Id_regimen = discapacitado.Id_regimen;
            modelo.Id_sisben = discapacitado.Id_sisben;
            modelo.Id_enfoquetransversal = discapacitado.Id_enfoquetransversal;
            modelo.Id_enfoqueetnico = discapacitado.Id_enfoqueetnico;
            modelo.Usuario_registra = discapacitado.Usuario_registra;
            modelo.Fecha_registro = discapacitado.Fecha_registro;
            modelo.Usuario_modifica = discapacitado.Usuario_modifica;
            modelo.Fecha_modifica = discapacitado.Fecha_modifica;
            modelo.Activo = discapacitado.Activo;
            /* Fin Castea propiedades de Discapacitado a DiscapacitadoCreacionViewModel */
            modelo.Generos = await ObtenerGeneros(modelo.Id_discapacitado);
            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(modelo.Id_discapacitado);
            modelo.Etarios = await ObtenerEtarios(modelo.Id_discapacitado);
            modelo.TiposDiscapacidad = await ObtenerTiposDiscapacidad(modelo.Id_discapacitado);
            modelo.Certificados = await ObtenerCertificadosDiscapacidad(modelo.Id_discapacitado);
            modelo.Escolaridades = await ObtenerEscolaridades(modelo.Id_discapacitado);
            modelo.Actividades = await ObtenerActividades(modelo.Id_discapacitado);
            modelo.Zonas = await ObtenerZonas(modelo.Id_discapacitado);
            modelo.Comunas = await ObtenerComunas(modelo.Id_discapacitado);
            modelo.Barrios = await ObtenerBarriosPorComuna(modelo.Id_comuna);
            modelo.Veredas = await ObtenerVeredas(modelo.Id_discapacitado);
            modelo.Epss = await ObtenerEPSs(modelo.Id_discapacitado);
            modelo.Regimenes = await ObtenerRegimenes(modelo.Id_discapacitado);
            modelo.Sisbens = await ObtenerSisbens(modelo.Id_discapacitado);
            modelo.EnfoquesTransversales = await ObtenerEnfoquesTransversales(modelo.Id_discapacitado);
            modelo.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(modelo.Id_discapacitado);

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Editar(DiscapacitadoCreacionViewModel discapacitadoVM)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitadoVM.Id_discapacitado);

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var genero = await repositorioGeneros.ObtenerPorId(discapacitadoVM.Id_genero);
            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(discapacitadoVM.Id_tipodocumento);
            var etario = await repositorioEtarios.ObtenerPorId(discapacitadoVM.Id_etario);
            var tipoDiscapacidad = await repositorioTiposdeDiscapacidad.ObtenerPorId(discapacitadoVM.Id_tipodiscapacidad);
            var certificado = await repositorioCertificadosdeDiscapacidad.ObtenerPorId(discapacitadoVM.Id_certificado);
            var escolaridad = await repositorioEscolaridades.ObtenerPorId(discapacitadoVM.Id_escolaridad);
            var actividad = await repositorioActividades.ObtenerPorId(discapacitadoVM.Id_actividad);
            var zona = await repositorioZonas.ObtenerPorId(discapacitadoVM.Id_zona);
            var comuna = await repositorioComunas.ObtenerPorId(discapacitadoVM.Id_comuna);
            var barrio = await repositorioBarrios.ObtenerPorId(discapacitadoVM.Id_barrio);
            var vereda = await repositorioVeredas.ObtenerPorId(discapacitadoVM.Id_vereda);
            var eps = await repositorioEPSs.ObtenerPorId(discapacitadoVM.Id_eps);
            var regimen = await repositorioRegimenes.ObtenerPorId(discapacitadoVM.Id_regimen);
            var sisben = await repositorioSisbens.ObtenerPorId(discapacitadoVM.Id_sisben);
            var enfoqueTransversal = await repositorioEnfoquesTransversales.ObtenerPorId(discapacitadoVM.Id_enfoquetransversal);
            var enfoqueEtnico = await repositorioEnfoquesEtnicos.ObtenerPorId(discapacitadoVM.Id_enfoqueetnico);

            if (genero is null || tipoDocumento is null || etario is null || tipoDiscapacidad is null || certificado is null
                || escolaridad is null || actividad is null || zona is null || comuna is null || barrio is null
                || vereda is null || eps is null || regimen is null || sisben is null
                || enfoqueTransversal is null || enfoqueEtnico is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                return View(discapacitadoVM);
            }

            discapacitadoVM.Nombre_completo = UtilityFunctions.NombreCompleto(discapacitadoVM.Primer_nombre, discapacitadoVM.Segundo_nombre,
                discapacitadoVM.Primer_apellido, discapacitadoVM.Segundo_apellido);

            discapacitadoVM.Usuario_modifica = repositorioUsuarios.ObtenerUsuarioId();
            discapacitadoVM.Fecha_modifica = DateTime.Now;

            if (discapacitadoVM.Numero_documento != discapacitado.Numero_documento)
            {
                var yaExisteCuidador = await repositorioDiscapacitados.Existe(discapacitadoVM.Numero_documento);

                if (yaExisteCuidador)
                {
                    discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                    discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                    ModelState.AddModelError(nameof(discapacitadoVM.Numero_documento),
                        $"El Número de Documento: {discapacitadoVM.Numero_documento} ya existe... verifique!");

                    return View(discapacitadoVM);
                }
            }

            DateTime fechaActual = DateTime.Now.Date;

            if (discapacitadoVM.Fecha_nacimiento is not null)
            {
                if (Convert.ToDateTime(discapacitadoVM.Fecha_nacimiento) >= fechaActual)
                {
                    discapacitadoVM.Generos = await ObtenerGeneros(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDocumentos = await ObtenerTiposDeDocumentos(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Etarios = await ObtenerEtarios(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.TiposDiscapacidad = await ObtenerTiposDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Certificados = await ObtenerCertificadosDiscapacidad(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Escolaridades = await ObtenerEscolaridades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Actividades = await ObtenerActividades(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Zonas = await ObtenerZonas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Comunas = await ObtenerComunas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Barrios = await ObtenerBarriosPorComuna(discapacitadoVM.Id_comuna);
                    discapacitadoVM.Veredas = await ObtenerVeredas(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Epss = await ObtenerEPSs(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Regimenes = await ObtenerRegimenes(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.Sisbens = await ObtenerSisbens(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesTransversales = await ObtenerEnfoquesTransversales(discapacitadoVM.Id_discapacitado);
                    discapacitadoVM.EnfoquesEtnicos = await ObtenerEnfoquesEtnicos(discapacitadoVM.Id_discapacitado);

                    ModelState.AddModelError(nameof(discapacitadoVM.Fecha_nacimiento),
                        $"La fecha de nacimiento: {discapacitadoVM.Fecha_nacimiento} no puede ser igual o superior a la fecha actual... verifique!");
                    return View(discapacitadoVM);
                }
            }

            await repositorioDiscapacitados.Actualizar(discapacitadoVM);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(id);

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(discapacitado);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarDiscapacitado(Discapacitado discapacitado)
        {
            if (discapacitado is null)
            {
                return RedirectToAction("No encontrado", "Home");
            }

            if (discapacitado.Id_discapacitado == 1)
            {
                discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitado.Id_discapacitado);
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Borrar", discapacitado);
            }


            var cuentaRegistrosDiscapacitadoSolicitudes = await repositorioSolicitudes.TieneRegistrosDiscapacitado(
                discapacitado.Id_discapacitado);

            if (cuentaRegistrosDiscapacitadoSolicitudes > 0)
            {
                discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitado.Id_discapacitado);
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Borrar", discapacitado);
            }

            Discapacitado_Log discapacitado_Log = new Discapacitado_Log();
            discapacitado_Log.Id_discapacitado = discapacitado.Id_discapacitado;
            discapacitado_Log.Usuario_borra = repositorioUsuarios.ObtenerUsuarioId();
            discapacitado_Log.Fecha_borrado = DateTime.Now;

            await repositorioDiscapacitados.Borrar(discapacitado);

            int idDiscapacitadoLogAActualizar = 0;

            try
            {
                idDiscapacitadoLogAActualizar = await repositorioDiscapacitadosLog.ObtenerPorIdDiscapacitado(
                    discapacitado_Log.Id_discapacitado);
                if (idDiscapacitadoLogAActualizar > 0)
                {
                    discapacitado_Log.Id_discapacitado_log = idDiscapacitadoLogAActualizar;
                }
            }
            catch (Exception e)
            {
                discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitado.Id_discapacitado);

                if (discapacitado is null)
                {
                    return RedirectToAction("No encontrado", "Home");
                }

                ModelState.AddModelError("ErrorInterno",
                    "No se pudo realizar el proceso de actualización de datos!");
                return View(discapacitado);
            }

            await repositorioDiscapacitadosLog.Actualizar(discapacitado_Log);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var discapacitado = await repositorioDiscapacitados.ObtenerPorId(id);

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(discapacitado);
        }

        [HttpPost]
        public async Task<IActionResult> InactivarDiscapacitado(Discapacitado discapacitado)
        {
            discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitado.Id_discapacitado);

            if (discapacitado is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (discapacitado.Id_discapacitado == 1)
            {
                discapacitado = await repositorioDiscapacitados.ObtenerPorId(discapacitado.Id_discapacitado);
                ModelState.AddModelError("ErrorInactivar",
                    "No se puede inactivar el registro, se encontraron Solicitudes asociadas... verifique!");
                return View("Inactivar", discapacitado);
            }

            await repositorioDiscapacitados.Inactivar(discapacitado);
            return RedirectToAction("Index");
        }

        /* Métodos AJAX para llenar listado de barrios en vistas Crear y Editar */
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> GetBarriosList(int Id_comuna)
        {
            var barrios = await ObtenerBarriosPorComuna(Id_comuna);
            return Json(barrios);
        }

        /* Métodos para llenado de listados */
        private async Task<IEnumerable<SelectListItem>> ObtenerGeneros(int id)
        {
            var generos = await repositorioGeneros.ObtenerGeneros();
            var generosActivos = generos.Where(x => x.Activo == true);

            if (id == 0)
            {
                return generosActivos.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Genero.ToString()));
            }
            else
            {
                return generos.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Genero.ToString()));
            }
        }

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

        private async Task<IEnumerable<SelectListItem>> ObtenerEtarios(int id)
        {
            var etarios = await repositorioEtarios.ObtenerEtarios();
            var etariosActivos = etarios.Where(x => x.Activo == true);

            if (id == 0)
            {
                return etariosActivos.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Etario.ToString()));
            }
            else
            {
                return etarios.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Etario.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerTiposDiscapacidad(int id)
        {
            var tiposDiscapacidad = await repositorioTiposdeDiscapacidad.ObtenerTiposdeDiscapacidad();
            var tiposDiscapacidadActivos = tiposDiscapacidad.Where(x => x.Activo == true);

            if (id == 0)
            {
                return tiposDiscapacidadActivos.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Tipodiscapacidad.ToString()));
            }
            else
            {
                return tiposDiscapacidad.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Tipodiscapacidad.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerCertificadosDiscapacidad(int id)
        {
            var certificadosDiscapacidad = await repositorioCertificadosdeDiscapacidad.ObtenerCertificados();
            var certificadosDiscapacidadActivos = certificadosDiscapacidad.Where(x => x.Activo == true);

            if (id == 0)
            {
                return certificadosDiscapacidadActivos.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Certificado.ToString()));
            }
            else
            {
                return certificadosDiscapacidad.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Certificado.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerEscolaridades(int id)
        {
            var escolaridades = await repositorioEscolaridades.ObtenerEscolaridades();
            var escolaridadesActivas = escolaridades.Where(x => x.Activo == true);

            if (id == 0)
            {
                return escolaridadesActivas.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Escolaridad.ToString()));
            }
            else
            {
                return escolaridades.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Escolaridad.ToString()));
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

        private async Task<IEnumerable<SelectListItem>> ObtenerZonas(int id)
        {
            var zonas = await repositorioZonas.ObtenerZonas();
            var zonasActivas = zonas.Where(x => x.Activo == true);

            if (id == 0)
            {
                return zonasActivas.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Zona.ToString()));
            }
            else
            {
                return zonas.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Zona.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerComunas(int id)
        {
            var comunas = await repositorioComunas.ObtenerComunas();
            var comunasActivas = comunas.Where(x => x.Activo == true);

            if (id == 0)
            {
                return comunasActivas.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Comuna.ToString()));
            }
            else
            {
                return comunas.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Comuna.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerBarrios(int id)
        {
            var barrios = await repositorioBarrios.ObtenerBarrios();
            var barriosActivos = barrios.Where(x => x.Activo == true);

            if (id == 0)
            {
                return barriosActivos.Select(
                    x => new SelectListItem(x.Descripcion, x.Id_barrio.ToString()));
            }
            else
            {
                return barrios.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_barrio.ToString()));
            }
        }

        //private async Task<IEnumerable<SelectListItem>> ObtenerBarriosPorComuna(int idComuna)
        //{
        //    var barrios = await repositorioBarrios.ObtenerBarriosPorComuna(idComuna);
        //    var barriosActivos = barrios.Where(x => x.Activo == true);
        //    return barriosActivos.Select(
        //                        x => new SelectListItem(x.Descripcion, x.Id_barrio.ToString()));
        //}
        private async Task<IEnumerable<SelectListItem>> ObtenerBarriosPorComuna(int idComuna)
        {
            var barrios = await repositorioBarrios.ObtenerBarriosPorComuna(idComuna);
            var barriosActivos = barrios.Where(x => x.Activo == true);

            if (idComuna == 0)
            {
                return barriosActivos.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_barrio.ToString()));
            }
            else
            {
                return barrios.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_barrio.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerVeredas(int id)
        {
            var veredas = await repositorioVeredas.ObtenerVeredas();
            var veredasActivas = veredas.Where(x => x.Activo == true);

            if (id == 0)
            {
                return veredasActivas.Select(
                                    x => new SelectListItem(x.Descripcion, x.Id_Vereda.ToString()));
            }
            else
            {
                return veredas.Select(
                                x => new SelectListItem(x.Descripcion, x.Id_Vereda.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerEPSs(int id)
        {
            var epss = await repositorioEPSs.ObtenerEPSs();
            var epssActivas = epss.Where(x => x.Activo == true);

            if (id == 0)
            {
                return epssActivas.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Eps.ToString()));
            }
            else
            {
                return epss.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Eps.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerRegimenes(int id)
        {
            var regimenes = await repositorioRegimenes.ObtenerRegimenes();
            var regimenesActivos = regimenes.Where(x => x.Activo == true);

            if (id == 0)
            {
                return regimenesActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Regimen.ToString()));
            }
            else
            {
                return regimenes.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Regimen.ToString()));
            }
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerSisbens(int id)
        {
            var sisbenss = await repositorioSisbens.ObtenerSisbens();
            var sisbenssActivos = sisbenss.Where(x => x.Activo == true);

            if (id == 0)
            {
                return sisbenssActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Sisben.ToString()));
            }
            else
            {
                return sisbenss.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_Sisben.ToString()));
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