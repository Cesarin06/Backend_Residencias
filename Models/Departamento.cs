using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("departamentos")]
    public class Departamento
    {
        [Key]
        public int departamento_id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string nombre { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? descripcion { get; set; }
    }
}