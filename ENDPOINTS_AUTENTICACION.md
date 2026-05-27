# Documentación de Endpoints de Autenticación y Usuarios

## Visión General

Esta API implementa un sistema completo de autenticación con:
- ✅ Registro de usuarios con validaciones
- ✅ Login con tokens JWT
- ✅ Hash de contraseñas con BCrypt
- ✅ Control de permisos basado en roles
- ✅ Tokens con información de permisos

## Roles del Sistema

1. **Consulta** (RolId: 1)
   - Permisos: Lectura únicamente
   - Puede: Ver información del inventario

2. **Administrador nivel 1** (RolId: 2)
   - Permisos: Lectura, Escritura, Edición
   - Puede: Crear, editar y eliminar registros
   - NO puede: Crear nuevos usuarios

3. **Administrador nivel 2** (RolId: 3)
   - Permisos: Lectura, Escritura, Edición, Crear Usuarios, Eliminar Usuarios, Editar Roles
   - Puede: Todo, incluyendo crear nuevos usuarios

## Departamentos Disponibles

1. Dirección
2. Subdirección Académica
3. Servicios Administrativos
4. Recursos Financieros
5. Departamento de Vinculación con el sector productivo
6. Servicios Escolares Matutino
7. Servicios Escolares Vespertino
8. Departamento de Servicios Docentes Matutino
9. Departamento de Servicios Docentes Vespertino

## Endpoints

### 1. Login (Público)
**POST** `/api/usuarios/login`

Autentica un usuario y devuelve un token JWT.

**Request:**
```json
{
  "correo": "usuario@ejemplo.com",
  "contraseña": "password123"
}
```

**Response (200 OK):**
```json
{
  "exitoso": true,
  "mensaje": "Login exitoso",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "usuario": {
    "usuarioId": 1,
    "nombre": "Juan Pérez",
    "correo": "juan@ejemplo.com",
    "rolId": 3,
    "rolNombre": "Administrador nivel 2",
    "departamentoId": 1,
    "departamentoNombre": "Dirección",
    "activo": true
  }
}
```

**Response (401 Unauthorized):**
```json
{
  "exitoso": false,
  "mensaje": "Correo o contraseña incorrectos"
}
```

---

### 2. Registrar Usuario (Solo Admin Nivel 2)
**POST** `/api/usuarios/registrar`

Registra un nuevo usuario en el sistema. Requiere autenticación y permisos de Admin Nivel 2.

**Headers:**
```
Authorization: Bearer <JWT_TOKEN>
```

**Request:**
```json
{
  "nombre": "Carlos López",
  "correo": "carlos@ejemplo.com",
  "contraseña": "MiPassword123!",
  "confirmarContraseña": "MiPassword123!",
  "rolId": 2,
  "departamentoId": 3
}
```

**Response (201 Created):**
```json
{
  "exitoso": true,
  "mensaje": "Usuario registrado exitosamente",
  "usuario": {
    "usuarioId": 2,
    "nombre": "Carlos López",
    "correo": "carlos@ejemplo.com",
    "rolId": 2,
    "rolNombre": "Administrador nivel 1",
    "departamentoId": 3,
    "departamentoNombre": "Servicios Administrativos",
    "activo": true
  }
}
```

**Response (400 Bad Request):**
```json
{
  "exitoso": false,
  "mensaje": "El correo ya está registrado en el sistema"
}
```

**Response (403 Forbidden):**
```
El usuario no tiene permisos para crear usuarios
```

---

### 3. Obtener Usuario por ID
**GET** `/api/usuarios/{id}`

Obtiene la información de un usuario específico.

**Headers:**
```
Authorization: Bearer <JWT_TOKEN>
```

**Response (200 OK):**
```json
{
  "usuarioId": 1,
  "nombre": "Juan Pérez",
  "correo": "juan@ejemplo.com",
  "rolId": 3,
  "rolNombre": "Administrador nivel 2",
  "departamentoId": 1,
  "departamentoNombre": "Dirección",
  "activo": true
}
```

**Response (404 Not Found):**
```json
{
  "mensaje": "Usuario no encontrado"
}
```

---

### 4. Obtener Todos los Usuarios (Solo Admins)
**GET** `/api/usuarios`

Obtiene la lista de todos los usuarios. Requiere ser Admin Nivel 1 o 2.

**Headers:**
```
Authorization: Bearer <JWT_TOKEN>
```

