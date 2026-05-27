using InventarioAPI.Data;
using InventarioAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services
{
    public class DashboardService
    {
        private readonly InventarioContext _context;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(InventarioContext context, ILogger<DashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<EstadisticasDepartamentoDTO>> ObtenerEstadisticasPorDepartamentoAsync()
        {
            try
            {
                // Obtener todos los departamentos
                var departamentos = await _context.Departamentos
                    .AsNoTracking()
                    .ToListAsync();

                // Obtener todos los artículos excluyendo dados de baja
                var articulos = await _context.Articulos
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Departamento)
                    .Where(a => a.EstadoArticulo!.nombre != "Dado de baja")
                    .AsNoTracking()
                    .ToListAsync();

                var estadisticas = new List<EstadisticasDepartamentoDTO>();

                foreach (var departamento in departamentos)
                {
                    var articulosDepto = articulos.Where(a => a.departamento_id == departamento.departamento_id).ToList();

                    estadisticas.Add(new EstadisticasDepartamentoDTO
                    {
                        DepartamentoId = departamento.departamento_id,
                        NombreDepartamento = departamento.nombre ?? "Sin nombre",
                        TotalActivos = articulosDepto.Count,
                        Activos = articulosDepto.Count(a => a.EstadoArticulo?.nombre == "Activo"),
                        Mantenimiento = articulosDepto.Count(a => a.EstadoArticulo?.nombre == "Mantenimiento"),
                        Defectuoso = articulosDepto.Count(a => a.EstadoArticulo?.nombre == "Defectuoso"),
                        Extraviado = articulosDepto.Count(a => a.EstadoArticulo?.nombre == "Extraviado")
                    });
                }

                return estadisticas;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener estadísticas por departamento: {ex.Message}");
                return new List<EstadisticasDepartamentoDTO>();
            }
        }

        public async Task<DashboardDTO> ObtenerEstadisticasAsync(int departamentoId)
        {
            try
            {
                // Obtener todos los artículos con sus relaciones, excluyendo dados de baja
                var todosArticulos = await _context.Articulos
                    .Include(a => a.EstadoArticulo)
                    .Include(a => a.Categoria)
                    .Include(a => a.Departamento)
                    .Where(a => a.EstadoArticulo!.nombre != "Dado de baja")
                    .AsNoTracking()
                    .ToListAsync();

                if (todosArticulos == null || todosArticulos.Count == 0)
                {
                    _logger.LogWarning("No hay artículos en la base de datos");
                    return ObtenerEstadisticasVacias();
                }

                // Calcular estadísticas generales (excluyendo dados de baja)
                int totalActivos = todosArticulos.Count();
                int totalMobiliario = todosArticulos.Count(a => a.Categoria?.nombre == "Mobiliario");
                int totalEquipos = todosArticulos.Count(a => a.Categoria?.nombre == "Equipos");
                int totalArchivos = todosArticulos.Count(a => a.Categoria?.nombre == "Archivos");

                // Estados: contar por cada estado actual
                int activos = todosArticulos.Count(a => a.EstadoArticulo?.nombre == "Activo");
                int defectuosos = todosArticulos.Count(a => a.EstadoArticulo?.nombre == "Defectuoso");
                int extraviados = todosArticulos.Count(a => a.EstadoArticulo?.nombre == "Extraviado");
                int mantenimiento = todosArticulos.Count(a => a.EstadoArticulo?.nombre == "Mantenimiento");

                // Calcular disponibles como los que NO están defectuosos, extraviados o dados de baja
                int totalDisponibles = activos;
                int totalEnUso = activos > 0 ? activos / 2 : 0; // Aproximación: mitad en uso, mitad disponible
                totalDisponibles = totalDisponibles - totalEnUso;
                int totalMantenimiento = mantenimiento;

                // Obtener últimos movimientos - con manejo de nulos
                var ultimosMovimientos = new List<MovimientoRecienteDTO>();
                try
                {
                    var movimientos = await _context.MovimientosInventario
                        .Include(m => m.Articulo)
                        .Include(m => m.Usuario)
                        .OrderByDescending(m => m.fecha_movimiento)
                        .Take(5)
                        .AsNoTracking()
                        .ToListAsync();

                    if (movimientos != null && movimientos.Count > 0)
                    {
                        ultimosMovimientos = movimientos
                            .Where(m => m.Articulo != null && m.Usuario != null)
                            .Select(m => new MovimientoRecienteDTO
                            {
                                MovimientoId = m.movimiento_id,
                                NumeroInventario = $"INV-{m.Articulo.articulo_id:D6}",
                                NombreProducto = m.Articulo.nombre ?? "N/A",
                                TipoMovimiento = m.tipo_movimiento ?? "N/A",
                                Cantidad = m.cantidad,
                                Usuario = m.Usuario.nombre ?? "N/A",
                                Estado = m.estado_movimiento ?? "N/A",
                                FechaMovimiento = m.fecha_movimiento
                            })
                            .ToList();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error al obtener movimientos recientes: {ex.Message}");
                    // Continuar sin movimientos si hay error
                }

                // Obtener departamento del usuario
                string nombreDepartamento = "General";
                try
                {
                    var departamento = await _context.Departamentos
                        .AsNoTracking()
                        .FirstOrDefaultAsync(d => d.departamento_id == departamentoId);

                    if (departamento != null)
                        nombreDepartamento = departamento.nombre ?? "General";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Error al obtener nombre de departamento: {ex.Message}");
                }

                return new DashboardDTO
                {
                    NombreDepartamento = nombreDepartamento,
                    TotalActivos = totalActivos,
                    TotalMobiliario = totalMobiliario,
                    TotalEquipos = totalEquipos,
                    TotalArchivos = totalArchivos,
                    ActivosDefectuosos = defectuosos,
                    TotalDisponibles = totalDisponibles,
                    TotalEnUso = totalEnUso,
                    TotalMantenimiento = totalMantenimiento,
                    TotalDanados = defectuosos,
                    TotalExtraviados = extraviados,
                    UltimosMovimientos = ultimosMovimientos
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al obtener estadísticas del dashboard: {ex.Message}\nStackTrace: {ex.StackTrace}");
                return ObtenerEstadisticasVacias();
            }
        }

        private DashboardDTO ObtenerEstadisticasVacias()
        {
            return new DashboardDTO
            {
                NombreDepartamento = "General",
                TotalActivos = 0,
                TotalMobiliario = 0,
                TotalEquipos = 0,
                TotalArchivos = 0,
                ActivosDefectuosos = 0,
                TotalDisponibles = 0,
                TotalEnUso = 0,
                TotalMantenimiento = 0,
                TotalDanados = 0,
                UltimosMovimientos = new List<MovimientoRecienteDTO>()
            };
        }
    }
}
