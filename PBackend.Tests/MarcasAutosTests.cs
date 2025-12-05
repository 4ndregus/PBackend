namespace PBackend.Tests
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using PBackend.Controllers;
    using PBackend.Data;
    using PBackend.Entities;

    /// <summary>
    /// Pruebas unitarias para la entidad MarcaAuto y el controlador MarcasAutosController.
    /// </summary>
    public class MarcasAutosTests
    {
        /// <summary>
        /// Crea un nuevo contexto de datos en memoria para pruebas unitarias.
        /// </summary>
        /// <returns></returns>
        private static AppDbContext CreateInMemoryDbContext()
        {
            // configurar el contexto para usar una bd en memoria
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new AppDbContext(options);

            // aplica el modelo y ejecuta el data seed configurado en OnModelCreating
            context.Database.EnsureCreated();

            return context;
        }

        /// <summary>
        /// Verifica que el contexto de datos aplique correctamente el data seed de la entidad.
        /// </summary>
        [Fact]
        public async Task AppDbContext_ShouldSeedThreeMarcas()
        {
            // arrange, se crea el nuevo contexto en memoria con el seed aplicado
            using var context = CreateInMemoryDbContext();

            // act, se obtienen las marcas de autos
            var marcasAutos = await context.MarcasAutos.ToListAsync();

            // assert, se verifica que existan las tres marcas esperadas
            Assert.Equal(3, marcasAutos.Count);
            Assert.Contains(marcasAutos, m => m.Id == 1 && m.Nombre == "Toyota");
            Assert.Contains(marcasAutos, m => m.Id == 2 && m.Nombre == "Ford");
            Assert.Contains(marcasAutos, m => m.Id == 3 && m.Nombre == "Chevrolet");
        }

        /// <summary>
        /// Verifica que el controlador MarcasAutosController devuelva todas las marcas de autos.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task MarcasAutosController_Get_ReturnsAllMarcas()
        {
            // arrange
            using var context = CreateInMemoryDbContext();
            var controller = new MarcasAutosController(context);

            // act, se llama al endpoint get
            var result = await controller.Get();

            // assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result); // verifica que sea un resultado 200 OK
            var value = Assert.IsAssignableFrom<IEnumerable<MarcaAuto>>(okResult.Value); // verifica que el valor sea una colección de MarcaAuto

            Assert.Equal(3, value.Count());
        }
    }
}
