using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("movimientos_inventario")]
    public class MovimientoInventario
    {
        [Key]
        public int movimiento_id { get; set; }

        [ForeignKey("Articulo")]
        public int articulo_id { get; set; }
        
        [ForeignKey("Usuario")]
        public int usuario_id { get; set; }

        [Required]
        [MaxLength(50)]
        public string tipo_movimiento { get; set; } = string.Empty;
        
        public DateTime fecha_movimiento { get; set; } = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
        
        [MaxLength(500)]
        public string? observaciones { get; set; }

        public int cantidad { get; set; } = 1;
        
        public int? stock_resultante { get; set; }
        
        [MaxLength(20)]
        public string estado_movimiento { get; set; } = "Completado";

        public Articulo? Articulo { get; set; }
        public Usuario? Usuario { get; set; }
    }
}