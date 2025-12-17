using TechAssetManager.Models;

namespace TechAssetManager.Services
{
    public interface IAtivoService
    {
        Task<IEnumerable<Categoria>> GetCategoriasAsync();
        Task<IEnumerable<Ativo>> GetAllAtivos();
        Task<Ativo> GetAtivoById(int id);
        Task AddAtivo(Ativo ativo);
        Task UpdateAtivo(Ativo ativo);
        Task DeleteAtivo(int id);

    }
}
