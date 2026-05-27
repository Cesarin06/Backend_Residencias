namespace InventarioAPI.DTOs
{
    public class ArticuloDTO
    {
        public int articulo_id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
        public string? numero_serie { get; set; }
        public string categoria { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public string ubicacion { get; set; } = string.Empty;
        public string departamento { get; set; } = string.Empty;
        public DateTime fecha_registro { get; set; }
        public int cantidad { get; set; }
    }
}