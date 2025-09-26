using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppStore.Models.Domain
{
    public class DatabseContext : IdentityDbContext<ApplicationUser>
    {
        public DatabseContext(DbContextOptions<DatabseContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Libro>()
                    .HasMany(l => l.CategoriaRelationList)
                    .WithMany(c => c.LibroRelationList)
                    .UsingEntity<LibroCategoria>(
                        j => j
                            .HasOne(lc => lc.Categoria)
                            .WithMany(c => c.LibroCategoriaRelationList)
                            .HasForeignKey(lc => lc.CategoriaId),
                        j => j
                            .HasOne(lc => lc.Libro)
                            .WithMany(l => l.LibroCategoriaRelationList)
                            .HasForeignKey(lc => lc.LibroId),
                        j =>
                        {
                            j.HasKey(t => new { t.LibroId, t.CategoriaId });
                            j.ToTable("LibroCategoria");
                        }
                    );
        }


        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<LibroCategoria> LibroCategorias { get; set; }
    }
}