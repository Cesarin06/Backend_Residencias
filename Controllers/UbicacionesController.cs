using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Data;
using InventarioAPI.Models;
using InventarioAPI.DTOs;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UbicacionesController : ControllerBase
    {
        private readonly InventarioContext _context;

        public UbicacionesController(InventarioContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/ubicaciones
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UbicacionDTO>>> GetUbicaciones()
        {
            var ubicaciones = await _context.Ubicaciones
                .Select(u => new UbicacionDTO
                {
                    ubicacion_id = u.ubicacion_id,
                    nombre = u.nombre,
                    descripcion = u.descripcion
                })
                .ToListAsync();

            return Ok(ubicaciones);
        }

        // =========================================
        // GET: api/ubicaciones/5
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<UbicacionDTO>> GetUbicacion(int id)
        {
            var ubicacion = await _context.Ubicaciones
                .Where(u => u.ubicacion_id == id)
                .Select(u => new UbicacionDTO
                {
                    ubicacion_id = u.ubicacion_id,
                    nombre = u.nombre,
                    descripcion = u.descripcion
                })
                .FirstOrDefaultAsync();

            if (ubicacion == null)
            {
                return NotFound();
            }

            return Ok(ubicacion);
        }
    }
}