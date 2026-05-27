using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("articulos")]
    public class Articulo
    {
        [Key]
        public int articulo_id { get; set; }
        
        [Required]
        [MaxLength(150)]
        public string nombre { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? descripcion { get; set; }
        
        [MaxLength(100)]
        public string? numero_serie { get; set; }

        [ForeignKey("Categoria")]
        public int categoria_id { get; set; }
        
        [ForeignKey("EstadoArticulo")]
        public int estado_articulo_id { get; set; }
        
        [ForeignKey("Ubicacion")]
        public int ubicacion_id { get; set; }
        
        [ForeignKey("Departamento")]
        public int departamento_id { get; set; }

        public DateTime fecha_registro { get; set; } = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);

        [Range(1, 1000)]
        public int cantidad { get; set; } = 1;

        public Categoria? Categoria { get; set; }
        public EstadoArticulo? EstadoArticulo { get; set; }
        public Ubicacion? Ubicacion { get; set; }
        public Departamento? Departamento { get; set; }
    }
}