**Response (200 OK):**
```json
[
  {
    "usuarioId": 1,
    "nombre": "Juan Pérez",
    "correo": "juan@ejemplo.com",
    "rolId": 3,
    "rolNombre": "Administrador nivel 2",
    "departamentoId": 1,
    "departamentoNombre": "Dirección",
    "activo": true
  },
  {
    "usuarioId": 2,
    "nombre": "Carlos López",
    "correo": "carlos@ejemplo.com",
    "rolId": 2,
    "rolNombre": "Administrador nivel 1",
    "departamentoId": 3,
    "departamentoNombre": "Servicios Administrativos",
    "activo": true
  }
]
```

---

### 5. Obtener Perfil del Usuario Autenticado
**GET** `/api/usuarios/perfil/me`

Obtiene la información del usuario actualmente autenticado.

**Headers:**
```
Authorization: Bearer <JWT_TOKEN>
```

**Response (200 OK):**
```json
{
  "usuarioId": 1,
  "nombre": "Juan Pérez",
  "correo": "juan@ejemplo.com",
  "rolId": 3,
  "rolNombre": "Administrador nivel 2",
  "departamentoId": 1,
  "departamentoNombre": "Dirección",
  "activo": true
}
```

---

## Estructura del JWT Token

El token JWT contiene los siguientes claims:

```json
{
  "aud": "InventarioAPIUsers",
  "iss": "InventarioAPI",
  "NameIdentifier": "1",
  "Email": "usuario@ejemplo.com",
  "Name": "Juan Pérez",
  "RolId": "3",
  "RolNombre": "Administrador nivel 2",
  "DepartamentoId": "1",
  "DepartamentoNombre": "Dirección",
  "Activo": "true",
  "Permiso": [
    "lectura",
    "escritura",
    "edicion",
    "crear_usuarios",
    "eliminar_usuarios",
    "editar_roles"
  ],
  "exp": 1645612800,
  "iat": 1645609200
}
```

## Validaciones

### Contraseña
- Mínimo 8 caracteres
- Máximo 255 caracteres

### Correo
- Debe ser un email válido
- Debe ser único en el sistema

### Nombre
- Mínimo 3 caracteres
- Máximo 100 caracteres

## Códigos de Estado HTTP

| Código | Significado |
|--------|------------|
| 200 | Solicitud exitosa |
| 201 | Recurso creado exitosamente |
| 400 | Solicitud inválida (errores de validación) |
| 401 | No autenticado o credenciales inválidas |
| 403 | Autenticado pero sin permisos |
| 404 | Recurso no encontrado |
| 500 | Error interno del servidor |

## Flujo de Autenticación

1. **Registro**: Un Admin Nivel 2 crea un nuevo usuario con `POST /api/usuarios/registrar`
2. **Login**: El usuario inicia sesión con `POST /api/usuarios/login`
3. **Token**: El servidor devuelve un JWT con los datos del usuario y permisos
4. **Uso**: El cliente incluye el token en el header `Authorization: Bearer <TOKEN>`
5. **Validación**: El servidor verifica el token en cada solicitud protegida

## Ejemplo de Uso en Frontend

```javascript
// 1. Login
const loginResponse = await fetch('http://localhost:5000/api/usuarios/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    correo: 'usuario@ejemplo.com',
    contraseña: 'password123'
  })
});

const loginData = await loginResponse.json();
const token = loginData.token;

// 2. Usar el token en solicitudes protegidas
const perfilResponse = await fetch('http://localhost:5000/api/usuarios/perfil/me', {
  headers: {
    'Authorization': `Bearer ${token}`
  }
});

const perfil = await perfilResponse.json();
console.log(perfil);
```

## Seguridad

- ✅ Las contraseñas se hashean con BCrypt
- ✅ Los tokens JWT se firman con HMAC SHA256
- ✅ Los tokens expiran después de 60 minutos (configurable)
- ✅ Los datos sensibles no se incluyen en el token
- ✅ CORS configurado para permitir múltiples orígenes
- ✅ Validaciones de entrada en todos los endpoints

## Configuración (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost; database=inventario; user=root; password=3g1nmLnw!;"
  },
  "JwtSettings": {
    "SecretKey": "tu_clave_secreta_super_larga_y_segura_minimo_32_caracteres_para_hs256_2024",
    "Issuer": "InventarioAPI",
    "Audience": "InventarioAPIUsers",
    "ExpirationMinutes": 60
  }
}
```

⚠️ **IMPORTANTE**: Cambia la `SecretKey` en producción por una clave más segura y mantén la confidencialidad.
