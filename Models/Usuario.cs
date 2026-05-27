using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        public int usuario_id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string nombre { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(150)]
        public string correo { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(255)]
        public string contraseña { get; set; } = string.Empty;

        [ForeignKey("Rol")]
        public int rol_id { get; set; }
        
        [ForeignKey("Departamento")]
        public int departamento_id { get; set; }
        
        public bool activo { get; set; }

        public Rol? Rol { get; set; }
        public Departamento? Departamento { get; set; }
    }
}