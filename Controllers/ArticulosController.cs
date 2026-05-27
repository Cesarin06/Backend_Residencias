using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Data;
using InventarioAPI.Models;
using InventarioAPI.DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ArticulosController : ControllerBase
    {
        private readonly InventarioContext _context;
        private readonly ILogger<ArticulosController> _logger;

        public ArticulosController(InventarioContext context, ILogger<ArticulosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private bool PuedeAccederArticuloDepartamento(int departamentoId)
        {
            var rolId = User.FindFirst("RolId")?.Value;
            var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;

            if (rolId == "3")
            {
                return true;
            }

            return int.TryParse(departamentoIdClaim, out var usuarioDepartamentoId)
                && usuarioDepartamentoId == departamentoId;
        }

        // =========================================
        // GET: api/articulos/buscar?query=texto
        // =========================================
        [HttpGet("buscar")]
        [ProducesResponseType(typeof(IEnumerable<ArticuloDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ArticuloDTO>>> BuscarArticulos([FromQuery] string? query)
        {
            try
            {
                // Obtener departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                var queryBase = _context.Articulos
                    .Include(a => a.Categoria)
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Ubicacion)
                    .Include(a => a.Departamento)
                    .Where(a => a.departamento_id == departamentoId);

                if (!string.IsNullOrWhiteSpace(query))
                {
                    queryBase = queryBase.Where(a =>
                        a.nombre.Contains(query) ||
                        a.Categoria!.nombre.Contains(query) ||
                        a.EstadoArticulo!.nombre.Contains(query));
                }

                var articulos = await queryBase
                    .Select(a => new ArticuloDTO
                    {
                        articulo_id = a.articulo_id,
                        nombre = a.nombre,
                        descripcion = a.descripcion,
                        numero_serie = a.numero_serie,
                        categoria = a.Categoria!.nombre,
                        estado = a.EstadoArticulo!.nombre,
                        ubicacion = a.Ubicacion!.nombre,
                        departamento = a.Departamento!.nombre,
                        fecha_registro = a.fecha_registro,
                        cantidad = a.cantidad
                    })
                    .ToListAsync();

                return Ok(articulos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al buscar artículos: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al buscar los artículos" });
            }
        }

        // =========================================
        // GET: api/articulos/5
        // =========================================
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ArticuloDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArticuloDTO>> GetArticulo(int id)
        {
            try
            {
                var articulo = await _context.Articulos
                    .Include(a => a.Categoria)
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Ubicacion)
                    .Include(a => a.Departamento)
                    .Where(a => a.articulo_id == id)
                    .Select(a => new ArticuloDTO
                    {
                        articulo_id = a.articulo_id,
                        nombre = a.nombre,
                        descripcion = a.descripcion,
                        numero_serie = a.numero_serie,
                        categoria = a.Categoria!.nombre,
                        estado = a.EstadoArticulo!.nombre,
                        ubicacion = a.Ubicacion!.nombre,
                        departamento = a.Departamento!.nombre,
                        fecha_registro = a.fecha_registro,
                        cantidad = a.cantidad
                    })
                    .FirstOrDefaultAsync();

                if (articulo == null)
                {
                    return NotFound(new { mensaje = "Artículo no encontrado" });
                }

                return Ok(articulo);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener artículo {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al obtener el artículo" });
            }
        }

        // =========================================
        // POST: api/articulos
        // =========================================
        [HttpPost]
        [Authorize(Policy = "AdminOrHigher")]
        [ProducesResponseType(typeof(ArticuloDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ArticuloDTO>> PostArticulo([FromBody] CrearArticuloDTO articuloDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return BadRequest(new { mensaje = string.Join(", ", errores) });
                }

                // Obtener departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                // Asignar estado por defecto "Activo" si no se proporciona
                int estadoArticuloId;
                if (articuloDto.estado_articulo_id.HasValue)
                {
                    estadoArticuloId = articuloDto.estado_articulo_id.Value;
                }
                else
                {
                    // Buscar el estado "Activo" en la base de datos
                    var estadoActivo = await _context.EstadosArticulo
                        .FirstOrDefaultAsync(e => e.nombre == "Activo");
                    if (estadoActivo == null)
                    {
                        return BadRequest(new { mensaje = "No se encontró el estado 'Activo' en la base de datos" });
                    }
                    estadoArticuloId = estadoActivo.estado_articulo_id;
                }

                // Cantidad por defecto es 1
                int cantidad = articuloDto.cantidad > 0 ? articuloDto.cantidad : 1;

                // Crear un solo artículo con la cantidad especificada
                var articulo = new Articulo
                {
                    nombre = articuloDto.nombre,
                    descripcion = articuloDto.descripcion,
                    numero_serie = articuloDto.numero_serie,
                    categoria_id = articuloDto.categoria_id,
                    estado_articulo_id = estadoArticuloId,
                    ubicacion_id = articuloDto.ubicacion_id,
                    departamento_id = departamentoId,
                    cantidad = cantidad,
                    fecha_registro = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local)
                };

                _context.Articulos.Add(articulo);
                await _context.SaveChangesAsync();

                // Crear movimiento de tipo "Dado de Alta" automáticamente
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(usuarioIdClaim) && int.TryParse(usuarioIdClaim, out var usuarioId))
                {
                    var movimiento = new MovimientoInventario
                    {
                        articulo_id = articulo.articulo_id,
                        usuario_id = usuarioId,
                        tipo_movimiento = "Dado de Alta",
                        fecha_movimiento = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local),
                        observaciones = "Registro inicial del activo",
                        cantidad = cantidad,
                        stock_resultante = cantidad,
                        estado_movimiento = "Completado"
                    };
                    _context.MovimientosInventario.Add(movimiento);
                    await _context.SaveChangesAsync();
                }

                _logger.LogInformation($"Se creó el artículo '{articuloDto.nombre}' con cantidad {cantidad} por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                // Retornar el DTO del artículo creado
                var articuloCreado = await GetArticulo(articulo.articulo_id);
                return CreatedAtAction(nameof(GetArticulo), new { id = articulo.articulo_id }, articuloCreado.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al crear artículo: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al crear el artículo" });
            }
        }

        // =========================================
        // PUT: api/articulos/5
        // =========================================
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOrHigher")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutArticulo(int id, [FromBody] ActualizarArticuloDTO articuloDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return BadRequest(new { mensaje = string.Join(", ", errores) });
                }

                var articulo = await _context.Articulos.FindAsync(id);
                if (articulo == null)
                {
                    return NotFound(new { mensaje = "Artículo no encontrado" });
                }

                // Verificar que el artículo pertenece al departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                if (articulo.departamento_id != departamentoId)
                {
                    return Forbid();
                }

                articulo.nombre = articuloDto.nombre;
                articulo.descripcion = articuloDto.descripcion;
                articulo.numero_serie = articuloDto.numero_serie;
                articulo.categoria_id = articuloDto.categoria_id;

                // Solo actualizar estado_articulo_id si se proporciona
                if (articuloDto.estado_articulo_id.HasValue)
                {
                    articulo.estado_articulo_id = articuloDto.estado_articulo_id.Value;
                }

                // Solo actualizar ubicacion_id si se proporciona
                if (articuloDto.ubicacion_id.HasValue)
                {
                    articulo.ubicacion_id = articuloDto.ubicacion_id.Value;
                }

                // Solo actualizar cantidad si se proporciona
                if (articuloDto.cantidad.HasValue)
                {
                    articulo.cantidad = articuloDto.cantidad.Value;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Artículo actualizado: {articulo.nombre} por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al actualizar artículo {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al actualizar el artículo" });
            }
        }

        // =========================================
        // DELETE: api/articulos/5
        // =========================================
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminNivel2")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteArticulo(int id)
        {
            try
            {
                var articulo = await _context.Articulos.FindAsync(id);
                if (articulo == null)
                {
                    return NotFound(new { mensaje = "Artículo no encontrado" });
                }

                // Verificar que el artículo pertenece al departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                if (articulo.departamento_id != departamentoId)
                {
                    return Forbid();
                }

                // Verificar movimientos del artículo: solo se puede eliminar si solo tiene "Dado de Alta"
                var movimientos = await _context.MovimientosInventario
                    .Where(m => m.articulo_id == id)
                    .ToListAsync();

                if (movimientos.Count > 1)
                {
                    return BadRequest(new { mensaje = "No se puede eliminar el artículo porque tiene movimientos registrados además del registro inicial" });
                }

                if (movimientos.Count == 1 && movimientos[0].tipo_movimiento != "Dado de Alta")
                {
                    return BadRequest(new { mensaje = "No se puede eliminar el artículo porque tiene movimientos registrados" });
                }

                // Eliminar el movimiento de "Dado de Alta" si existe
                if (movimientos.Count == 1)
                {
                    _context.MovimientosInventario.Remove(movimientos[0]);
                }

                _context.Articulos.Remove(articulo);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Artículo eliminado: {articulo.nombre} por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al eliminar artículo {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al eliminar el artículo" });
            }
        }
    }
}