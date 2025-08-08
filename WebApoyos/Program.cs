using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using WebApoyos.Models;
using WebApoyos.Models.Entities;
using WebApoyos.Services;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

/* Pol�tica para requerir autenticaci�n de usuarios a nivel general */
var politicaUsuariosAutenticados = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

// Add services to the container.
builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add(new AuthorizeFilter(politicaUsuariosAutenticados));
});


/* Permitir tama�os mayores al predeterminado en Net Core  - a nivel general*/
builder.WebHost.ConfigureKestrel(opciones =>
{
    //512 MB
    opciones.Limits.MaxRequestBodySize = 512 * 1024 * 1024;
});

/* Permitir tama�os mayores al predeterminado en Net Core  - Local por acci�n*/
builder.Services.Configure<FormOptions>(opciones =>
{
    //512 MB
    opciones.MultipartBodyLengthLimit = 512 * 1024 * 1024;
});

// Configuraci�n de Automapper */
builder.Services.AddAutoMapper(typeof(Program));

/* datos de connectionstring*/
builder.Services.AddTransient<IRepositorioActividades, RepositorioActividades>();
builder.Services.AddTransient<IRepositorioBarrios, RepositorioBarrios>();
builder.Services.AddTransient<IRepositorioCertificadosdeDiscapacidad, RepositorioCertificadosdeDiscapacidad>();
builder.Services.AddTransient<IRepositorioComunas, RepositorioComunas>();
builder.Services.AddTransient<IRepositorioCuidadores, RepositorioCuidadores>();
builder.Services.AddTransient<IRepositorioCuidadoresLog, RepositorioCuidadoresLog>();
builder.Services.AddTransient<IRepositorioDiscapacitados, RepositorioDiscapacitados>();
builder.Services.AddTransient<IRepositorioDiscapacitadosLog, RepositorioDiscapacitadosLog>();
builder.Services.AddTransient<IRepositorioEnfoquesEtnicos, RepositorioEnfoquesEtnicos>();
builder.Services.AddTransient<IRepositorioEnfoquesTransversales, RepositorioEnfoquesTransversales>();
builder.Services.AddTransient<IRepositorioEPSs, RepositorioEPSs>();
builder.Services.AddTransient<IRepositorioEscolaridades, RepositorioEscolaridades>();
builder.Services.AddTransient<IRepositorioEstadosdeSolicitud, RepositorioEstadosdeSolicitud>();
builder.Services.AddTransient<IRepositorioEtarios, RepositorioEtarios>();
builder.Services.AddTransient<IRepositorioGeneros, RepositorioGeneros>();
builder.Services.AddTransient<IRepositorioParentescos, RepositorioParentescos>();
builder.Services.AddTransient<IRepositorioProductosdeApoyo, RepositorioProductosdeApoyo>();
builder.Services.AddTransient<IRepositorioRegimenes, RepositorioRegimenes>();
builder.Services.AddTransient<IRepositorioRoles, RepositorioRoles>();
builder.Services.AddTransient<IRepositorioSisbens, RepositorioSisbens>();
builder.Services.AddTransient<IRepositorioSolicitudes, RepositorioSolicitudes>();
builder.Services.AddTransient<IRepositorioSolicitudesLog, RepositorioSolicitudesLog>();
builder.Services.AddTransient<IRepositorioTiposdeDiscapacidad, RepositorioTiposdeDiscapacidad>();
builder.Services.AddTransient<IRepositorioTiposdeDocumentos, RepositorioTiposdeDocumentos>();
builder.Services.AddTransient<IRepositorioUsuarios, RepositorioUsuarios>();
builder.Services.AddTransient<IRepositorioUsuariosLog, RepositorioUsuariosLog>();
builder.Services.AddTransient<IRepositorioUsuariosSesion, RepositorioUsuariosSesion>();
builder.Services.AddTransient<IRepositorioVeredas, RepositorioVeredas>();
builder.Services.AddTransient<IRepositorioZonas, RepositorioZonas>();

builder.Services.AddTransient<IObtenerSabanaDeDatos, ObtenerSabanaDeDatos>();

/********************************************************************/
/* Configura Servicios de Identity para Usuarios */
builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<IUserStore<Usuario>, UsuarioStore>();
builder.Services.AddTransient<SignInManager<Usuario>>();
builder.Services.AddIdentityCore<Usuario>(opciones =>
{
    opciones.Password.RequiredLength = 8;
    opciones.Password.RequireDigit = true;
    opciones.Password.RequireLowercase = true;
    opciones.Password.RequireUppercase = true;
    opciones.Password.RequireNonAlphanumeric = true;
}).AddErrorDescriber<MensajesErrorIdentity>()
  .AddDefaultTokenProviders()
  .AddTokenProvider<DataProtectorTokenProvider<Usuario>>(TokenOptions.DefaultProvider);

builder.Services.AddAuthentication(opciones =>
{
    opciones.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    opciones.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
    opciones.DefaultSignOutScheme = IdentityConstants.ApplicationScheme;
}).AddCookie(IdentityConstants.ApplicationScheme, opciones =>
{
    opciones.LoginPath = "/usuarios/login";
    opciones.ExpireTimeSpan = TimeSpan.FromMinutes(25);
    opciones.AccessDeniedPath = "/Home/Privacy";
});

/********************************************************************/
builder.Services.Configure<MyAppSettings>(builder.Configuration.GetSection("MySettings"));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

/* Habilita Autenticaci�n de usuarios, luego de configuraci�n de cookies de usuario */
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuarios}/{action=Login}/{id?}");

await CrearUsuarioDePruebaAsync(app);

app.Run();

// Función para crear usuario de prueba
async Task CrearUsuarioDePruebaAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

    string email = "prueba@correo.com";
    string password = "Prueba123!";

    var usuarioExistente = await userManager.FindByEmailAsync(email);

    if (usuarioExistente == null)
    {
        var nuevoUsuario = new Usuario
        {
            Primer_nombre = "Prueba",
            Segundo_nombre = "De",
            Primer_apellido = "Sistema",
            Segundo_apellido = "Test",
            Nombre_completo = "Prueba De Sistema Test",
            Id_tipodocumento = 3, // CÉDULA DE CIUDADANÍA
            Numero_documento = "1234567890",
            Numero_celular = "3001234567",
            Numero_fijo = "6011234567",
            Email = email,
            Id_rol = 2, // ADMINISTRADOR
            Nombre_usuario = "pruebas",
            Usuario_registra = "sistema",
            Fecha_registro = DateTime.Now,
            Activo = true,
            Bloqueado = false
        };

        var resultado = await userManager.CreateAsync(nuevoUsuario, password);

        if (resultado.Succeeded)
        {
            Console.WriteLine("✅ Usuario de prueba creado con éxito.");
        }
        else
        {
            Console.WriteLine("❌ Error al crear usuario:");
            foreach (var error in resultado.Errors)
            {
                Console.WriteLine($"- {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine("Ya existe un usuario con ese correo.");
    }
}