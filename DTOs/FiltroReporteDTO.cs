using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTOs
{
    public class FiltroReporteDTO
    {
        [Required]
        [MaxLength(20)]
        public string tipo_reporte { get; set; } = string.Empty; // "Activos" o "Movimientos"

        public int? departamento_id { get; set; }

        [MaxLength(50)]
        public string? tipo_activo { get; set; } // "Mobiliario", "Equipos", "Archivos"

        [MaxLength(50)]
        public string? estado { get; set; } // Estado del artículo o movimiento
    }
}