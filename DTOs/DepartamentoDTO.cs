namespace InventarioAPI.DTOs
{
    public class DepartamentoDTO
    {
        public int departamento_id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}