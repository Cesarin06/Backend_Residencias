using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Data;
using InventarioAPI.Models;
using InventarioAPI.DTOs;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosArticuloController : ControllerBase
    {
        private readonly InventarioContext _context;

        public EstadosArticuloController(InventarioContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/estadosarticulo
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadoArticuloDTO>>> GetEstadosArticulo()
        {
            var estados = await _context.EstadosArticulo
                .Select(e => new EstadoArticuloDTO
                {
                    estado_articulo_id = e.estado_articulo_id,
                    nombre = e.nombre,
                    descripcion = e.descripcion
                })
                .ToListAsync();

            return Ok(estados);
        }

        // =========================================
        // GET: api/estadosarticulo/5
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<EstadoArticuloDTO>> GetEstadoArticulo(int id)
        {
            var estado = await _context.EstadosArticulo
                .Where(e => e.estado_articulo_id == id)
                .Select(e => new EstadoArticuloDTO
                {
                    estado_articulo_id = e.estado_articulo_id,
                    nombre = e.nombre,
                    descripcion = e.descripcion
                })
                .FirstOrDefaultAsync();

            if (estado == null)
            {
                return NotFound();
            }

            return Ok(estado);
        }
    }
}