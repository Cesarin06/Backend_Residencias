using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTOs
{
    public class CrearMovimientoDTO
    {
        [Required]
        public int articulo_id { get; set; }

        [Required]
        [MaxLength(50)]
        public string tipo_movimiento { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? observaciones { get; set; }

        public int cantidad { get; set; } = 1;

        public int? stock_resultante { get; set; }

        [MaxLength(20)]
        public string estado_movimiento { get; set; } = "Completado";

        // Para reasignación: departamento de destino
        public int? departamento_destino { get; set; }

        // Para cambio de estado: nuevo estado del artículo
        public int? estado_destino { get; set; }
    }
}