namespace InventarioAPI.DTOs
{
    public class MovimientoRecienteDTO
    {
        public int MovimientoId { get; set; }
        public string NumeroInventario { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public string TipoMovimiento { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaMovimiento { get; set; }
    }
}