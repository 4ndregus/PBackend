using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PBackend.Data;
using PBackend.Entities;

namespace PBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MarcasAutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="MarcasAutosController"/>.
        /// </summary>
        /// <param name="context"></param>
        public MarcasAutosController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todas las marcas de autos.
        /// </summary>
        /// <returns>Una colección de la entidad MarcaAuto envuelta en un resultado http.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MarcaAuto>>> Get()
        {
            var marcasAutos = await _context.MarcasAutos.ToListAsync();
            return Ok(marcasAutos);
        }
    }
}
