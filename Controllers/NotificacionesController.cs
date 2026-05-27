using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using InventarioAPI.Data;
using InventarioAPI.DTOs;
using InventarioAPI.Models;

namespace InventarioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class NotificacionesController : ControllerBase
    {
        private readonly InventarioContext _context;
        private readonly ILogger<NotificacionesController> _logger;

        public NotificacionesController(InventarioContext context, ILogger<NotificacionesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/notificaciones
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<NotificacionDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<NotificacionDTO>>> GetNotificaciones()
        {
            try
            {
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out int departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                var rolIdClaim = User.FindFirst("RolId")?.Value;
                if (string.IsNullOrEmpty(rolIdClaim) || !int.TryParse(rolIdClaim, out int rolId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el rol del usuario" });
                }

                // Solo Admin Nivel 1 y 2 pueden ver notificaciones
                if (rolId != 1 && rolId != 2)
                {
                    return Forbid();
                }

                var notificaciones = await _context.Notificaciones
                    .Include(n => n.Movimiento)
                    .Include(n => n.UsuarioRemitente)
                    .Include(n => n.DepartamentoDestino)
                    .Include(n => n.Movimiento!.Articulo)
                    .Where(n => n.departamento_destino_id == departamentoId)
                    .OrderByDescending(n => n.fecha_creacion)
                    .Select(n => new NotificacionDTO
                    {
                        notificacion_id = n.notificacion_id,
                        movimiento_id = n.movimiento_id,
                        usuario_remitente_id = n.usuario_remitente_id,
                        nombre_remitente = n.UsuarioRemitente!.nombre,
                        departamento_destino_id = n.departamento_destino_id,
                        nombre_departamento_destino = n.DepartamentoDestino!.nombre,
                        estado = n.estado,
                        fecha_creacion = n.fecha_creacion,
                        fecha_confirmacion = n.fecha_confirmacion,
                        mensaje = n.mensaje,
                        nombre_articulo = n.Movimiento!.Articulo!.nombre,
                        cantidad = n.Movimiento.cantidad
                    })
                    .ToListAsync();

                return Ok(notificaciones);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener notificaciones: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al obtener las notificaciones" });
            }
        }

        // POST: api/notificaciones/{id}/confirmar
        [HttpPost("{id}/confirmar")]
        [Authorize(Policy = "AdminOrHigher")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ConfirmarNotificacion(int id)
        {
            try
            {
                var notificacion = await _context.Notificaciones.FindAsync(id);
                if (notificacion == null)
                {
                    return NotFound(new { mensaje = "Notificación no encontrada" });
                }

                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out int departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                // Verificar que el usuario pertenece al departamento de destino
                if (notificacion.departamento_destino_id != departamentoId)
                {
                    return Forbid();
                }

                if (notificacion.estado == "confirmed")
                {
                    return BadRequest(new { mensaje = "La notificación ya está confirmada" });
                }

                notificacion.estado = "confirmed";
                notificacion.fecha_confirmacion = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);

                // Actualizar el movimiento de reasignación a completado
                var movimientoId = notificacion.movimiento_reasignacion_id ?? notificacion.movimiento_id;
                var movimiento = await _context.MovimientosInventario.FindAsync(movimientoId);
                if (movimiento != null)
                {
                    movimiento.estado_movimiento = "Completado";
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Notificación {id} confirmada por usuario {User.FindFirst(ClaimTypes.Email)?.Value}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al confirmar notificación {id}: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al confirmar la notificación" });
            }
        }

        // DELETE: api/notificaciones/limpiar
        [HttpDelete("limpiar")]
        [Authorize(Policy = "AdminNivel2")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> LimpiarNotificacionesCompletadas()
        {
            try
            {
                // Eliminar notificaciones completadas hace más de 5 días
                var fechaLimite = DateTime.Now.AddDays(-5);
                var notificacionesAEliminar = await _context.Notificaciones
                    .Where(n => n.estado == "confirmed" && n.fecha_confirmacion.HasValue && n.fecha_confirmacion.Value < fechaLimite)
                    .ToListAsync();

                _context.Notificaciones.RemoveRange(notificacionesAEliminar);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Se eliminaron {notificacionesAEliminar.Count} notificaciones completadas antiguas");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al limpiar notificaciones: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error al limpiar las notificaciones" });
            }
        }
    }
}
