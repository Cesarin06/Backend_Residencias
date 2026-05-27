namespace InventarioAPI.DTOs
{
    public class EstadoArticuloDTO
    {
        public int estado_articulo_id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}