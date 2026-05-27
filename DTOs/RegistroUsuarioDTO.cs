using System.ComponentModel.DataAnnotations;

namespace InventarioAPI.DTOs
{
    public class RegistroUsuarioDTO
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(255, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
        public string Contraseña { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmación de contraseña es requerida")]
        [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContraseña { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol es requerido")]
        [Range(1, 3, ErrorMessage = "Rol inválido")]
        public int RolId { get; set; }

        [Required(ErrorMessage = "El departamento es requerido")]
        [Range(1, 9, ErrorMessage = "Departamento inválido")]
        public int DepartamentoId { get; set; }
    }
}
