using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("estados_articulo")]
    public class EstadoArticulo
    {
        [Key]
        public int estado_articulo_id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string nombre { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? descripcion { get; set; }
    }
}