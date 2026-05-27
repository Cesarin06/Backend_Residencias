namespace InventarioAPI.DTOs
{
    public class RolDTO
    {
        public int RolId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
