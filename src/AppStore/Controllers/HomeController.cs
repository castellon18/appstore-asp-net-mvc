using AppStore.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ILibroService _libroService;

        public HomeController(ILogger<HomeController> logger, ILibroService libroService)
        {
            _logger = logger;
            _libroService = libroService;
        }

        [HttpGet]
        public IActionResult Index(string term = "", int currentPage = 1)
        {
            var libros = _libroService.List(term, true, currentPage);
            return View(libros);
        }

        [HttpGet]
        public IActionResult LibroDetail(int id)
        {
            var libro = _libroService.GetById(id);
            return View(libro);
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }
    }
}

