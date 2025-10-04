# Student CRUD API

Una API REST completa para gestionar estudiantes, desarrollada con .NET 8.0, Entity Framework Core, MySQL y Docker para fines educativos.

## 🚀 Características

- **CRUD Completo**: Crear, leer, actualizar y eliminar estudiantes
- **Base de datos MySQL**: Almacenamiento persistente con Entity Framework Core
- **Contenedorización**: Docker y Docker Compose para despliegue fácil
- **Documentación API**: Swagger/OpenAPI integrado
- **Validaciones**: Validación de datos de entrada
- **Búsqueda**: Endpoint para buscar estudiantes por nombre, email o carrera
- **Logging**: Sistema de logs integrado
- **CORS**: Configurado para desarrollo frontend

## 🛠️ Tecnologías Utilizadas

- **.NET 8.0** - Framework web
- **Entity Framework Core** - ORM
- **MySQL 8.0** - Base de datos
- **Docker & Docker Compose** - Contenedorización
- **Swagger** - Documentación de API
- **phpMyAdmin** - Administrador de base de datos (opcional)

## 📋 Requisitos Previos

- Docker y Docker Compose instalados
- Puerto 5000, 3306 y 8080 disponibles

## 🚀 Instalación y Ejecución

### 1. Clonar el repositorio (si aplica)
```bash
git clone <url-del-repositorio>
cd StudentCRUD
```

### 2. Ejecutar con Docker Compose
```bash
# Construir y ejecutar todos los servicios
docker-compose up --build

# Ejecutar en segundo plano
docker-compose up -d --build
```

### 3. Verificar la instalación

Una vez que los contenedores estén ejecutándose:

- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **phpMyAdmin**: http://localhost:8080 (usuario: root, contraseña: rootpassword)

## 📊 Estructura del Proyecto

```
StudentCRUD/
├── Controllers/
│   └── StudentsController.cs     # Controlador API REST
├── Data/
│   └── ApplicationDbContext.cs   # Contexto de Entity Framework
├── DTOs/
│   └── StudentDtos.cs           # Objetos de transferencia de datos
├── Models/
│   └── Student.cs               # Modelo de datos del estudiante
├── mysql-init/
│   └── 01-init.sql             # Script de inicialización de BD
├── docker-compose.yml          # Configuración de Docker Compose
├── Dockerfile                  # Configuración de contenedor .NET
├── Program.cs                  # Punto de entrada de la aplicación
├── StudentCRUD.csproj         # Archivo de proyecto .NET
└── appsettings.json           # Configuración de la aplicación
```

## 🔌 Endpoints de la API

### Obtener todos los estudiantes
```http
GET /api/students
```

### Obtener un estudiante por ID
```http
GET /api/students/{id}
```

### Crear un nuevo estudiante
```http
POST /api/students
Content-Type: application/json

{
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "phone": "string",
  "dateOfBirth": "2023-01-01",
  "major": "string"
}
```

### Actualizar un estudiante
```http
PUT /api/students/{id}
Content-Type: application/json

{
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "phone": "string",
  "dateOfBirth": "2023-01-01",
  "major": "string"
}
```

### Eliminar un estudiante
```http
DELETE /api/students/{id}
```

### Buscar estudiantes
```http
GET /api/students/search?term=juan
```

## 📝 Modelo de Datos

### Student
```csharp
{
  "id": 1,
  "firstName": "Juan",
  "lastName": "Pérez",
  "email": "juan.perez@example.com",
  "phone": "555-0001",
  "dateOfBirth": "2000-01-15",
  "major": "Ingeniería de Software",
  "createdAt": "2023-01-01T00:00:00Z",
  "updatedAt": "2023-01-01T00:00:00Z",
  "fullName": "Juan Pérez",
  "age": 23
}
```

## 🧪 Datos de Prueba

La aplicación incluye datos de prueba que se insertan automáticamente:

1. Juan Pérez - Ingeniería de Software
2. María García - Ciencias de la Computación
3. Carlos López - Ingeniería de Sistemas
4. Ana Martínez - Matemáticas
5. Luis Rodríguez - Física

## 🔧 Configuración

### Variables de Entorno

- `ASPNETCORE_ENVIRONMENT`: Entorno de ejecución (Development, Production)
- `ConnectionStrings__DefaultConnection`: Cadena de conexión a MySQL

### Configuración de Base de Datos

La cadena de conexión predeterminada:
```
Server=mysql;Database=StudentDB;User=root;Password=rootpassword;
```

## 📱 Uso con Swagger

1. Navega a http://localhost:5000/swagger
2. Explora todos los endpoints disponibles
3. Prueba las operaciones CRUD directamente desde la interfaz
4. Revisa los esquemas de datos y respuestas

## 🐳 Comandos Docker Útiles

```bash
# Ver logs de todos los servicios
docker-compose logs

# Ver logs de un servicio específico
docker-compose logs studentcrud_api

# Parar todos los servicios
docker-compose down

# Parar y eliminar volúmenes
docker-compose down -v

# Reconstruir solo la API
docker-compose up --build studentcrud_api

# Ejecutar comandos en el contenedor de MySQL
docker-compose exec mysql mysql -u root -p StudentDB
```

## 🔍 Troubleshooting

### Problema: Puerto ocupado
```bash
# Verificar qué proceso usa el puerto
lsof -i :5000
lsof -i :3306

# Cambiar puertos en docker-compose.yml si es necesario
```

### Problema: Error de conexión a MySQL
1. Verificar que el contenedor de MySQL esté saludable
2. Revisar los logs: `docker-compose logs mysql`
3. Asegurar que la aplicación espere a que MySQL esté listo

### Problema: No se crean las tablas
1. Verificar las migraciones de Entity Framework
2. Revisar los logs de la aplicación
3. Verificar la cadena de conexión

## 🎯 Próximos Pasos

Este proyecto está diseñado para fines educativos. Algunas mejoras que podrías implementar:

1. **Autenticación y Autorización**: JWT tokens
2. **Paginación**: Para listas grandes de estudiantes
3. **Validaciones avanzadas**: Reglas de negocio más complejas
4. **Unit Tests**: Pruebas unitarias e integración
5. **Frontend**: Aplicación web o móvil
6. **Migraciones**: Sistema de migraciones de base de datos
7. **Caching**: Redis para mejorar performance
8. **Monitoring**: Health checks y métricas

## 📄 Licencia

Este proyecto es para fines educativos.

## 🤝 Contribuciones

¡Las contribuciones son bienvenidas! Este es un proyecto educativo perfecto para:
- Estudiantes aprendiendo .NET Core
- Desarrolladores explorando Docker
- Personas interesadas en APIs REST

---

## 📚 Recursos de Aprendizaje

- [Documentación oficial de .NET](https://docs.microsoft.com/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Docker Documentation](https://docs.docker.com/)
- [MySQL Documentation](https://dev.mysql.com/doc/)

¡Feliz aprendizaje! 🚀# dotnet-crud
