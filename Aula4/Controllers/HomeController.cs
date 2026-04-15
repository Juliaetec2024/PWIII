using System.Diagnostics;
using Aula4.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aula4.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Exemplo()
        {
            return View();
        }

        public IActionResult ExibirUsuario()
        {
            var usuario = new Usuario { Empresa = "Ihara", Setor = "Agropecuário", Cidade = "Salto", Estado = "SP" };

            return View(usuario);
        }

        public IActionResult ExibirUsuario2()
        {
            var usuario = new Usuario { Empresa = "Acidis", Setor = "Produtos Químicos", Cidade = "Sorocaba", Estado = "SP" };

            return View(usuario);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
