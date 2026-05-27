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
    public class MovimientosController : ControllerBase
    {
        private readonly InventarioContext _context;
        private readonly ILogger<MovimientosController> _logger;

        public MovimientosController(InventarioContext context, ILogger<MovimientosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // =========================================
        // GET: api/movimientos
        // =========================================
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<MovimientoDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MovimientoDTO>>> GetMovimientos([FromQuery] string? query, [FromQuery] string? tipo)
        {
            try
            {
                // Obtener departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                var queryBase = _context.MovimientosInventario
                    .Include(m => m.Articulo)
                    .Include(m => m.Usuario)
                    .Where(m => m.Articulo!.departamento_id == departamentoId);

                // Filtro por búsqueda
                if (!string.IsNullOrWhiteSpace(query))
                {
                    queryBase = queryBase.Where(m =>
                        m.Articulo!.nombre.Contains(query) ||
                        m.Articulo.numero_serie.Contains(query) ||
                        m.Usuario!.nombre.Contains(query) ||
                        m.observaciones.Contains(query));
                }

                // Filtro por tipo
                if (!string.IsNullOrWhiteSpace(tipo) && tipo != "Todos los tipos")
                {
                    queryBase = queryBase.Where(m => m.tipo_movimiento == tipo);
                }

                var movimientos = await queryBase
                    .OrderByDescending(m => m.fecha_movimiento)
                    .Select(m => new MovimientoDTO
                    {
                        movimiento_id = m.movimiento_id,
                        articulo_id = m.articulo_id,
                        nombre_articulo = m.Articulo!.nombre,
                        numero_inventario = $"INV-{m.Articulo.articulo_id:D6}",
                        usuario_id = m.usuario_id,
                        nombre_usuario = m.Usuario!.nombre,
                        tipo_movimiento = m.tipo_movimiento,
                        fecha_movimiento = m.fecha_movimiento,
                        observaciones = m.observaciones,
                        cantidad = m.cantidad,
                        stock_resultante = m.stock_resultante,
                        estado_movimiento = m.estado_movimiento,
                        estado_activo = m.Articulo.EstadoArticulo!.nombre
                    })
                    .ToListAsync();

                return Ok(movimientos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener movimientos: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al obtener los movimientos" });
            }
        }

        // =========================================
        // GET: api/movimientos/5
        // =========================================
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MovimientoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovimientoDTO>> GetMovimiento(int id)
        {
            try
            {
                var movimiento = await _context.MovimientosInventario
                    .Include(m => m.Articulo)
                    .Include(m => m.Usuario)
                    .Where(m => m.movimiento_id == id)
                    .Select(m => new MovimientoDTO
                    {
                        movimiento_id = m.movimiento_id,
                        articulo_id = m.articulo_id,
                        nombre_articulo = m.Articulo!.nombre,
                        numero_inventario = $"INV-{m.Articulo.articulo_id:D6}",
                        usuario_id = m.usuario_id,
                        nombre_usuario = m.Usuario!.nombre,
                        tipo_movimiento = m.tipo_movimiento,
                        fecha_movimiento = m.fecha_movimiento,
                        observaciones = m.observaciones,
                        cantidad = m.cantidad,
                        stock_resultante = m.stock_resultante,
                        estado_movimiento = m.estado_movimiento,
                        estado_activo = m.Articulo.EstadoArticulo!.nombre
                    })
                    .FirstOrDefaultAsync();

                if (movimiento == null)
                {
                    return NotFound(new { mensaje = "Movimiento no encontrado" });
                }

                return Ok(movimiento);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener movimiento {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al obtener el movimiento" });
            }
        }

        // =========================================
        // POST: api/movimientos
        // =========================================
        [HttpPost]
        [Authorize(Policy = "AdminOrHigher")]
        [ProducesResponseType(typeof(MovimientoDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<MovimientoDTO>> PostMovimiento([FromBody] CrearMovimientoDTO movimientoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return BadRequest(new { mensaje = string.Join(", ", errores) });
                }

                // Obtener usuario autenticado
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(usuarioIdClaim) || !int.TryParse(usuarioIdClaim, out var usuarioId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el usuario autenticado" });
                }

                // Obtener departamento del usuario
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                // Verificar que el artículo existe
                var articulo = await _context.Articulos.FindAsync(movimientoDto.articulo_id);
                if (articulo == null)
                {
                    return BadRequest(new { mensaje = "El artículo seleccionado no existe" });
                }

                // Verificar permisos sobre el departamento del artículo
                var rolId = User.FindFirst("RolId")?.Value;
                if (string.IsNullOrEmpty(rolId) || !int.TryParse(rolId, out var rolIdInt))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el rol del usuario" });
                }

                if (rolIdInt != 3 && articulo.departamento_id != departamentoId)
                {
                    return Forbid();
                }

                // Manejar reasignación
                if (movimientoDto.tipo_movimiento == "Reasignación" && movimientoDto.departamento_destino.HasValue)
                {
                    if (articulo.departamento_id == movimientoDto.departamento_destino.Value)
                    {
                        return BadRequest(new { mensaje = "El activo ya pertenece al departamento de destino" });
                    }

                    // Validar cantidad a reasignar
                    if (movimientoDto.cantidad > articulo.cantidad)
                    {
                        return BadRequest(new { mensaje = $"No se puede reasignar {movimientoDto.cantidad} unidades. El activo solo tiene {articulo.cantidad} unidades disponibles." });
                    }

                    // Crear nuevo activo en el departamento de destino
                    var nuevoArticulo = new Articulo
                    {
                        nombre = articulo.nombre,
                        descripcion = articulo.descripcion,
                        numero_serie = articulo.numero_serie,
                        categoria_id = articulo.categoria_id,
                        estado_articulo_id = articulo.estado_articulo_id,
                        ubicacion_id = articulo.ubicacion_id,
                        departamento_id = movimientoDto.departamento_destino.Value,
                        cantidad = movimientoDto.cantidad,
                        fecha_registro = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local)
                    };

                    _context.Articulos.Add(nuevoArticulo);
                    await _context.SaveChangesAsync();

                    // Reducir cantidad del activo original
                    articulo.cantidad -= movimientoDto.cantidad;

                    // Si la cantidad del original es 0, marcar como "Dado de baja"
                    if (articulo.cantidad == 0)
                    {
                        var estadoBaja = await _context.EstadosArticulo
                            .FirstOrDefaultAsync(e => e.nombre == "Dado de baja");
                        if (estadoBaja != null)
                        {
                            articulo.estado_articulo_id = estadoBaja.estado_articulo_id;
                        }
                    }

                    // Crear movimiento "Dado de Alta" para el nuevo activo en el departamento destino
                    var movimientoAltaDestino = new MovimientoInventario
                    {
                        articulo_id = nuevoArticulo.articulo_id,
                        usuario_id = usuarioId,
                        tipo_movimiento = "Dado de Alta",
                        fecha_movimiento = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local),
                        observaciones = $"Reasignado desde departamento {departamentoId}",
                        cantidad = movimientoDto.cantidad,
                        stock_resultante = movimientoDto.cantidad,
                        estado_movimiento = "Completado"
                    };
                    _context.MovimientosInventario.Add(movimientoAltaDestino);

                    // Actualizar el articulo_id del movimiento actual para que apunte al activo original
                    movimientoDto.articulo_id = articulo.articulo_id;

                    // Actualizar stock_resultante para reflejar la cantidad restante del activo original
                    movimientoDto.stock_resultante = articulo.cantidad;

                    // El movimiento de reasignación se completa inmediatamente
                    movimientoDto.estado_movimiento = "Completado";
                }

                // Manejar cambio de estado
                if (movimientoDto.tipo_movimiento == "Cambio de estado" && movimientoDto.estado_destino.HasValue)
                {
                    // Bloquear cambio de estado si el activo está en "Dado de baja"
                    var estadoBaja = await _context.EstadosArticulo
                        .FirstOrDefaultAsync(e => e.nombre == "Dado de baja");
                    if (estadoBaja != null && articulo.estado_articulo_id == estadoBaja.estado_articulo_id)
                    {
                        return BadRequest(new { mensaje = "No se puede cambiar el estado de un activo que está dado de baja" });
                    }

                    if (articulo.estado_articulo_id == movimientoDto.estado_destino.Value)
                    {
                        return BadRequest(new { mensaje = "El activo ya tiene el estado seleccionado" });
                    }
                    articulo.estado_articulo_id = movimientoDto.estado_destino.Value;
                }

                // Manejar baja: cambiar estado a "Dado de baja"
                if (movimientoDto.tipo_movimiento == "Baja")
                {
                    var estadoBaja = await _context.EstadosArticulo
                        .FirstOrDefaultAsync(e => e.nombre == "Dado de baja");
                    if (estadoBaja == null)
                    {
                        return BadRequest(new { mensaje = "No se encontró el estado 'Dado de baja' en la base de datos" });
                    }
                    articulo.estado_articulo_id = estadoBaja.estado_articulo_id;
                }

                var movimiento = new MovimientoInventario
                {
                    articulo_id = movimientoDto.articulo_id,
                    usuario_id = usuarioId,
                    tipo_movimiento = movimientoDto.tipo_movimiento,
                    fecha_movimiento = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local),
                    observaciones = movimientoDto.observaciones,
                    cantidad = movimientoDto.cantidad,
                    stock_resultante = movimientoDto.stock_resultante,
                    estado_movimiento = movimientoDto.estado_movimiento
                };

                _context.MovimientosInventario.Add(movimiento);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Movimiento creado: {movimiento.movimiento_id} por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                // Retornar DTO
                var resultado = await _context.MovimientosInventario
                    .Include(m => m.Articulo)
                    .Include(m => m.Usuario)
                    .Where(m => m.movimiento_id == movimiento.movimiento_id)
                    .Select(m => new MovimientoDTO
                    {
                        movimiento_id = m.movimiento_id,
                        articulo_id = m.articulo_id,
                        nombre_articulo = m.Articulo!.nombre,
                        numero_inventario = $"INV-{m.Articulo.articulo_id:D6}",
                        usuario_id = m.usuario_id,
                        nombre_usuario = m.Usuario!.nombre,
                        tipo_movimiento = m.tipo_movimiento,
                        fecha_movimiento = m.fecha_movimiento,
                        observaciones = m.observaciones,
                        cantidad = m.cantidad,
                        stock_resultante = m.stock_resultante,
                        estado_movimiento = m.estado_movimiento
                    })
                    .FirstOrDefaultAsync();

                return CreatedAtAction(nameof(GetMovimiento), new { id = movimiento.movimiento_id }, resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al crear movimiento: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al crear el movimiento" });
            }
        }

        // =========================================
        // PUT: api/movimientos/5/estado
        // =========================================
        [HttpPut("{id}/estado")]
        [Authorize(Policy = "AdminOrHigher")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarEstadoMovimiento(int id, [FromBody] ActualizarEstadoMovimientoDTO estadoDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                    return BadRequest(new { mensaje = string.Join(", ", errores) });
                }

                var movimiento = await _context.MovimientosInventario.FindAsync(id);
                if (movimiento == null)
                {
                    return NotFound(new { mensaje = "Movimiento no encontrado" });
                }

                // Verificar que el movimiento pertenece al departamento del usuario
                var articulo = await _context.Articulos.FindAsync(movimiento.articulo_id);
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                if (articulo == null || articulo.departamento_id != departamentoId)
                {
                    return Forbid();
                }

                movimiento.estado_movimiento = estadoDto.estado_movimiento;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Estado de movimiento actualizado: {movimiento.movimiento_id} a {estadoDto.estado_movimiento} por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al actualizar estado del movimiento {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al actualizar el estado del movimiento" });
            }
        }
    }
}