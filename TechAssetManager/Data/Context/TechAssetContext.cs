using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using TechAssetManager.Models;

namespace TechAssetManager.Data.Context
{
    public class TechAssetContext : DbContext
    {

        public TechAssetContext(DbContextOptions<TechAssetContext> options) : base(options)
        {

        }
        public DbSet<Ativo> Ativos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

    }
}


