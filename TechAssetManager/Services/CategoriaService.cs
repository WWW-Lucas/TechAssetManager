using Microsoft.EntityFrameworkCore;
using TechAssetManager.Data.Context;
using TechAssetManager.Models;
using TechAssetManager.Repositories.Interfaces;

namespace TechAssetManager.Services
{
    public class CategoriaService : ICategoriaService
    {

        private readonly IGenericRepository<Categoria> _categoriaRepository;
        public CategoriaService(TechAssetContext context, IGenericRepository<Categoria> categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;

        }


        public async Task AddCategoria(Categoria categoria)
        {
            await _categoriaRepository.AddAsync(categoria);
        }

        public async Task DeleteCategoria(int id)
        {
            await _categoriaRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Categoria>> GetAllCategorias()
        {
            return await _categoriaRepository.GetAllAsync();
        }

        public async Task<Categoria> GetCategoriasById(int id)
        {
            return await _categoriaRepository.GetByIdAsync(id);
        }

        public async Task UpdateCategoria(Categoria categoria)
        {
            await _categoriaRepository.UpdateAsync(categoria);
        }
    }
}
