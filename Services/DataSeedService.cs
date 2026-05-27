using InventarioAPI.Data;
using InventarioAPI.Models;

namespace InventarioAPI.Services
{
    public class DataSeedService
    {
        private readonly InventarioContext _context;
        private readonly ILogger<DataSeedService> _logger;

        public DataSeedService(InventarioContext context, ILogger<DataSeedService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Inicializa los datos de referencia (roles, departamentos, categorías y estados)
        /// </summary>
        public async Task InitializeSeedDataAsync()
        {
            try
            {
                // Crear roles si no existen
                if (!_context.Roles.Any())
                {
                    var roles = new List<Rol>
                    {
                        new Rol { rol_id = 1, nombre = "Consulta", descripcion = "Usuario con permisos de lectura únicamente" },
                        new Rol { rol_id = 2, nombre = "Administrador nivel 1", descripcion = "Administrador que puede crear y editar registros, pero no usuarios" },
                        new Rol { rol_id = 3, nombre = "Administrador nivel 2", descripcion = "Administrador total con permisos para crear usuarios y gestionar roles" }
                    };

                    await _context.Roles.AddRangeAsync(roles);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Roles inicializados correctamente");
                }

                // Crear departamentos si no existen
                if (!_context.Departamentos.Any())
                {
                    var departamentos = new List<Departamento>
                    {
                        new Departamento { departamento_id = 1, nombre = "Dirección", descripcion = "Dirección General" },
                        new Departamento { departamento_id = 2, nombre = "Subdirección Académica", descripcion = "Subdirección Académica" },
                        new Departamento { departamento_id = 3, nombre = "Servicios Administrativos", descripcion = "Servicios Administrativos" },
                        new Departamento { departamento_id = 4, nombre = "Recursos Financieros", descripcion = "Recursos Financieros" },
                        new Departamento { departamento_id = 5, nombre = "Departamento de Vinculación con el sector productivo", descripcion = "Vinculación con el sector productivo" },
                        new Departamento { departamento_id = 6, nombre = "Servicios Escolares Matutino", descripcion = "Servicios Escolares Turno Matutino" },
                        new Departamento { departamento_id = 7, nombre = "Servicios Escolares Vespertino", descripcion = "Servicios Escolares Turno Vespertino" },
                        new Departamento { departamento_id = 8, nombre = "Departamento de Servicios Docentes Matutino", descripcion = "Servicios Docentes Turno Matutino" },
                        new Departamento { departamento_id = 9, nombre = "Departamento de Servicios Docentes Vespertino", descripcion = "Servicios Docentes Turno Vespertino" }
                    };

                    await _context.Departamentos.AddRangeAsync(departamentos);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Departamentos inicializados correctamente");
                }

                // Crear categorías si no existen
                if (!_context.Categorias.Any())
                {
                    var categorias = new List<Categoria>
                    {
                        new Categoria { nombre = "Mobiliario", descripcion = "Artículos de mobiliario (mesas, sillas, archivadores, etc.)" },
                        new Categoria { nombre = "Equipos", descripcion = "Equipos electrónicos y tecnológicos (computadoras, impresoras, etc.)" },
                        new Categoria { nombre = "Archivos", descripcion = "Sistemas de almacenamiento y archivos" }
                    };

                    await _context.Categorias.AddRangeAsync(categorias);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Categorías inicializadas correctamente");
                }

                // Crear ubicaciones si no existen
                if (!_context.Ubicaciones.Any())
                {
                    var ubicaciones = new List<Ubicacion>
                    {
                        new Ubicacion { nombre = "Sala de Profesores", descripcion = "Sala principal de profesores" },
                        new Ubicacion { nombre = "Almacén General", descripcion = "Almacén principal del edificio" },
                        new Ubicacion { nombre = "Archivo Central", descripcion = "Archivo central de documentos" },
                        new Ubicacion { nombre = "Aula 301", descripcion = "Aula 301 del edificio principal" },
                        new Ubicacion { nombre = "Oficina RH-102", descripcion = "Oficina de Recursos Humanos 102" }
                    };

                    await _context.Ubicaciones.AddRangeAsync(ubicaciones);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Ubicaciones inicializadas correctamente");
                }

                // Crear usuario de prueba si no existe
                if (!_context.Usuarios.Any(u => u.correo == "admin@escuela.edu"))
                {
                    var usuarioPrueba = new Usuario
                    {
                        nombre = "Administrador",
                        correo = "admin@escuela.edu",
                        contraseña = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        rol_id = 3, // Administrador nivel 2
                        departamento_id = 1, // Dirección
                        activo = true
                    };

                    await _context.Usuarios.AddAsync(usuarioPrueba);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Usuario de prueba creado: admin@escuela.edu");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al inicializar datos de referencia: {ex.Message}");
            }
        }
    }
}
