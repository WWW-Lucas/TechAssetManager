using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechAssetManager.Models;
using TechAssetManager.Services;

namespace TechAssetManager.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categorias = await _categoriaService.GetAllCategorias();
            return View(categorias);
        }


        [HttpGet]
        public IActionResult CreateCategoria()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategoria(Categoria categoria)
        {
            if (!ModelState.IsValid)
            {
                return View(categoria);
            }

            await _categoriaService.AddCategoria(categoria);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditCategoria(int id)
        {
            var categoria = await _categoriaService.GetCategoriasById(id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategoria(int id, Categoria categoria)
        {
            if (id != categoria.Id) return BadRequest();
            if (!ModelState.IsValid) return View(categoria);

            await _categoriaService.UpdateCategoria(categoria);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _categoriaService.GetCategoriasById(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _categoriaService.DeleteCategoria(id);
            return RedirectToAction("Index");
        }
    }
}
