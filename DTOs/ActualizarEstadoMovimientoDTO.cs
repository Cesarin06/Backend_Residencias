using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTOs
{
    public class ActualizarEstadoMovimientoDTO
    {
        [Required]
        [MaxLength(20)]
        public string estado_movimiento { get; set; } = string.Empty;
    }
}