using Microsoft.EntityFrameworkCore;
using TechAssetManager.Data.Context;
using TechAssetManager.Models;
using TechAssetManager.Repositories.Interfaces;

namespace TechAssetManager.Services
{
    public class AtivoService : IAtivoService
    {
        private readonly TechAssetContext _context;
        private readonly IGenericRepository<Ativo> _ativoRepository;
        public AtivoService(TechAssetContext context,IGenericRepository<Ativo> ativoRepository)
        {
            _ativoRepository = ativoRepository;
            _context = context;
        }


        public async Task<IEnumerable<Categoria>> GetCategoriasAsync()
        {
            return await _context.Categorias.ToListAsync(); // ou _context.Categorias.ToListAsync();
        }

        public async Task AddAtivo(Ativo ativo)
        {
            await _ativoRepository.AddAsync(ativo);
        }

        public async Task DeleteAtivo(int id)
        {
            await _ativoRepository.DeleteAsync(id);
        }


    public async Task<IEnumerable<Ativo>> GetAllAtivos()
        {
            return await _context.Ativos
                .Include(a => a.Categoria)
                .ToListAsync();
        }
        

        public async Task<Ativo> GetAtivoById(int id)
        {
            return await _ativoRepository.GetByIdAsync(id);
        }

        public async Task UpdateAtivo(Ativo ativo)
        {
            await _ativoRepository.UpdateAsync(ativo);
        }
    }
}

