namespace InventarioAPI.DTOs
{
    public class LoginResponseDTO
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string? Token { get; set; }
        public UsuarioResponseDTO? Usuario { get; set; }
    }
}
