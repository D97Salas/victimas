using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;

namespace WebApoyos.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UserManager<Usuario> userManager;
        private readonly SignInManager<Usuario> signInManager;
        private readonly IRepositorioUsuarios repositorioUsuarios;
        private readonly IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos;
        private readonly IRepositorioRoles repositorioRoles;
        private readonly IRepositorioUsuariosSesion repositorioUsuariosSesion;
        private readonly IRepositorioSolicitudes repositorioSolicitudes;
        private readonly IRepositorioCuidadores repositorioCuidadores;
        private readonly IRepositorioDiscapacitados repositorioDiscapacitados;
        private readonly IRepositorioUsuariosLog repositorioUsuariosLog;

        public UsuariosController(UserManager<Usuario> userManager, SignInManager<Usuario> signInManager,
            IRepositorioUsuarios repositorioUsuarios, IRepositorioTiposdeDocumentos repositorioTiposDeDocumentos,
            IRepositorioRoles repositorioRoles, IRepositorioUsuariosSesion repositorioUsuariosSesion, 
            IRepositorioSolicitudes repositorioSolicitudes, IRepositorioCuidadores repositorioCuidadores,
            IRepositorioDiscapacitados repositorioDiscapacitados, IRepositorioUsuariosLog repositorioUsuariosLog)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.repositorioUsuarios = repositorioUsuarios;
            this.repositorioTiposDeDocumentos = repositorioTiposDeDocumentos;
            this.repositorioRoles = repositorioRoles;
            this.repositorioUsuariosSesion = repositorioUsuariosSesion;
            this.repositorioSolicitudes = repositorioSolicitudes;
            this.repositorioCuidadores = repositorioCuidadores;
            this.repositorioDiscapacitados = repositorioDiscapacitados;
            this.repositorioUsuariosLog = repositorioUsuariosLog;
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Index(PaginacionViewModel paginacionViewModel,
            string searchString = null, string searchString2 = null)
        {
            var listaUsuarios = new List<Usuario>();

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

                    var totalUsuarios2 = await repositorioUsuarios.Contar();
                    listaUsuarios = (List<Usuario>)await repositorioUsuarios.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Usuario>
                    {
                        Elementos = listaUsuarios,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalUsuarios2,
                        BaseURL = "/Usuarios/Index"
                    };

                    return View(respuestaVM2);
                }

                listaUsuarios = (List<Usuario>)await repositorioUsuarios.ObtenerPorNombresOApellidosUsuario(
                    paginacionViewModel, nombreOApellidoABuscar);

                var totalUsuarios3 = await repositorioUsuarios.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Usuario>
                {
                    Elementos = listaUsuarios,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalUsuarios3,
                    BaseURL = "/Usuarios/Index"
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

                    var totalUsuarios2 = await repositorioUsuarios.Contar();
                    listaUsuarios = (List<Usuario>)await repositorioUsuarios.Obtener(paginacionViewModel);
                    var respuestaVM2 = new PaginacionRespuesta<Usuario>
                    {
                        Elementos = listaUsuarios,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalUsuarios2,
                        BaseURL = "/Usuarios/Index"
                    };

                    return View(respuestaVM2);
                }

                listaUsuarios = (List<Usuario>)await repositorioUsuarios.ObtenerPorNumeroDocumentoUsuario(
                    numeroDocumentoABuscar);

                var totalUsuarios3 = await repositorioUsuarios.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Usuario>
                {
                    Elementos = listaUsuarios,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalUsuarios3,
                    BaseURL = "/Usuarios/Index"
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

                    listaUsuarios = (List<Usuario>)await repositorioUsuarios.Obtener(paginacionViewModel);
                    var totalUsuarios2 = await repositorioUsuarios.Contar();
                    var respuestaVM2 = new PaginacionRespuesta<Usuario>
                    {
                        Elementos = listaUsuarios,
                        Pagina = paginacionViewModel.Pagina,
                        RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                        CantidadTotalRecords = totalUsuarios2,
                        BaseURL = "/Usuarios/Index"
                    };

                    return View(respuestaVM2);
                }

                listaUsuarios = (List<Usuario>)await repositorioUsuarios.ObtenerPorNombreOApellidoYPorNumeroDocumentoUsuario(
                    nombreOApellidoABuscar,
                    numeroDocumentoABuscar);

                var totalUsuarios3 = await repositorioUsuarios.Contar();
                var respuestaVM3 = new PaginacionRespuesta<Usuario>
                {
                    Elementos = listaUsuarios,
                    Pagina = paginacionViewModel.Pagina,
                    RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                    CantidadTotalRecords = totalUsuarios3,
                    BaseURL = "/Usuarios/Index"
                };

                return View(respuestaVM3);
            }

            listaUsuarios = (List<Usuario>)await repositorioUsuarios.Obtener(paginacionViewModel);

            var totalUsuarios = await repositorioUsuarios.Contar();
            var respuestaVM = new PaginacionRespuesta<Usuario>
            {
                Elementos = listaUsuarios,
                Pagina = paginacionViewModel.Pagina,
                RecordsPorPagina = paginacionViewModel.RecordsPorPagina,
                CantidadTotalRecords = totalUsuarios,
                BaseURL = "/Usuarios/Index"
            };

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentFilter2"] = searchString2;

            return View(respuestaVM);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new UsuarioCreacionViewModel();

            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(modelo.Id_usuario);
            modelo.Roles = await ObtenerRoles(modelo.Id_usuario);

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Crear(UsuarioCreacionViewModel usuarioCreacionViewModel)
        {
            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(usuarioCreacionViewModel.Id_tipodocumento);
            var rol = await repositorioRoles.ObtenerPorId(usuarioCreacionViewModel.Id_rol);

            if (tipoDocumento is null || rol is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (!ModelState.IsValid)
            {
                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);

                return View(usuarioCreacionViewModel);
            }

            usuarioCreacionViewModel.Nombre_completo = UtilityFunctions.NombreCompleto(usuarioCreacionViewModel.Primer_nombre,
                    usuarioCreacionViewModel.Segundo_nombre, usuarioCreacionViewModel.Primer_apellido,
                    usuarioCreacionViewModel.Segundo_apellido);

            usuarioCreacionViewModel.Usuario_registra = repositorioUsuarios.ObtenerUsuarioId();
            usuarioCreacionViewModel.Fecha_registro = DateTime.Now;
            usuarioCreacionViewModel.Usuario_modifica = usuarioCreacionViewModel.Usuario_registra;
            usuarioCreacionViewModel.Fecha_modifica = usuarioCreacionViewModel.Fecha_registro;

            if (usuarioCreacionViewModel.Id_tipodocumento == 1 || usuarioCreacionViewModel.Id_rol == 1)
            {
                if (usuarioCreacionViewModel.Id_tipodocumento == 1)
                {
                    ModelState.AddModelError(nameof(usuarioCreacionViewModel.Id_tipodocumento),
                        $"Seleccione un valor válido... verifique!");
                }

                if (usuarioCreacionViewModel.Id_rol == 1)
                {
                    ModelState.AddModelError(nameof(usuarioCreacionViewModel.Id_rol),
                        $"Seleccione un valor válido... verifique!");
                }

                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);

                return View(usuarioCreacionViewModel);
            }

            var existeDocumentoUsuario = await repositorioUsuarios.ExisteNumeroDocumento(usuarioCreacionViewModel);

            if (existeDocumentoUsuario)
            {
                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);

                ModelState.AddModelError(nameof(usuarioCreacionViewModel.Numero_documento),
                    $"El Número de Documento: {usuarioCreacionViewModel.Numero_documento} ya existe... verifique!");

                return View(usuarioCreacionViewModel);
            }

            var existeEmailUsuario = await repositorioUsuarios.ExisteEmail(usuarioCreacionViewModel);

            if (existeEmailUsuario)
            {
                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);

                ModelState.AddModelError(nameof(usuarioCreacionViewModel.Email),
                    $"El Email: {usuarioCreacionViewModel.Email} ya existe... verifique!");

                return View(usuarioCreacionViewModel);
            }

            var existeNombreUsuario = await repositorioUsuarios.ExisteNombreUsuario(usuarioCreacionViewModel);

            if (existeNombreUsuario)
            {
                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);

                ModelState.AddModelError(nameof(usuarioCreacionViewModel.Nombre_usuario),
                    $"El Nombre de Usuario: {usuarioCreacionViewModel.Nombre_usuario} ya existe... verifique!");

                return View(usuarioCreacionViewModel);
            }

            var resultado = await userManager.CreateAsync(usuarioCreacionViewModel, password: usuarioCreacionViewModel.Contrasenia);

            if (resultado.Succeeded)
            {
                /*await signInManager.SignInAsync(usuarioCreacionViewModel, isPersistent:true);*/
                return RedirectToAction("Index");
            }
            else
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                usuarioCreacionViewModel.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioCreacionViewModel.Id_usuario);
                usuarioCreacionViewModel.Roles = await ObtenerRoles(usuarioCreacionViewModel.Id_usuario);
                return View(usuarioCreacionViewModel);
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Detalles(int id)
        {
            var usuario = await repositorioUsuarios.ObtenerUsuarioId(id);

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(usuario);
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR,")]
        public async Task<ActionResult> Editar(int id)
        {
            var usuario = await repositorioUsuarios.ObtenerPorIdEditar(id);

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var modelo = new UsuarioCreacionViewModel();

            /* Inicio Castea propiedades de Usuario a UsuarioCreacionViewModel */
            modelo.Id_usuario = usuario.Id_usuario;
            modelo.Primer_nombre = usuario.Primer_nombre;
            modelo.Segundo_nombre = usuario.Segundo_nombre;
            modelo.Primer_apellido = usuario.Primer_apellido;
            modelo.Segundo_apellido = usuario.Segundo_apellido;
            modelo.Nombre_completo = usuario.Nombre_completo;
            modelo.Id_tipodocumento = usuario.Id_tipodocumento;
            modelo.Numero_documento = usuario.Numero_documento;
            modelo.Numero_celular = usuario.Numero_celular;
            modelo.Numero_fijo = usuario.Numero_fijo;
            modelo.Email = usuario.Email;
            modelo.Id_rol = usuario.Id_rol;
            modelo.Nombre_usuario = usuario.Nombre_usuario;
            modelo.Contrasenia = usuario.Contrasenia;
            modelo.Usuario_registra = usuario.Usuario_registra;
            modelo.Fecha_registro = usuario.Fecha_registro;
            modelo.Usuario_modifica = usuario.Usuario_modifica;
            modelo.Fecha_modifica = usuario.Fecha_modifica;
            modelo.Activo = usuario.Activo;
            modelo.Bloqueado = usuario.Bloqueado;
            /* Fin Castea propiedades de Usuario a UsuarioCreacionViewModel */

            modelo.TiposDocumentos = await ObtenerTiposDeDocumentos(modelo.Id_usuario);
            modelo.Roles = await ObtenerRoles(modelo.Id_usuario);

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Editar(UsuarioCreacionViewModel usuarioVM)
        {
            var usuario = await repositorioUsuarios.ObtenerPorIdEditar(usuarioVM.Id_usuario);
            var passOriginal = usuario.Contrasenia;
            var existeDocumentoUsuario = await repositorioUsuarios.ExisteNumeroDocumento(usuarioVM);
            var existeEmailUsuario = await repositorioUsuarios.ExisteEmail(usuarioVM);
            var existeNombreUsuario = await repositorioUsuarios.ExisteNombreUsuario(usuarioVM);

            var nombreUsuario = repositorioUsuarios.ObtenerUsuarioId();

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            var tipoDocumento = await repositorioTiposDeDocumentos.ObtenerPorId(usuarioVM.Id_tipodocumento);
            var rol = await repositorioRoles.ObtenerPorId(usuarioVM.Id_rol);

            if (tipoDocumento is null || rol is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (nombreUsuario == usuario.Nombre_usuario && (usuarioVM.Nombre_usuario != usuario.Nombre_usuario
                || usuarioVM.Id_rol != usuario.Id_rol))
            {
                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                usuarioVM.DeseaCambioPassword = false;

                ModelState.AddModelError(string.Empty,
                    "No se puede actualizar el Nombre de Usuario, Rol, ni la Contraseña desde esta opción... revise!");

                return View(usuarioVM);
            }

            if (usuarioVM.DeseaCambioPassword)
            {
                if (nombreUsuario == usuario.Nombre_usuario)
                {
                    usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                    usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                    usuarioVM.DeseaCambioPassword = false;

                    ModelState.AddModelError(string.Empty,
                        "No se puede actualizar el Nombre de Usuario, Rol, ni la Contraseña desde esta opción... revise!");

                    ModelState.AddModelError(nameof(usuarioVM.Nombre_usuario),
                        $"No se puede actualizar la contraseña desde esta opción... verifique!");

                    return View(usuarioVM);
                }

                if (!string.IsNullOrEmpty(usuarioVM.Contrasenia))
                {
                    if (!ModelState.IsValid)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    // Genera el token de restablecimiento
                    string resetToken = await userManager.GeneratePasswordResetTokenAsync(usuario);

                    // Prepara campos de usuario
                    usuario.Primer_nombre = usuarioVM.Primer_nombre;
                    usuario.Segundo_nombre = usuarioVM.Segundo_nombre;
                    usuario.Primer_apellido = usuarioVM.Primer_apellido;
                    usuario.Segundo_apellido = usuarioVM.Segundo_apellido;
                    usuario.Nombre_completo = UtilityFunctions.NombreCompleto(usuarioVM.Primer_nombre,
                        usuarioVM.Segundo_nombre, usuarioVM.Primer_apellido, usuarioVM.Segundo_apellido);
                    usuario.Id_tipodocumento = usuarioVM.Id_tipodocumento;
                    usuario.Numero_documento = usuarioVM.Numero_documento;
                    usuario.Numero_celular = usuarioVM.Numero_celular;
                    usuario.Numero_fijo = usuarioVM.Numero_fijo;
                    usuario.Email = usuarioVM.Email;
                    usuario.Id_rol = usuarioVM.Id_rol;
                    usuario.Nombre_usuario = usuarioVM.Nombre_usuario;

                    if (usuarioVM.Id_tipodocumento == 1 || usuarioVM.Id_rol == 1)
                    {
                        if (usuarioVM.Id_tipodocumento == 1)
                        {
                            ModelState.AddModelError(nameof(usuarioVM.Id_tipodocumento),
                                $"Seleccione un valor válido... verifique!");
                        }

                        if (usuarioVM.Id_rol == 1)
                        {
                            ModelState.AddModelError(nameof(usuarioVM.Id_rol),
                                $"Seleccione un valor válido... verifique!");
                        }

                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    if (existeDocumentoUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Numero_documento),
                            $"El Número de Documento: {usuarioVM.Numero_documento} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;
                        return View(usuarioVM);
                    }

                    if (existeEmailUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Email),
                            $"El Email: {usuarioVM.Email} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;
                        return View(usuarioVM);
                    }

                    if (existeNombreUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Nombre_usuario),
                            $"El Nombre de Usuario: {usuarioVM.Nombre_usuario} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    // Usa el token para restablecer la contraseña
                    var result = await userManager.ResetPasswordAsync(usuario, resetToken, usuarioVM.Contrasenia);

                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }

                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Contrasenia),
                            $"Debe digitar una contraseña válida... verifique!");

                        usuarioVM.DeseaCambioPassword = false;
                        return View(usuarioVM);
                    }
                    else
                    {
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    // Prepara campos de usuario
                    usuario.Primer_nombre = usuarioVM.Primer_nombre;
                    usuario.Segundo_nombre = usuarioVM.Segundo_nombre;
                    usuario.Primer_apellido = usuarioVM.Primer_apellido;
                    usuario.Segundo_apellido = usuarioVM.Segundo_apellido;
                    usuario.Nombre_completo = UtilityFunctions.NombreCompleto(usuarioVM.Primer_nombre,
                        usuarioVM.Segundo_nombre, usuarioVM.Primer_apellido, usuarioVM.Segundo_apellido);
                    usuario.Id_tipodocumento = usuarioVM.Id_tipodocumento;
                    usuario.Numero_documento = usuarioVM.Numero_documento;
                    usuario.Numero_celular = usuarioVM.Numero_celular;
                    usuario.Numero_fijo = usuarioVM.Numero_fijo;
                    usuario.Email = usuarioVM.Email;
                    usuario.Id_rol = usuarioVM.Id_rol;
                    usuario.Nombre_usuario = usuarioVM.Nombre_usuario;
                    usuario.Contrasenia = passOriginal;

                    if (!ModelState.IsValid)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    if (usuarioVM.Id_tipodocumento == 1 || usuarioVM.Id_rol == 1)
                    {
                        if (usuarioVM.Id_tipodocumento == 1)
                        {
                            ModelState.AddModelError(nameof(usuarioVM.Id_tipodocumento),
                                $"Seleccione un valor válido... verifique!");
                        }

                        if (usuarioVM.Id_rol == 1)
                        {
                            ModelState.AddModelError(nameof(usuarioVM.Id_rol),
                                $"Seleccione un valor válido... verifique!");
                        }

                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    if (existeDocumentoUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Numero_documento),
                            $"El Número de Documento: {usuarioVM.Numero_documento} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    if (existeEmailUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Email),
                            $"El Email: {usuarioVM.Email} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    if (existeNombreUsuario)
                    {
                        usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                        usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                        ModelState.AddModelError(nameof(usuarioVM.Nombre_usuario),
                            $"El Nombre de Usuario: {usuarioVM.Nombre_usuario} ya existe... verifique!");

                        usuarioVM.DeseaCambioPassword = false;

                        return View(usuarioVM);
                    }

                    await repositorioUsuarios.Actualizar(usuario);
                    return RedirectToAction("Index");
                }
            }
            // Prepara campos de usuario
            usuario.Primer_nombre = usuarioVM.Primer_nombre;
            usuario.Segundo_nombre = usuarioVM.Segundo_nombre;
            usuario.Primer_apellido = usuarioVM.Primer_apellido;
            usuario.Segundo_apellido = usuarioVM.Segundo_apellido;
            usuario.Nombre_completo = UtilityFunctions.NombreCompleto(usuarioVM.Primer_nombre,
                usuarioVM.Segundo_nombre, usuarioVM.Primer_apellido, usuarioVM.Segundo_apellido);
            usuario.Id_tipodocumento = usuarioVM.Id_tipodocumento;
            usuario.Numero_documento = usuarioVM.Numero_documento;
            usuario.Numero_celular = usuarioVM.Numero_celular;
            usuario.Numero_fijo = usuarioVM.Numero_fijo;
            usuario.Email = usuarioVM.Email;
            usuario.Id_rol = usuarioVM.Id_rol;
            usuario.Nombre_usuario = usuarioVM.Nombre_usuario;

            if (string.IsNullOrEmpty(usuarioVM.Contrasenia))
            {
                ModelState.Remove("Contrasenia");
            }

            usuarioVM.Contrasenia = passOriginal;
            usuario.Contrasenia = usuarioVM.Contrasenia;

            if (!ModelState.IsValid)
            {
                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                usuarioVM.DeseaCambioPassword = false;

                return View(usuarioVM);
            }

            if (usuarioVM.Id_tipodocumento == 1 || usuarioVM.Id_rol == 1)
            {
                if (usuarioVM.Id_tipodocumento == 1)
                {
                    ModelState.AddModelError(nameof(usuarioVM.Id_tipodocumento),
                        $"Seleccione un valor válido... verifique!");
                }

                if (usuarioVM.Id_rol == 1)
                {
                    ModelState.AddModelError(nameof(usuarioVM.Id_rol),
                        $"Seleccione un valor válido... verifique!");
                }

                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);
                usuarioVM.DeseaCambioPassword = false;

                return View(usuarioVM);
            }

            if (existeDocumentoUsuario)
            {
                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                ModelState.AddModelError(nameof(usuarioVM.Numero_documento),
                    $"El Número de Documento: {usuarioVM.Numero_documento} ya existe... verifique!");

                usuarioVM.DeseaCambioPassword = false;

                return View(usuarioVM);
            }

            if (existeEmailUsuario)
            {
                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                ModelState.AddModelError(nameof(usuarioVM.Email),
                    $"El Email: {usuarioVM.Email} ya existe... verifique!");

                usuarioVM.DeseaCambioPassword = false;

                return View(usuarioVM);
            }

            if (existeNombreUsuario)
            {
                usuarioVM.TiposDocumentos = await ObtenerTiposDeDocumentos(usuarioVM.Id_usuario);
                usuarioVM.Roles = await ObtenerRoles(usuarioVM.Id_usuario);

                ModelState.AddModelError(nameof(usuarioVM.Nombre_usuario),
                    $"El Nombre de Usuario: {usuarioVM.Nombre_usuario} ya existe... verifique!");

                usuarioVM.DeseaCambioPassword = false;

                return View(usuarioVM);
            }

            await repositorioUsuarios.Actualizar(usuario);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Borrar(int id)
        {
            var usuario = await repositorioUsuarios.ObtenerUsuarioId(id);

            if (usuario is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            return View(usuario);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> BorrarUsuario(Usuario usuario)
        {
            var usuarioBorrar = await repositorioUsuarios.ObtenerUsuarioId(usuario.Id_usuario);

            if (usuarioBorrar is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (usuarioBorrar.Id_usuario == 1)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el Usuario, se encontraron registros asociados... verifique!");
                return View("Borrar", usuarioBorrar);
            }

            var cuentaRegistrosUsuarioSolicitudes = await repositorioSolicitudes.TieneRegistrosUsuarioID(
                usuarioBorrar.Nombre_usuario);

            if (cuentaRegistrosUsuarioSolicitudes > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el Usuario, se encontraron registros asociados... verifique!");
                return View("Borrar", usuarioBorrar);
            }

            var cuentaRegistrosUsuarioCuidadores = await repositorioCuidadores.TieneRegistrosUsuarioID(
                usuarioBorrar.Nombre_usuario);

            if (cuentaRegistrosUsuarioCuidadores > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el Usuario, se encontraron registros asociados... verifique!");
                return View("Borrar", usuarioBorrar);
            }

            var cuentaRegistrosUsuarioDiscapacitados = await repositorioDiscapacitados.TieneRegistrosUsuarioID(
                usuarioBorrar.Nombre_usuario);

            if (cuentaRegistrosUsuarioDiscapacitados > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el Usuario, se encontraron registros asociados... verifique!");
                return View("Borrar", usuarioBorrar);
            }

            var cuentaRegistrosUsuarioUsuarios = await repositorioUsuarios.TieneRegistrosUsuarioID(
                usuarioBorrar.Nombre_usuario);

            if (cuentaRegistrosUsuarioUsuarios > 0)
            {
                ModelState.AddModelError("ErrorBorrarRegistrosAsociados",
                    "No se puede eliminar el Usuario, se encontraron registros asociados... verifique!");
                return View("Borrar", usuarioBorrar);
            }

            Usuario_Log usuario_Log = new Usuario_Log();
            usuario_Log.Id_usuario = usuarioBorrar.Id_usuario;
            usuario_Log.Usuario_borra = repositorioUsuarios.ObtenerUsuarioId();
            usuario_Log.Fecha_borrado = DateTime.Now;

            await repositorioUsuarios.Borrar(usuarioBorrar);

            int idUsuarioLogAActualizar = 0;

            try
            {
                idUsuarioLogAActualizar = await repositorioUsuariosLog.ObtenerPorIdUsuario(usuario_Log.Id_usuario);
                if (idUsuarioLogAActualizar > 0)
                {
                    usuario_Log.Id_Usuario_Log = idUsuarioLogAActualizar;
                }
            }
            catch (Exception e)
            {
                usuarioBorrar = await repositorioUsuarios.ObtenerUsuarioId(usuario.Id_usuario);

                if (usuarioBorrar is null)
                {
                    return RedirectToAction("No encontrado", "Home");
                }

                ModelState.AddModelError("ErrorInterno",
                    "No se pudo realizar el proceso de actualización de datos!");
                return View(usuarioBorrar);
            }

            await repositorioUsuariosLog.Actualizar(usuario_Log);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<ActionResult> Inactivar(int id)
        {
            var usuarioInactivar = await repositorioUsuarios.ObtenerUsuarioId(id);

            if (usuarioInactivar is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }
            return View(usuarioInactivar);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> InactivarUsuario(Usuario usuario)
        {
            var usuarioInactivar = await repositorioUsuarios.ObtenerUsuarioId(usuario.Id_usuario);

            if (usuarioInactivar is null)
            {
                return RedirectToAction("NoEncontrado", "Home");
            }

            if (usuarioInactivar.Id_usuario == 1)
            {
                ModelState.AddModelError("ErrorInactivar",
                    "No se puede inactivar el Usuario Administrador... verifique!");
                return View("Inactivar", usuarioInactivar);
            }

            await repositorioUsuarios.Inactivar(usuarioInactivar);
            return RedirectToAction("Index");
        }

        /* Método para Login */
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado = await signInManager.PasswordSignInAsync(model.Nombre_usuario, model.Contrasenia,
                model.Recuerdame, lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                var usuario = await repositorioUsuarios.BuscarUsuarioPorNombreUsuario(model.Nombre_usuario);
                var rolUsuario = await repositorioRoles.ObtenerPorId(usuario.Id_rol);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Role, rolUsuario.Descripcion)
                };

                await signInManager.SignInWithClaimsAsync(usuario, model.Recuerdame, claims);

                /* Crea registro en tbl usuario_sesion para seguimiento */
                Usuario_Sesion usuario_Sesion = new Usuario_Sesion();
                usuario_Sesion.Id_usuario = usuario.Id_usuario;
                usuario_Sesion.Nombre_Usuario = usuario.Nombre_usuario;
                usuario_Sesion.Fecha_Iniciosesion = DateTime.Now;
                usuario_Sesion.Fecha_Finsesion = null;
                usuario_Sesion.Sesion_Valida = true;
                usuario_Sesion.Activo = true;
                await repositorioUsuariosSesion.Crear(usuario_Sesion);
                /* Crea registro en tbl usuario_sesion para seguimiento */

                return RedirectToAction("Index", "Home");
            }
            else
            {
                /* Crea registro en tbl usuario_sesion para seguimiento */
                Usuario_Sesion usuario_Sesion = new Usuario_Sesion();
                usuario_Sesion.Id_usuario = 0;
                usuario_Sesion.Nombre_Usuario = model.Nombre_usuario;
                usuario_Sesion.Fecha_Iniciosesion = DateTime.Now;
                usuario_Sesion.Fecha_Finsesion = usuario_Sesion.Fecha_Iniciosesion;
                usuario_Sesion.Sesion_Valida = false;
                usuario_Sesion.Activo = true;
                await repositorioUsuariosSesion.Crear(usuario_Sesion);
                /* Crea registro en tbl usuario_sesion para seguimiento */

                ModelState.AddModelError(string.Empty, "Usuario no válido o Contraseña incorrecta... revise!");
                return View(model);
            }
        }

        [HttpGet]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public IActionResult CambiarContrasenia()
        {
            CambioPassWordViewModel cambioPassWordViewModel = new CambioPassWordViewModel();
            return View(cambioPassWordViewModel);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> CambiarContrasenia(CambioPassWordViewModel cambioPassWordViewModel)
        {
            var usuario = await userManager.GetUserAsync(User);
            var rolUsuario = await repositorioRoles.ObtenerPorId(usuario.Id_rol);

            if (usuario == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(cambioPassWordViewModel);
            }

            var isPasswordCorrect = await userManager.CheckPasswordAsync(usuario, cambioPassWordViewModel.ContraseniaActual);
            if (!isPasswordCorrect)
            {
                ModelState.AddModelError(string.Empty, "La contraseña actual es incorrecta... verifique!");
                return View(cambioPassWordViewModel);
            }

            if (cambioPassWordViewModel.ContraseniaActual == cambioPassWordViewModel.ContraseniaNueva)
            {
                ModelState.AddModelError(string.Empty, "La nueva contraseña no puede ser igual a la anterior... verifique!");
                return View(cambioPassWordViewModel);
            }

            var result = await userManager.ChangePasswordAsync(usuario, cambioPassWordViewModel.ContraseniaActual,
                cambioPassWordViewModel.ContraseniaNueva);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(cambioPassWordViewModel);
            }

            await signInManager.RefreshSignInAsync(usuario);
            var principal = await signInManager.CreateUserPrincipalAsync(usuario);
            ((ClaimsIdentity)principal.Identity).AddClaim(new Claim(ClaimTypes.Role, rolUsuario.Descripcion));
            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal);

            return View("CambiarContraseniaConfirmacion");
        }

        /* Método para Logout */
        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public async Task<IActionResult> Logout()
        {
            var currentUser = await userManager.GetUserAsync(User);
            var idUsuario = currentUser.Id_usuario;

            if (idUsuario == 0)
            {
                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                /* Actualiza Usuario_sesion, con fecha de fin de sesión */
                var idUsuarioSesion = await repositorioUsuariosSesion.ObtenerPorIdUsuarioSesion(idUsuario);
                var usuarioSesion = await repositorioUsuariosSesion.ObtenerPorId(idUsuarioSesion);
                usuarioSesion.Fecha_Finsesion = DateTime.Now;
                await repositorioUsuariosSesion.Actualizar(usuarioSesion);
                /* Actualiza Usuario_sesion, con fecha de fin de sesión */

                await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                return RedirectToAction("Index", "Home");
            }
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

        private async Task<IEnumerable<SelectListItem>> ObtenerRoles(int id)
        {
            var roles = await repositorioRoles.ObtenerRoles();
            var rolesActivos = roles.Where(x => x.Activo == true);

            if (id == 0)
            {
                return rolesActivos.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_rol.ToString()));
            }
            else
            {
                return roles.Select(
                        x => new SelectListItem(x.Descripcion, x.Id_rol.ToString()));
            }
        }
    }
}
