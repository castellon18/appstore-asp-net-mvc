using AppStore.Models.Domain;
using AppStore.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppStore.Controllers
{
    [Authorize]
    public class LibrosController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly IFileService _fileService;
        private readonly ICategoriaService _categoriaService;

        public LibrosController(ILibroService libroService, IFileService fileService, ICategoriaService categoriaService)
        {
            _libroService = libroService;
            _fileService = fileService;
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public IActionResult Add()
        {
            Libro libro = new()
            {
                CategoriasList = _categoriaService.List().Select(c => new SelectListItem
                {
                    Text = c.Nombre,
                    Value = c.Id.ToString()
                })
            };
            return View(libro);
        }

        [HttpPost]
        public IActionResult Add(Libro libro)
        {
            libro.CategoriasList = _categoriaService.List().Select(c => new SelectListItem
            {
                Text = c.Nombre,
                Value = c.Id.ToString()
            });
            if (ModelState.IsValid is false)
            {
                return View(libro);
            }
            if (libro.ImageFile is not null)
            {
                Tuple<int, string> result = _fileService.SaveImage(libro.ImageFile);
                if (result.Item1 == 0)
                {
                    TempData["ErrorMessage"] = "La imagen no se pudo gurdar exitosamente";
                    return View(libro);
                }
                string imageName = result.Item2;
                libro.Imagen = imageName;
            }
            bool resultLibro = _libroService.Add(libro);
            if (resultLibro)
            {
                TempData["SuccessMessage"] = "El libro fue agregado exitosamente!!!";
                return RedirectToAction(nameof(LibrosList));
            }
            TempData["ErrorMessage"] = "Error al agregar el nuevo libro";
            return View(libro);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var libro = _libroService.GetById(id);
            var categoriasDeLibro = _libroService.GetCategoriaByLibroId(id);
            var multiSelectListCategorias = new MultiSelectList(_categoriaService.List(), "Id", "Nombre", categoriasDeLibro);
            libro.MultiCategoriasList = multiSelectListCategorias;
            return View(libro);
        }

        [HttpPost]
        public IActionResult Update(Libro libro)
        {
            List<int> categoriasDeLibro = _libroService.GetCategoriaByLibroId(libro.Id);
            var multiSelectListCategorias = new MultiSelectList(_categoriaService.List(), "Id", "Nombre", categoriasDeLibro);
            libro.MultiCategoriasList = multiSelectListCategorias;
            if (ModelState.IsValid is false)
            {
                return View(libro);
            }
            if (libro.ImageFile is not null)
            {
                Tuple<int, string> fileResultado = _fileService.SaveImage(libro.ImageFile);
                if (fileResultado.Item1 == 0)
                {
                    TempData["ErrorMessage"] = "La imagen no fue gurdada";
                    return View(libro);
                }
                string imageName = fileResultado.Item2;
                libro.Imagen = imageName;
            }
            bool resultUpdate = _libroService.Update(libro);
            if (resultUpdate is false)
            {
                TempData["ErrorMessage"] = "Error, no se pudo actualizar el libro";
                return View(libro);
            }
            TempData["SuccessMessage"] = "Se actualizo, exitosamente el libro";
            return RedirectToAction(nameof(LibrosList));
        }

        [HttpGet]
        public IActionResult LibrosList()
        {
            var libros = _libroService.List();
            return View(libros);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _libroService.Delete(id);
            return RedirectToAction(nameof(LibrosList));
        }
    }
}