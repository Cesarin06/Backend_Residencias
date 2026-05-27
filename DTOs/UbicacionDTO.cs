namespace InventarioAPI.DTOs
{
    public class UbicacionDTO
    {
        public int ubicacion_id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}