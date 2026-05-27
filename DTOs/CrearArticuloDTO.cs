using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTOs
{
    public class CrearArticuloDTO
    {
        [Required]
        [MaxLength(150)]
        public string nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? descripcion { get; set; }

        [MaxLength(100)]
        public string? numero_serie { get; set; }

        [Required]
        public int categoria_id { get; set; }

        // Estado_articulo_id es opcional; si no se proporciona, se asignará "Disponible" por defecto
        public int? estado_articulo_id { get; set; }

        [Required]
        public int ubicacion_id { get; set; }

        [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000")]
        public int cantidad { get; set; } = 1;
    }
}