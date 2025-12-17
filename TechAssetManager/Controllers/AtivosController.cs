using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using TechAssetManager.Models;
using TechAssetManager.Services;

namespace TechAssetManager.Controllers
{
    public class AtivosController : Controller
    {
        private readonly IAtivoService _ativoService;

        public AtivosController(IAtivoService ativoService)
        {
            _ativoService = ativoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ativos = await _ativoService.GetAllAtivos();
            return View(ativos);
        }

        private async Task CarregarCategoriasAsync()
        {
            var categorias = await _ativoService.GetCategoriasAsync();
            ViewBag.Categorias = categorias
                .OrderBy(c => c.Nome)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nome
                })
                .ToList();
        }

        [HttpGet]
        public async Task<IActionResult> CreateAtivo()
        {
            await CarregarCategoriasAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAtivo(Ativo ativo)
        {
            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return View(ativo);
            }

            await _ativoService.AddAtivo(ativo);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditAtivo(int id)
        {
            var ativo = await _ativoService.GetAtivoById(id);
            if (ativo == null) return NotFound();

            await CarregarCategoriasAsync();
            return View(ativo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAtivo(int id, Ativo ativo)
        {
            if (id != ativo.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await CarregarCategoriasAsync();
                return View(ativo);
            }

            await _ativoService.UpdateAtivo(ativo);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAtivo(int id)
        {
            var ativo = await _ativoService.GetAtivoById(id);
            if (ativo == null) return NotFound();
            return View(ativo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ativoService.DeleteAtivo(id);
            return RedirectToAction("Index");
        }
    }
}
