using AppStore.Models.Domain;
using AppStore.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppStore.Controllers
{
    [Authorize]
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public IActionResult CategoriasList()
        {
            var categoriaList = _categoriaService.ListAll();
            return View(categoriaList);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Categoria categoria)
        {
            if (ModelState.IsValid is false)
            {
                return View(categoria);
            }
            bool result = _categoriaService.Add(categoria);
            if (result)
            {
                TempData["SuccessMessage"] = "Categoria agregada con exito!!!";
                return RedirectToAction(nameof(CategoriasList));
            }
            TempData["ErrorMessage"] = "Error al tratar de guardar la categoría";
            return View(categoria);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            Categoria categoria = _categoriaService.GetById(id);
            if (categoria is null)
            {
                TempData["ErrorMessage"] = "La categoría no existe favor seleciconar otra";
                return RedirectToAction(nameof(CategoriasList));
            }
            return View(categoria);
        }

        [HttpPost]
        public IActionResult Update(Categoria categoria)
        {
            if (ModelState.IsValid is false)
            {
                return View(categoria);
            }
            bool result = _categoriaService.Update(categoria);
            if (result)
            {
                TempData["SuccessMessage"] = "Categoria actualizada con exito!!!";
                return RedirectToAction(nameof(CategoriasList));
            }
            TempData["ErrorMessage"] = "Error al actualizar la categoría";
            return View(categoria);
        }
    }
}