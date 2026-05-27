namespace InventarioAPI.DTOs
{
    public class CategoriaDTO
    {
        public int categoria_id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}

namespace InventarioAPI.DTOs
{
    public class CrearCategoriaDTO
    {
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}

namespace InventarioAPI.DTOs
{
    public class ActualizarCategoriaDTO
    {
        public string nombre { get; set; } = string.Empty;
        public string? descripcion { get; set; }
    }
}

