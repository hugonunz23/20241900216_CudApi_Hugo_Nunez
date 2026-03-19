namespace CudApi_Hugo_Nuñez.Data
{
    using Microsoft.EntityFrameworkCore;
    using CudApi_Hugo_Nuñez.Models;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Elemento> Elementos { get; set; }
    }
}
