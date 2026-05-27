using InventarioAPI.DTOs;
using InventarioAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventarioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(UsuarioService usuarioService, ILogger<UsuariosController> logger)
        {
            _usuarioService = usuarioService;
            _logger = logger;
        }

        private int? ObtenerUsuarioIdActual()
        {
            var usuarioIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(usuarioIdString, out var usuarioId) ? usuarioId : null;
        }

        private int? ObtenerRolIdActual()
        {
            var rolIdString = User.FindFirst("RolId")?.Value;
            return int.TryParse(rolIdString, out var rolId) ? rolId : null;
        }

        private string? ObtenerRolNombreActual() => User.FindFirst("RolNombre")?.Value;

        private bool EsAdminNivel2() => ObtenerRolIdActual() == 3;
        private bool EsAdminNivel1() => ObtenerRolIdActual() == 2;
        private bool EsConsulta() => ObtenerRolIdActual() == 1;

        private bool PuedeGestionarUsuario(int rolObjetivo)
        {
            return EsAdminNivel2() || (EsAdminNivel1() && rolObjetivo == 1);
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema
        /// Solo Admin Nivel 2 puede crear usuarios
        /// </summary>
        [HttpPost("registrar")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<LoginResponseDTO>> RegistrarUsuario([FromBody] RegistroUsuarioDTO registro)
        {
            var rolActual = ObtenerRolNombreActual();
            if (rolActual == null)
            {
                return Unauthorized(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = "Token inválido"
                });
            }

            if (EsConsulta())
            {
                _logger.LogWarning($"Usuario {User.FindFirst(ClaimTypes.Email)?.Value} de rol Consulta intentó crear un usuario");
                return Forbid();
            }

            if (EsAdminNivel1() && registro.RolId != 1)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = string.Join(", ", errores)
                });
            }

            var (exitoso, mensaje, usuario) = await _usuarioService.RegistrarUsuarioAsync(registro);

            if (!exitoso)
            {
                return BadRequest(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = mensaje
                });
            }

            _logger.LogInformation($"Nuevo usuario creado: {usuario?.Correo}");

            return CreatedAtAction(nameof(ObtenerUsuario), new { id = usuario?.UsuarioId },
                new LoginResponseDTO
                {
                    Exitoso = true,
                    Mensaje = mensaje,
                    Usuario = usuario
                });
        }

        /// <summary>
        /// Autentica un usuario y retorna un token JWT
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO login)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = string.Join(", ", errores)
                });
            }

            var (exitoso, mensaje, token, usuario) = await _usuarioService.LoginAsync(login);

            if (!exitoso)
            {
                _logger.LogWarning($"Intento de login fallido: {login.Correo}");
                return Unauthorized(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = mensaje
                });
            }

            _logger.LogInformation($"Login exitoso: {usuario?.Correo}");

            return Ok(new LoginResponseDTO
            {
                Exitoso = true,
                Mensaje = mensaje,
                Token = token,
                Usuario = usuario
            });
        }

        /// <summary>
        /// Obtiene un usuario por ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(UsuarioResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioResponseDTO>> ObtenerUsuario(int id)
        {
            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(id);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            if (EsConsulta())
            {
                var usuarioIdActual = ObtenerUsuarioIdActual();
                if (usuarioIdActual != id)
                {
                    return Forbid();
                }
            }

            if (EsAdminNivel1() && usuario.RolId != 1 && usuario.UsuarioId != ObtenerUsuarioIdActual())
            {
                return Forbid();
            }

            return Ok(usuario);
        }

        /// <summary>
        /// Obtiene todos los usuarios del sistema
        /// Solo Admins pueden acceder
        /// </summary>
        [HttpGet]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(List<UsuarioResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<UsuarioResponseDTO>>> ObtenerTodosLosUsuarios()
        {
            if (EsConsulta())
            {
                _logger.LogWarning($"Usuario {User.FindFirst(ClaimTypes.Email)?.Value} de rol Consulta intentó acceder a lista de usuarios");
                return Forbid();
            }

            if (EsAdminNivel1())
            {
                var usuarios = await _usuarioService.ObtenerUsuariosPorRolAsync(1);
                return Ok(usuarios);
            }

            var usuariosAdmin2 = await _usuarioService.ObtenerTodosLosUsuariosAsync();
            return Ok(usuariosAdmin2);
        }

        /// <summary>
        /// Obtiene la información del usuario autenticado actual
        /// </summary>
        [HttpGet("perfil/me")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(UsuarioResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UsuarioResponseDTO>> ObtenerPerfil()
        {
            var usuarioIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(usuarioIdString, out var usuarioId))
            {
                return Unauthorized(new { mensaje = "Token inválido" });
            }

            var usuario = await _usuarioService.ObtenerUsuarioPorIdAsync(usuarioId);

            if (usuario == null)
            {
                return NotFound(new { mensaje = "Usuario no encontrado" });
            }

            return Ok(usuario);
        }

        /// <summary>
        /// Edita los datos de un usuario
        /// Solo Admins Nivel 2 pueden editar usuarios, o el usuario puede editar su propio perfil
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(UsuarioResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UsuarioResponseDTO>> EditarUsuario(int id, [FromBody] EditarUsuarioDTO edicion)
        {
            var usuarioIdActual = ObtenerUsuarioIdActual();
            if (!usuarioIdActual.HasValue)
            {
                return Unauthorized(new { mensaje = "Token inválido" });
            }

            if (!EsAdminNivel2() && id != usuarioIdActual.Value)
            {
                if (EsConsulta())
                {
                    return Forbid();
                }

                if (EsAdminNivel1())
                {
                    var usuarioObjetivo = await _usuarioService.ObtenerUsuarioPorIdAsync(id);
                    if (usuarioObjetivo == null)
                    {
                        return NotFound(new { mensaje = "Usuario no encontrado" });
                    }

                    if (usuarioObjetivo.RolId != 1)
                    {
                        return Forbid();
                    }
                }
                else
                {
                    return Forbid();
                }
            }

            if (EsAdminNivel1() && edicion.RolId.HasValue && edicion.RolId.Value != 1)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new { mensaje = string.Join(", ", errores) });
            }

            var (exitoso, mensaje, usuario) = await _usuarioService.EditarUsuarioAsync(id, edicion);

            if (!exitoso)
            {
                if (mensaje == "Usuario no encontrado")
                {
                    return NotFound(new { mensaje });
                }
                return BadRequest(new { mensaje });
            }

            _logger.LogInformation($"Usuario {id} editado por {User.FindFirst(ClaimTypes.Email)?.Value}");

            return Ok(usuario);
        }

        /// <summary>
        /// Cambia la contraseña de un usuario
        /// El usuario debe confirmar su contraseña actual para cambiarla
        /// </summary>
        [HttpPost("{id}/cambiar-contraseña")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<LoginResponseDTO>> CambiarContraseña(int id, [FromBody] CambiarContraseñaDTO cambio)
        {
            // Validar que el usuario es Admin Nivel 2 o cambia su propia contraseña
            var usuarioIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var rolNombre = User.FindFirst("RolNombre")?.Value;

            if (!int.TryParse(usuarioIdString, out var usuarioIdActual))
            {
                return Unauthorized(new { mensaje = "Token inválido" });
            }

            // Solo Admin Nivel 2 puede cambiar contraseña de otros usuarios
            if (id != usuarioIdActual && rolNombre != "Administrador nivel 2")
            {
                _logger.LogWarning($"Usuario {User.FindFirst(ClaimTypes.Email)?.Value} intentó cambiar contraseña del usuario {id} sin permisos");
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
                return BadRequest(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = string.Join(", ", errores)
                });
            }

            var (exitoso, mensaje) = await _usuarioService.CambiarContraseñaAsync(id, cambio);

            if (!exitoso)
            {
                if (mensaje == "Usuario no encontrado")
                {
                    return NotFound(new LoginResponseDTO
                    {
                        Exitoso = false,
                        Mensaje = mensaje
                    });
                }
                return BadRequest(new LoginResponseDTO
                {
                    Exitoso = false,
                    Mensaje = mensaje
                });
            }

            _logger.LogInformation($"Contraseña del usuario {id} cambiada");

            return Ok(new LoginResponseDTO
            {
                Exitoso = true,
                Mensaje = mensaje
            });
        }

        /// <summary>
        /// Elimina un usuario del sistema
        /// Solo Admin Nivel 2 puede eliminar usuarios
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> EliminarUsuario(int id)
        {
            if (EsConsulta())
            {
                _logger.LogWarning($"Usuario {User.FindFirst(ClaimTypes.Email)?.Value} de rol Consulta intentó eliminar usuario {id}");
                return Forbid();
            }

            if (EsAdminNivel1())
            {
                var usuarioObjetivo = await _usuarioService.ObtenerUsuarioPorIdAsync(id);
                if (usuarioObjetivo == null)
                {
                    return NotFound(new { mensaje = "Usuario no encontrado" });
                }

                if (usuarioObjetivo.RolId != 1)
                {
                    return Forbid();
                }
            }

            var (exitoso, mensaje) = await _usuarioService.EliminarUsuarioAsync(id);

            if (!exitoso)
            {
                if (mensaje == "Usuario no encontrado")
                {
                    return NotFound(new { mensaje });
                }
                return BadRequest(new { mensaje });
            }

            _logger.LogInformation($"Usuario {id} eliminado por {User.FindFirst(ClaimTypes.Email)?.Value}");

            return NoContent();
        }

        /// <summary>
        /// Obtiene los roles disponibles para el usuario actual
        /// </summary>
        [HttpGet("roles")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [ProducesResponseType(typeof(List<RolDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<RolDTO>>> ObtenerRolesDisponibles()
        {
            if (EsConsulta())
            {
                return Forbid();
            }

            var roles = await _usuarioService.ObtenerRolesDisponiblesParaUsuarioAsync(ObtenerRolIdActual() ?? 0);
            return Ok(roles);
        }
    }
}
