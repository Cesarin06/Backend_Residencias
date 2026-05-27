using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using InventarioAPI.Services;
using System.Security.Claims;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ReportesController : ControllerBase
    {
        private readonly ReportesService _reportesService;
        private readonly ILogger<ReportesController> _logger;

        public ReportesController(ReportesService reportesService, ILogger<ReportesController> logger)
        {
            _reportesService = reportesService;
            _logger = logger;
        }

        // =========================================
        // GET: api/reportes/exportar
        // =========================================
        /// <summary>
        /// Exporta datos de activos o movimientos a un archivo Excel
        /// Parámetros:
        /// - tipo_reporte: "Activos", "Movimientos" o "Ambos" (requerido)
        /// - departamento_id: ID del departamento (opcional, si no se especifica se usa el del usuario)
        /// - tipo_activo: Categoría (opcional) - "Mobiliario", "Equipo", "Archivo"
        /// - estado: Estado a filtrar (opcional) - "Activo", "Defectuoso", "Extraviado", "Mantenimiento"
        /// </summary>
        [HttpGet("exportar")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ExportarReporte(
            [FromQuery] string tipo_reporte,
            [FromQuery] int? departamento_id,
            [FromQuery] string? tipo_activo,
            [FromQuery] string? estado)
        {
            try
            {
                // Validar tipo de reporte
                if (string.IsNullOrWhiteSpace(tipo_reporte) ||
                    (tipo_reporte != "Activos" && tipo_reporte != "Movimientos" && tipo_reporte != "Ambos"))
                {
                    return BadRequest(new { mensaje = "tipo_reporte debe ser 'Activos', 'Movimientos' o 'Ambos'" });
                }

                // Obtener rol y departamento del usuario
                var rolId = User.FindFirst("RolId")?.Value;
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;

                if (string.IsNullOrEmpty(rolId) || !int.TryParse(rolId, out var rolIdInt))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el rol del usuario" });
                }

                if (string.IsNullOrEmpty(departamentoIdClaim) || !int.TryParse(departamentoIdClaim, out var userDepartamentoId))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el departamento del usuario" });
                }

                // Control de acceso: Admin Nivel 1 solo puede ver su departamento
                if (rolIdInt == 2) // Admin Nivel 1
                {
                    if (departamento_id.HasValue && departamento_id.Value != userDepartamentoId)
                    {
                        _logger.LogWarning($"Usuario {User.FindFirst(ClaimTypes.Email)?.Value} intentó acceder a reporte de otro departamento sin permisos");
                        return Forbid();
                    }
                    // Si no especifica departamento, usar el suyo
                    departamento_id = userDepartamentoId;
                }
                // Admin Nivel 2 puede ver cualquier departamento
                // Si no especifica, usar el suyo
                else if (rolIdInt == 3 && !departamento_id.HasValue)
                {
                    departamento_id = userDepartamentoId;
                }

                // Si es Consulta, solo puede ver su departamento
                if (rolIdInt == 1)
                {
                    departamento_id = userDepartamentoId;
                }

                byte[] excelBytes;
                string fileName;

                // Generar reporte según tipo
                if (tipo_reporte == "Activos")
                {
                    excelBytes = await _reportesService.GenerarReporteActivosAsync(departamento_id, tipo_activo, estado);
                    fileName = $"Reporte_Activos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    _logger.LogInformation($"Reporte de activos exportado por {User.FindFirst(ClaimTypes.Email)?.Value}");
                }
                else if (tipo_reporte == "Movimientos")
                {
                    excelBytes = await _reportesService.GenerarReporteMovimientosAsync(departamento_id, tipo_activo, estado);
                    fileName = $"Reporte_Movimientos_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    _logger.LogInformation($"Reporte de movimientos exportado por {User.FindFirst(ClaimTypes.Email)?.Value}");
                }
                else // Ambos
                {
                    excelBytes = await _reportesService.GenerarReporteAmbosAsync(departamento_id, tipo_activo, estado);
                    fileName = $"Reporte_Completo_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    _logger.LogInformation($"Reporte completo exportado por {User.FindFirst(ClaimTypes.Email)?.Value}");
                }

                // Retornar archivo Excel
                return File(excelBytes, 
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                    fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al exportar reporte: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error al generar el reporte" });
            }
        }

        // =========================================
        // GET: api/reportes/filtros
        // =========================================
        /// <summary>
        /// Retorna los filtros disponibles para los reportes
        /// </summary>
        [HttpGet("filtros")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ObtenerFiltros()
        {
            try
            {
                // Obtener rol del usuario
                var rolId = User.FindFirst("RolId")?.Value;
                var departamentoIdClaim = User.FindFirst("DepartamentoId")?.Value;

                if (string.IsNullOrEmpty(rolId) || !int.TryParse(rolId, out var rolIdInt))
                {
                    return BadRequest(new { mensaje = "No se pudo determinar el rol del usuario" });
                }

                var filtros = new
                {
                    departamentos = await ObtenerDepartamentosDisponibles(rolIdInt),
                    tipos_activos = new[] { "Todos", "Mobiliario", "Equipos", "Archivos" },
                    estados_articulos = await ObtenerEstadosArticulos(),
                    tipos_movimientos = new[] { "Todos los tipos", "Alta", "Baja", "Reasignación", "Cambio de estado" },
                    estados_movimientos = new[] { "Todos", "Completado", "En proceso", "Cancelado" }
                };

                return Ok(filtros);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener filtros: {ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { mensaje = "Error al obtener los filtros" });
            }
        }

        private async Task<object> ObtenerDepartamentosDisponibles(int rolId)
        {
            // Admin Nivel 2 ve todos los departamentos
            if (rolId == 3)
            {
                return await Task.FromResult(new[] { 
                    new { id = 0, nombre = "Todos" },
                    new { id = 1, nombre = "Dirección" },
                    new { id = 2, nombre = "Subdirección Académica" },
                    new { id = 3, nombre = "Servicios Administrativos" },
                    new { id = 4, nombre = "Recursos Financieros" },
                    new { id = 5, nombre = "Departamento de Vinculación con el sector productivo" },
                    new { id = 6, nombre = "Servicios Escolares Matutino" },
                    new { id = 7, nombre = "Servicios Escolares Vespertino" },
                    new { id = 8, nombre = "Departamento de Servicios Docentes Matutino" },
                    new { id = 9, nombre = "Departamento de Servicios Docentes Vespertino" }
                });
            }
            // Admin Nivel 1 y Consulta solo ven su departamento
            return await Task.FromResult(Array.Empty<object>());
        }

        private async Task<object> ObtenerEstadosArticulos()
        {
            return await Task.FromResult(new[] { 
                "Todos",
                "Activo",
                "Defectuoso",
                "Extraviado",
                "Dado de baja"
            });
        }
    }
}