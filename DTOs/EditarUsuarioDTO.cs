namespace InventarioAPI.DTOs
{
    public class EditarUsuarioDTO
    {
        public string? Nombre { get; set; }
        public string? Correo { get; set; }
        public int? RolId { get; set; }
        public int? DepartamentoId { get; set; }
        public bool? Activo { get; set; }
    }

    public class CambiarContraseñaDTO
    {
        public string ContraseñaActual { get; set; } = string.Empty;
        public string ContraseñaNueva { get; set; } = string.Empty;
        public string ConfirmarContraseña { get; set; } = string.Empty;
    }
}
