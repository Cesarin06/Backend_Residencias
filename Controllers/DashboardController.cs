using InventarioAPI.DTOs;
using InventarioAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(DashboardService dashboardService, ILogger<DashboardController> logger)
        {
            _dashboardService = dashboardService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene las estadísticas del dashboard de inventario
        /// Retorna: Nombre del departamento, totales por categoría y activos defectuosos, últimos movimientos
        /// </summary>
        [HttpGet("estadisticas")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(DashboardDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<DashboardDTO>> ObtenerEstadisticas()
        {
            try
            {
                // Obtener el departamento del usuario autenticado
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;
                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var departamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                var estadisticas = await _dashboardService.ObtenerEstadisticasAsync(departamentoId);
                _logger.LogInformation($"Estadísticas del dashboard obtenidas para departamento {departamentoId}");
                return Ok(estadisticas);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener estadísticas: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error al obtener las estadísticas del dashboard" });
            }
        }

        /// <summary>
        /// Obtiene las estadísticas por departamento para el reporte
        /// Retorna: Lista de estadísticas por departamento (excluyendo dados de baja)
        /// </summary>
        [HttpGet("estadisticas-departamentos")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(IEnumerable<EstadisticasDepartamentoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<EstadisticasDepartamentoDTO>>> ObtenerEstadisticasPorDepartamento()
        {
            try
            {
                var estadisticas = await _dashboardService.ObtenerEstadisticasPorDepartamentoAsync();
                _logger.LogInformation($"Estadísticas por departamento obtenidas");
                return Ok(estadisticas);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener estadísticas por departamento: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Error al obtener las estadísticas por departamento" });
            }
        }
    }
}
