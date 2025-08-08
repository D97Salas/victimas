using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApoyos.Models;

namespace WebApoyos.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public IActionResult NoEncontrado()
        {
            return View();
        }

        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Authorize(Roles = "ADMINISTRADOR, PROCESOS, CONSULTAS")]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
