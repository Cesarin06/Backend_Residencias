using InventarioAPI.Data;
using InventarioAPI.DTOs;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioAPI.Services
{
    public class UsuarioService
    {
        private readonly InventarioContext _context;
        private readonly AuthenticationService _authService;

        public UsuarioService(InventarioContext context, AuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema
        /// </summary>
        public async Task<(bool exitoso, string mensaje, UsuarioResponseDTO? usuario)> RegistrarUsuarioAsync(RegistroUsuarioDTO registro)
        {
            try
            {
                // Validar si el correo ya existe
                var usuarioExistente = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.correo == registro.Correo);

                if (usuarioExistente != null)
                {
                    return (false, "El correo ya está registrado en el sistema", null);
                }

                // Validar que el rol existe
                var rol = await _context.Roles.FirstOrDefaultAsync(r => r.rol_id == registro.RolId);
                if (rol == null)
                {
                    return (false, "El rol especificado no existe", null);
                }

                // Validar que el departamento existe
                var departamento = await _context.Departamentos
                    .FirstOrDefaultAsync(d => d.departamento_id == registro.DepartamentoId);
                if (departamento == null)
                {
                    return (false, "El departamento especificado no existe", null);
                }

                // Hash de la contraseña
                var contraseñaHash = _authService.HashPassword(registro.Contraseña);

                // Crear nuevo usuario
                var nuevoUsuario = new Usuario
                {
                    nombre = registro.Nombre,
                    correo = registro.Correo,
                    contraseña = contraseñaHash,
                    rol_id = registro.RolId,
                    departamento_id = registro.DepartamentoId,
                    activo = true
                };

                _context.Usuarios.Add(nuevoUsuario);
                await _context.SaveChangesAsync();

                var usuarioResponse = new UsuarioResponseDTO
                {
                    UsuarioId = nuevoUsuario.usuario_id,
                    Nombre = nuevoUsuario.nombre,
                    Correo = nuevoUsuario.correo,
                    RolId = nuevoUsuario.rol_id,
                    RolNombre = rol.nombre,
                    DepartamentoId = nuevoUsuario.departamento_id,
                    DepartamentoNombre = departamento.nombre,
                    Activo = nuevoUsuario.activo
                };

                return (true, "Usuario registrado exitosamente", usuarioResponse);
            }
            catch (Exception ex)
            {
                return (false, $"Error al registrar usuario: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Autentica un usuario y retorna un token JWT
        /// </summary>
        public async Task<(bool exitoso, string mensaje, string? token, UsuarioResponseDTO? usuario)> LoginAsync(LoginDTO login)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .Include(u => u.Rol)
                    .Include(u => u.Departamento)
                    .FirstOrDefaultAsync(u => u.correo == login.Correo);

                if (usuario == null)
                {
                    return (false, "Correo o contraseña incorrectos", null, null);
                }

                if (!usuario.activo)
                {
                    return (false, "El usuario está inactivo", null, null);
                }

                if (!_authService.VerifyPassword(login.Contraseña, usuario.contraseña))
                {
                    return (false, "Correo o contraseña incorrectos", null, null);
                }

                var token = _authService.GenerateJwtToken(usuario, usuario.Rol!, usuario.Departamento!);

                var usuarioResponse = new UsuarioResponseDTO
                {
                    UsuarioId = usuario.usuario_id,
                    Nombre = usuario.nombre,
                    Correo = usuario.correo,
                    RolId = usuario.rol_id,
                    RolNombre = usuario.Rol!.nombre,
                    DepartamentoId = usuario.departamento_id,
                    DepartamentoNombre = usuario.Departamento!.nombre,
                    Activo = usuario.activo
                };

                return (true, "Login exitoso", token, usuarioResponse);
            }
            catch (Exception ex)
            {
                return (false, $"Error al iniciar sesión: {ex.Message}", null, null);
            }
        }

        /// <summary>
        /// Obtiene un usuario por ID
        /// </summary>
        public async Task<UsuarioResponseDTO?> ObtenerUsuarioPorIdAsync(int usuarioId)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Departamento)
                .FirstOrDefaultAsync(u => u.usuario_id == usuarioId);

            if (usuario == null)
                return null;

            return new UsuarioResponseDTO
            {
                UsuarioId = usuario.usuario_id,
                Nombre = usuario.nombre,
                Correo = usuario.correo,
                RolId = usuario.rol_id,
                RolNombre = usuario.Rol!.nombre,
                DepartamentoId = usuario.departamento_id,
                DepartamentoNombre = usuario.Departamento!.nombre,
                Activo = usuario.activo
            };
        }

        /// <summary>
        /// Obtiene todos los usuarios
        /// </summary>
        public async Task<List<UsuarioResponseDTO>> ObtenerTodosLosUsuariosAsync()
        {
            return await ObtenerUsuariosAsync();
        }

        /// <summary>
        /// Obtiene los usuarios filtrados por rol
        /// </summary>
        public async Task<List<UsuarioResponseDTO>> ObtenerUsuariosPorRolAsync(int rolId)
        {
            return await ObtenerUsuariosAsync(rolId);
        }

        public async Task<List<RolDTO>> ObtenerRolesDisponiblesParaUsuarioAsync(int rolId)
        {
            if (rolId == 3)
            {
                return await _context.Roles
                    .Select(r => new RolDTO
                    {
                        RolId = r.rol_id,
                        Nombre = r.nombre,
                        Descripcion = r.descripcion
                    })
                    .ToListAsync();
            }

            if (rolId == 2)
            {
                return await _context.Roles
                    .Where(r => r.rol_id == 1)
                    .Select(r => new RolDTO
                    {
                        RolId = r.rol_id,
                        Nombre = r.nombre,
                        Descripcion = r.descripcion
                    })
                    .ToListAsync();
            }

            return new List<RolDTO>();
        }

        private async Task<List<UsuarioResponseDTO>> ObtenerUsuariosAsync(int? rolId = null)
        {
            var query = _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Departamento)
                .AsQueryable();

            if (rolId.HasValue)
            {
                query = query.Where(u => u.rol_id == rolId.Value);
            }

            return await query
                .Select(u => new UsuarioResponseDTO
                {
                    UsuarioId = u.usuario_id,
                    Nombre = u.nombre,
                    Correo = u.correo,
                    RolId = u.rol_id,
                    RolNombre = u.Rol!.nombre,
                    DepartamentoId = u.departamento_id,
                    DepartamentoNombre = u.Departamento!.nombre,
                    Activo = u.activo
                })
                .ToListAsync();
        }

        /// <summary>
        /// Edita los datos de un usuario
        /// </summary>
        public async Task<(bool exitoso, string mensaje, UsuarioResponseDTO? usuario)> EditarUsuarioAsync(int usuarioId, EditarUsuarioDTO edicion)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .Include(u => u.Rol)
                    .Include(u => u.Departamento)
                    .FirstOrDefaultAsync(u => u.usuario_id == usuarioId);

                if (usuario == null)
                {
                    return (false, "Usuario no encontrado", null);
                }

                // Validar correo único si se intenta cambiar
                if (!string.IsNullOrEmpty(edicion.Correo) && edicion.Correo != usuario.correo)
                {
                    var correoExistente = await _context.Usuarios
                        .FirstOrDefaultAsync(u => u.correo == edicion.Correo && u.usuario_id != usuarioId);

                    if (correoExistente != null)
                    {
                        return (false, "El correo ya está registrado en el sistema", null);
                    }

                    usuario.correo = edicion.Correo;
                }

                // Actualizar nombre si se proporciona
                if (!string.IsNullOrEmpty(edicion.Nombre))
                {
                    usuario.nombre = edicion.Nombre;
                }

                // Actualizar rol si se proporciona
                if (edicion.RolId.HasValue && edicion.RolId.Value != usuario.rol_id)
                {
                    var rol = await _context.Roles.FirstOrDefaultAsync(r => r.rol_id == edicion.RolId.Value);
                    if (rol == null)
                    {
                        return (false, "El rol especificado no existe", null);
                    }
                    usuario.rol_id = edicion.RolId.Value;
                }

                // Actualizar departamento si se proporciona
                if (edicion.DepartamentoId.HasValue && edicion.DepartamentoId.Value != usuario.departamento_id)
                {
                    var departamento = await _context.Departamentos
                        .FirstOrDefaultAsync(d => d.departamento_id == edicion.DepartamentoId.Value);
                    if (departamento == null)
                    {
                        return (false, "El departamento especificado no existe", null);
                    }
                    usuario.departamento_id = edicion.DepartamentoId.Value;
                }

                // Actualizar estado si se proporciona
                if (edicion.Activo.HasValue)
                {
                    usuario.activo = edicion.Activo.Value;
                }

                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();

                var usuarioResponse = new UsuarioResponseDTO
                {
                    UsuarioId = usuario.usuario_id,
                    Nombre = usuario.nombre,
                    Correo = usuario.correo,
                    RolId = usuario.rol_id,
                    RolNombre = usuario.Rol!.nombre,
                    DepartamentoId = usuario.departamento_id,
                    DepartamentoNombre = usuario.Departamento!.nombre,
                    Activo = usuario.activo
                };

                return (true, "Usuario editado exitosamente", usuarioResponse);
            }
            catch (Exception ex)
            {
                return (false, $"Error al editar usuario: {ex.Message}", null);
            }
        }

        /// <summary>
        /// Cambia la contraseña de un usuario
        /// </summary>
        public async Task<(bool exitoso, string mensaje)> CambiarContraseñaAsync(int usuarioId, CambiarContraseñaDTO cambio)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.usuario_id == usuarioId);

                if (usuario == null)
                {
                    return (false, "Usuario no encontrado");
                }

                // Validar contraseña actual
                if (!_authService.VerifyPassword(cambio.ContraseñaActual, usuario.contraseña))
                {
                    return (false, "La contraseña actual es incorrecta");
                }

                // Validar que la nueva contraseña coincide con la confirmación
                if (cambio.ContraseñaNueva != cambio.ConfirmarContraseña)
                {
                    return (false, "Las contraseñas no coinciden");
                }

                // Validar que la nueva contraseña sea diferente a la anterior
                if (_authService.VerifyPassword(cambio.ContraseñaNueva, usuario.contraseña))
                {
                    return (false, "La nueva contraseña debe ser diferente a la anterior");
                }

                // Hash de la nueva contraseña
                usuario.contraseña = _authService.HashPassword(cambio.ContraseñaNueva);

                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();

                return (true, "Contraseña cambiada exitosamente");
            }
            catch (Exception ex)
            {
                return (false, $"Error al cambiar contraseña: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un usuario del sistema
        /// </summary>
        public async Task<(bool exitoso, string mensaje)> EliminarUsuarioAsync(int usuarioId)
        {
            try
            {
                var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.usuario_id == usuarioId);

                if (usuario == null)
                {
                    return (false, "Usuario no encontrado");
                }

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();

                return (true, "Usuario eliminado exitosamente");
            }
            catch (Exception ex)
            {
                return (false, $"Error al eliminar usuario: {ex.Message}");
            }
        }
    }
}
