namespace InventarioAPI.DTOs
{
    public class NotificacionDTO
    {
        public int notificacion_id { get; set; }
        public int movimiento_id { get; set; }
        public int usuario_remitente_id { get; set; }
        public string nombre_remitente { get; set; } = string.Empty;
        public int departamento_destino_id { get; set; }
        public string nombre_departamento_destino { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public DateTime fecha_creacion { get; set; }
        public DateTime? fecha_confirmacion { get; set; }
        public string? mensaje { get; set; }
        public string nombre_articulo { get; set; } = string.Empty;
        public int cantidad { get; set; }
    }
}
