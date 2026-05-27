using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioAPI.Models
{
    [Table("notificaciones")]
    public class Notificacion
    {
        [Key]
        public int notificacion_id { get; set; }

        [Required]
        public int movimiento_id { get; set; }

        public int? movimiento_reasignacion_id { get; set; }

        [Required]
        public int usuario_remitente_id { get; set; }

        [Required]
        public int departamento_destino_id { get; set; }

        [Required]
        [MaxLength(20)]
        public string estado { get; set; } = "pending"; // pending, confirmed

        [Required]
        public DateTime fecha_creacion { get; set; } = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);

        public DateTime? fecha_confirmacion { get; set; }

        [MaxLength(500)]
        public string? mensaje { get; set; }

        // Relaciones
        [ForeignKey("movimiento_id")]
        public MovimientoInventario? Movimiento { get; set; }

        [ForeignKey("usuario_remitente_id")]
        public Usuario? UsuarioRemitente { get; set; }

        [ForeignKey("departamento_destino_id")]
        public Departamento? DepartamentoDestino { get; set; }
    }
}
