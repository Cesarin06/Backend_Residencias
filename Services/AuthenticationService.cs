using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.IdentityModel.Tokens;

namespace InventarioAPI.Services
{
    public class AuthenticationService
    {
        private readonly IConfiguration _configuration;

        public AuthenticationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Hashea una contraseña usando BCrypt
        /// </summary>
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifica si la contraseña coincide con el hash
        /// </summary>
        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        /// <summary>
        /// Genera un JWT token para el usuario
        /// </summary>
        public string GenerateJwtToken(Usuario usuario, Rol rol, Departamento departamento)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.usuario_id.ToString()),
                new Claim(ClaimTypes.Email, usuario.correo),
                new Claim(ClaimTypes.Name, usuario.nombre),
                new Claim("RolId", usuario.rol_id.ToString()),
                new Claim("RolNombre", rol.nombre),
                new Claim("DepartamentoId", usuario.departamento_id.ToString()),
                new Claim("DepartamentoNombre", departamento.nombre),
                new Claim("Activo", usuario.activo.ToString()),
            };

            // Agregar permisos según el rol
            var permisos = ObtenerPermisosDelRol(usuario.rol_id);
            foreach (var permiso in permisos)
            {
                claims.Add(new Claim("Permiso", permiso));
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Define los permisos según el rol
        /// </summary>
        private List<string> ObtenerPermisosDelRol(int rolId)
        {
            return rolId switch
            {
                1 => new List<string> { "lectura" }, // Consulta
                2 => new List<string> { "lectura", "escritura", "edicion" }, // Admin Nivel 1
                3 => new List<string> { "lectura", "escritura", "edicion", "crear_usuarios", "eliminar_usuarios", "editar_roles" }, // Admin Nivel 2
                _ => new List<string> { "lectura" }
            };
        }
    }
}
