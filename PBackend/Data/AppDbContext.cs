using Microsoft.EntityFrameworkCore;
using PBackend.Entities;

namespace PBackend.Data
{
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="AppDbContext"/>.
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Obtiene o establece el conjunto de entidades de marcas de autos.
        /// </summary>
        public DbSet<MarcaAuto> MarcasAutos { get; set; }


        /// <summary>
        /// Configura el modelo de EF Core y aplica el data seeding inicial.
        /// </summary>
        /// <param name="modelBuilder">Constructor de modelos utilizado para configurar las entidades.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // seed de datos iniciales para la tabla de marcas de autos
            modelBuilder.Entity<MarcaAuto>().HasData(
                new MarcaAuto { Id = 1, Nombre = "Toyota" },
                new MarcaAuto { Id = 2, Nombre = "Ford" },
                new MarcaAuto { Id = 3, Nombre = "Chevrolet" }
            );
        }
    }
}
