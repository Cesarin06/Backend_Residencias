using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Data;
using InventarioAPI.Models;
using InventarioAPI.DTOs;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentosController : ControllerBase
    {
        private readonly InventarioContext _context;

        public DepartamentosController(InventarioContext context)
        {
            _context = context;
        }

        // =========================================
        // GET: api/departamentos
        // =========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartamentoDTO>>> GetDepartamentos()
        {
            var departamentos = await _context.Departamentos
                .Select(d => new DepartamentoDTO
                {
                    departamento_id = d.departamento_id,
                    nombre = d.nombre,
                    descripcion = d.descripcion
                })
                .ToListAsync();

            return Ok(departamentos);
        }

        // =========================================
        // GET: api/departamentos/5
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartamentoDTO>> GetDepartamento(int id)
        {
            var departamento = await _context.Departamentos
                .Where(d => d.departamento_id == id)
                .Select(d => new DepartamentoDTO
                {
                    departamento_id = d.departamento_id,
                    nombre = d.nombre,
                    descripcion = d.descripcion
                })
                .FirstOrDefaultAsync();

            if (departamento == null)
            {
                return NotFound();
            }

            return Ok(departamento);
        }
    }
}