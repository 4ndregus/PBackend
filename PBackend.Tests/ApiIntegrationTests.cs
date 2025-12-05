namespace PBackend.Tests
{
    using Microsoft.AspNetCore.Mvc.Testing;
    using PBackend.Entities;
    using System.Net.Http.Json;

    /// <summary>
    /// Pruebas de integración básicas que ejercitan el pipeline real de la API.
    /// </summary>
    public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ApiIntegrationTests"/>.
        /// </summary>
        /// <param name="factory">Crea un host de prueba para la aplicación ASP.NET Core.</param>
        public ApiIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // se crea un HttpClient contra la api real de prueba.
            _client = factory.CreateClient();
        }

        /// <summary>
        /// Verifica que el endpoint de marcas de autos responda correctamente y devuelva al menos un elemento
        /// </summary>
        [Fact]
        public async Task Get_MarcasAutos_ReturnsOkAndData()
        {
            // act: se hace una petición http real a la api.
            var response = await _client.GetAsync("/api/MarcasAutos");

            // assert, el código de estado debe ser de la familia 200.
            response.EnsureSuccessStatusCode();

            // se leen las marcas desde el cuerpo de la respuesta.
            var marcas = await response.Content.ReadFromJsonAsync<IEnumerable<MarcaAuto>>();

            Assert.NotNull(marcas); // verifica que no sea nulo
            Assert.NotEmpty(marcas); // verifica que no sea vacío
        }
    }
}
