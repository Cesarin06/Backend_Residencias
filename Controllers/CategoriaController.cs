using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Data;
using InventarioAPI.Models;
using InventarioAPI.DTOs;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/categorias")]
    public class CategoriaController : ControllerBase
    {
        private readonly InventarioContext _context;

        public CategoriaController(InventarioContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/categoria
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategorias()
        {
            var categorias = await _context.Categorias
                .Select(c => new CategoriaDTO
                {
                    categoria_id = c.categoria_id,
                    nombre = c.nombre,
                    descripcion = c.descripcion
                })
                .ToListAsync();

            return Ok(categorias);
        }

        // =========================================
        // GET: api/categoria/5
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias
                .Where(c => c.categoria_id == id)
                .Select(c => new CategoriaDTO
                {
                    categoria_id = c.categoria_id,
                    nombre = c.nombre,
                    descripcion = c.descripcion
                })
                .FirstOrDefaultAsync();

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada" });

            return Ok(categoria);
        }

        // =========================================
        // POST: api/categoria
        // =========================================
        [HttpPost]
        public async Task<ActionResult> CreateCategoria([FromBody] CrearCategoriaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.nombre))
                return BadRequest(new { mensaje = "El nombre es obligatorio" });

            var categoria = new Categoria
            {
                nombre = dto.nombre,
                descripcion = dto.descripcion
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            var categoriaDTO = new CategoriaDTO
            {
                categoria_id = categoria.categoria_id,
                nombre = categoria.nombre,
                descripcion = categoria.descripcion
            };

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.categoria_id }, categoriaDTO);
        }

        // =========================================
        // PUT: api/categoria/5
        // =========================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategoria(int id, [FromBody] ActualizarCategoriaDTO dto)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada" });

            if (string.IsNullOrWhiteSpace(dto.nombre))
                return BadRequest(new { mensaje = "El nombre es obligatorio" });

            categoria.nombre = dto.nombre;
            categoria.descripcion = dto.descripcion;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Categoría actualizada correctamente" });
        }

        // =========================================
        // DELETE: api/categoria/5
        // =========================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada" });

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Categoría eliminada correctamente" });
        }
    }
}