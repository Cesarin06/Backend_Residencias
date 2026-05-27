namespace InventarioAPI.DTOs
{
    public class MovimientoDTO
    {
        public int movimiento_id { get; set; }
        public int articulo_id { get; set; }
        public string nombre_articulo { get; set; } = string.Empty;
        public string numero_inventario { get; set; } = string.Empty;
        public int usuario_id { get; set; }
        public string nombre_usuario { get; set; } = string.Empty;
        public string tipo_movimiento { get; set; } = string.Empty;
        public DateTime fecha_movimiento { get; set; }
        public string? observaciones { get; set; }
        public int cantidad { get; set; }
        public int? stock_resultante { get; set; }
        public string estado_movimiento { get; set; } = string.Empty;
        public string estado_activo { get; set; } = string.Empty;
    }
}