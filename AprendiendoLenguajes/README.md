# AprendiendoLenguajes

Una aplicación completa para el aprendizaje de idiomas con reconocimiento de voz desarrollada en .NET 8 y Azure.

## ?? Descripción

AprendiendoLenguajes es una plataforma moderna de aprendizaje de idiomas que utiliza tecnologías de reconocimiento de voz y Azure para proporcionar una experiencia educativa interactiva y personalizada. La aplicación permite a los usuarios aprender nuevos idiomas a través de cursos estructurados, ejercicios de pronunciación y seguimiento del progreso.

## ??? Arquitectura del Proyecto

El proyecto sigue una arquitectura de Clean Architecture con Domain-Driven Design (DDD) y patrón CQRS:

```
AprendiendoLenguajes/
??? AprendiendoLenguajes.Domain/          # Entidades del dominio y lógica de negocio
??? AprendiendoLenguajes.Application/     # Casos de uso, Commands, Queries y DTOs
??? AprendiendoLenguajes.Infrastructure/  # Implementaciones de infraestructura (EF Core, Dapper, PostgreSQL)
??? AprendiendoLenguajes.Functions/       # Azure Functions (API)
```

### Tecnologías Utilizadas

- **.NET 8**: Framework principal
- **Azure Functions v4**: API serverless
- **PostgreSQL**: Base de datos principal
- **Azure App Service**: Frontend
- **Azure Cognitive Services**: Reconocimiento de voz
- **Entity Framework Core**: ORM para operaciones de escritura (Commands)
- **Dapper**: Micro-ORM para operaciones de lectura optimizadas (Queries)
- **Npgsql**: Proveedor PostgreSQL para .NET
- **MediatR**: Patrón Mediator para CQRS y eventos de dominio
- **Serilog**: Logging estructurado
- **Clean Architecture**: Patrón arquitectural
- **Domain-Driven Design (DDD)**: Enfoque de diseño
- **CQRS**: Separación de comandos y consultas

## ?? Características Principales

- **Reconocimiento de Voz**: Evaluación de pronunciación en tiempo real
- **Cursos Estructurados**: Contenido organizado por niveles de dificultad
- **Seguimiento de Progreso**: Monitoreo detallado del avance del usuario
- **Múltiples Idiomas**: Soporte para diversos idiomas
- **Ejercicios Interactivos**: Diferentes tipos de ejercicios (pronunciación, escucha, lectura)
- **Puntuación y Feedback**: Sistema de evaluación automática
- **Eventos de Dominio**: Arquitectura basada en eventos para mayor flexibilidad
- **CQRS con Dapper**: Consultas optimizadas para mejor rendimiento
- **Manejo de Errores Centralizado**: Middleware personalizado para Azure Functions
- **Logging Estructurado**: Telemetría completa con Serilog y Application Insights
- **Configuración Robusta**: Options Pattern y Connection Factory

## ??? Modelo de Datos

### Entidades Principales

- **User**: Gestión de usuarios y perfiles
- **Language**: Idiomas disponibles en la plataforma
- **Course**: Cursos organizados por idioma y nivel
- **Lesson**: Lecciones dentro de cada curso
- **Exercise**: Ejercicios específicos con diferentes tipos
- **VoiceRecording**: Grabaciones de voz con evaluación automática
- **UserProgress**: Seguimiento del progreso del usuario
- **UserLanguage**: Relación entre usuarios e idiomas que están aprendiendo

### Tipos de Ejercicios

- **Pronunciation** (1): Ejercicios de pronunciación
- **Listening** (2): Ejercicios de comprensión auditiva
- **Reading** (3): Ejercicios de lectura
- **Conversation** (4): Ejercicios de conversación
- **Vocabulary** (5): Ejercicios de vocabulario

## ?? Arquitectura CQRS

La aplicación implementa el patrón CQRS (Command Query Responsibility Segregation) para optimizar el rendimiento:

### Commands (Escritura)
- **Entity Framework Core**: Para operaciones de escritura, actualizaciones y transacciones
- **Repository Pattern**: Abstracción para comandos de escritura
- **Unit of Work**: Gestión de transacciones complejas

### Queries (Lectura)
- **Dapper**: Micro-ORM para consultas SQL optimizadas
- **Connection Factory**: Gestión centralizada de conexiones
- **Read Repositories**: Repositorios específicos para operaciones de lectura
- **DTOs**: Objetos de transferencia de datos para consultas complejas

### Beneficios de CQRS

- **Rendimiento**: Consultas SQL optimizadas con Dapper
- **Escalabilidad**: Separación de responsabilidades de lectura y escritura
- **Flexibilidad**: Diferentes modelos para comandos y consultas
- **Mantenibilidad**: Código más limpio y especializado

### Estructura de Repositorios

```csharp
// Comandos (Escritura) - Entity Framework
IRepository<T>              -> Repository<T>
IUserRepository            -> UserRepository
ICourseRepository          -> CourseRepository

// Consultas (Lectura) - Dapper
IReadRepository<T>         -> ReadRepository<T>
IUserReadRepository        -> UserReadRepository
ICourseReadRepository      -> CourseReadRepository
IUserProgressReadRepository -> UserProgressReadRepository

// Infraestructura
IDbConnectionFactory       -> DbConnectionFactory
DatabaseOptions            -> Configuración centralizada
```

## ??? Manejo de Errores

El proyecto implementa un sistema robusto de manejo de errores:

### Excepciones Personalizadas
- **ApplicationException**: Clase base para todas las excepciones del dominio
- **ValidationException**: Errores de validación de datos
- **NotFoundException**: Recursos no encontrados
- **UnauthorizedException**: Errores de autorización
- **ConflictException**: Conflictos de estado o recursos duplicados

### Middleware de Excepciones
- **ExceptionMiddleware**: Intercepta y maneja todas las excepciones en Azure Functions
- **Respuestas estructuradas**: JSON consistente para todos los errores
- **Logging automático**: Registro detallado de errores para debugging
- **Códigos HTTP apropiados**: Mapeo correcto de excepciones a códigos de estado

```csharp
// Ejemplo de respuesta de error
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Error de validación en 'Email': El email es requerido",
    "details": {
      "PropertyName": "Email",
      "ValidationError": "El email es requerido"
    },
    "timestamp": "2024-01-15T10:30:00Z"
  }
}
```

## ?? Configuración del Entorno de Desarrollo

### Prerrequisitos

- .NET 8 SDK
- Visual Studio 2022 o VS Code
- PostgreSQL 13+ (local o Azure Database for PostgreSQL)
- Azure CLI
- Cuenta de Azure

### Instalación Local

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/fuminicodes/AprendiendoLenguajes.git
   cd AprendiendoLenguajes
   ```

2. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configurar PostgreSQL**
   - Instalar PostgreSQL localmente o usar Azure Database for PostgreSQL
   - Crear base de datos: `CREATE DATABASE AprendiendoLenguajes;`

4. **Configurar variables de entorno**
   - Crear archivo `local.settings.json` en el proyecto Functions
   - Configurar cadena de conexión a PostgreSQL:
     ```json
     {
       "IsEncrypted": false,
       "Values": {
         "AzureWebJobsStorage": "UseDevelopmentStorage=true",
         "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
         "ConnectionStrings__DefaultConnection": "Host=localhost;Database=AprendiendoLenguajes;Username=tu_usuario;Password=tu_password",
         "Database__ConnectionString": "Host=localhost;Database=AprendiendoLenguajes;Username=tu_usuario;Password=tu_password",
         "Database__CommandTimeout": "30",
         "Database__MaxRetryCount": "3",
         "Database__EnableDetailedErrors": "false",
         "Database__EnableSensitiveDataLogging": "false"
       }
     }
     ```
   - Configurar claves de Azure Cognitive Services

5. **Ejecutar migraciones de base de datos**
   ```bash
   dotnet ef database update --project AprendiendoLenguajes.Infrastructure
   ```

6. **Ejecutar el proyecto**
   ```bash
   dotnet run --project AprendiendoLenguajes.Functions
   ```

## ??? Base de Datos (PostgreSQL)

La aplicación utiliza PostgreSQL como base de datos principal con las siguientes tablas:

### Tablas Principales
- **Users**: Información de usuarios y perfiles
- **Languages**: Idiomas disponibles en la plataforma
- **Courses**: Cursos de idiomas organizados por dificultad
- **Lessons**: Lecciones individuales dentro de cada curso
- **Exercises**: Ejercicios específicos con diferentes tipos
- **VoiceRecordings**: Grabaciones de voz con puntuaciones de precisión y pronunciación
- **UserLanguages**: Relación many-to-many entre usuarios e idiomas
- **UserProgresses**: Seguimiento detallado del progreso de los usuarios

### Configuraciones de Entity Framework
El proyecto incluye configuraciones específicas para cada entidad usando `IEntityTypeConfiguration<T>`:
- Restricciones de longitud para campos de texto
- Índices optimizados para consultas frecuentes
- Relaciones con comportamientos de eliminación apropiados
- Conversión automática de enums
- Precisión decimal para puntuaciones
- Políticas de retry y timeout configurables

### Optimizaciones con Dapper
- **Connection Factory**: Gestión centralizada de conexiones
- **Consultas SQL raw**: Optimizadas específicamente para PostgreSQL
- **DTOs especializados**: Para consultas que combinan múltiples tablas
- **Conexiones directas**: Sin overhead de ORM para operaciones de lectura
- **Proyecciones optimizadas**: Solo los campos necesarios en cada consulta

## ?? Servicios de Azure

### Azure Functions
- **API RESTful**: Endpoints para la aplicación
- **Procesamiento de Audio**: Análisis de grabaciones de voz
- **Autenticación**: Gestión de usuarios y sesiones
- **Middleware personalizado**: Manejo centralizado de errores

### Azure Cognitive Services
- **Speech-to-Text**: Conversión de voz a texto
- **Pronunciation Assessment**: Evaluación automática de pronunciación
- **Language Understanding**: Procesamiento de lenguaje natural

### Azure Database for PostgreSQL
- **Base de datos principal**: Almacenamiento de datos de la aplicación
- **Escalabilidad**: Configuración flexible según demanda
- **Backup automático**: Respaldo y recuperación de datos
- **Health checks**: Monitoreo automático de conectividad

### Azure Storage
- **Blob Storage**: Almacenamiento de archivos de audio y contenido multimedia
- **File Storage**: Contenido estático y recursos

### Azure Application Insights
- **Telemetría**: Monitoreo de performance y errores
- **Logging estructurado**: Integración con Serilog
- **Métricas personalizadas**: Seguimiento de KPIs del negocio

## ?? Frontend

El frontend será desplegado en Azure App Service y consumirá la API de Azure Functions para:

- Gestión de usuarios y autenticación
- Navegación por cursos y lecciones
- Grabación y reproducción de audio
- Visualización del progreso personalizado
- Ejercicios interactivos con feedback inmediato

## ?? Seguridad

- Autenticación basada en JWT
- Validación de entrada en todos los endpoints
- Excepciones personalizadas para manejo seguro de errores
- Cifrado de datos sensibles
- Configuración segura de Azure
- Protección de datos personales según GDPR
- Logging seguro sin exposición de datos sensibles

## ?? Patrones de Diseño Implementados

- **Clean Architecture**: Separación clara de responsabilidades
- **Domain-Driven Design**: Modelado del dominio rico
- **CQRS**: Separación de comandos y consultas con EF Core y Dapper
- **Event Sourcing**: Eventos de dominio para auditoría
- **Repository Pattern**: Abstracciones separadas para lectura y escritura
- **Unit of Work**: Gestión de transacciones para comandos
- **Mediator Pattern**: MediatR para desacoplar requests/handlers
- **Factory Pattern**: Connection Factory para gestión de conexiones
- **Options Pattern**: Configuración tipada y validada
- **Middleware Pattern**: Manejo centralizado de excepciones

## ??? Roadmap

### Fase 1 (MVP) ?
- [x] Modelo de datos completo
- [x] Configuraciones de Entity Framework
- [x] Arquitectura base con Clean Architecture
- [x] Eventos de dominio
- [x] Implementación CQRS con Entity Framework y Dapper
- [x] Repositorios de lectura optimizados
- [x] DTOs para consultas complejas
- [x] Connection Factory para Dapper
- [x] Excepciones personalizadas
- [x] Middleware de manejo de errores
- [x] Logging estructurado con Serilog
- [x] Configuración robusta con Options Pattern
- [ ] API de usuarios y autenticación
- [ ] CRUD de cursos y lecciones
- [ ] Integración básica con Speech Services

### Fase 2 ??
- [ ] Sistema de ejercicios completo
- [ ] Evaluación automática de pronunciación
- [ ] Dashboard de progreso personalizado
- [ ] Frontend responsive con React/Angular
- [ ] Sistema de notificaciones
- [ ] Caché distribuido para consultas frecuentes
- [ ] Health checks completos
- [ ] Monitoreo de performance de consultas

### Fase 3 ??
- [ ] Gamificación y badges
- [ ] Features sociales (comunidad, chat)
- [ ] Análisis avanzado con ML
- [ ] Mobile app (React Native/MAUI)
- [ ] Integración con servicios externos
- [ ] Read replicas para optimización de consultas
- [ ] Event Store para análisis histórico
- [ ] Caché distribuido con Redis

## ?? Testing

El proyecto incluirá:
- **Unit Tests**: Para lógica de dominio y handlers
- **Integration Tests**: Para infraestructura, Entity Framework y Dapper
- **API Tests**: Para endpoints de Azure Functions y middleware
- **Performance Tests**: Para consultas Dapper y commands EF Core
- **End-to-End Tests**: Para flujos completos de usuario
- **Exception Tests**: Para validar el manejo correcto de errores

## ?? Contribución

1. Fork el proyecto
2. Crear una rama feature (`git checkout -b feature/AmazingFeature`)
3. Commit los cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

### Estándares de Código
- Seguir las convenciones de C# y .NET
- Implementar tests unitarios para nueva funcionalidad
- Documentar APIs con comentarios XML
- Usar Entity Framework Core migrations para cambios de esquema
- Optimizar consultas SQL en repositorios Dapper
- Mantener separación clara entre Commands y Queries
- Implementar manejo apropiado de excepciones
- Usar logging estructurado para debugging

### Guías para CQRS

#### Commands (Escritura)
- Usar Entity Framework Core y repositorios de escritura
- Implementar validación de dominio
- Manejar transacciones con Unit of Work
- Publicar eventos de dominio
- Lanzar excepciones personalizadas para errores

#### Queries (Lectura)
- Usar Dapper para consultas optimizadas
- Utilizar Connection Factory para gestión de conexiones
- Crear DTOs específicos para cada consulta
- Optimizar SQL para PostgreSQL
- Evitar N+1 queries con proyecciones apropiadas
- Implementar manejo de errores en consultas

#### Manejo de Errores
- Usar excepciones personalizadas del dominio
- Proporcionar mensajes de error claros y útiles
- Incluir detalles relevantes para debugging
- Evitar exponer información sensible en errores
- Registrar errores con contexto suficiente

## ?? Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## ?? Contacto

- **Desarrollador**: [fuminicodes]
- **GitHub**: [@fuminicodes](https://github.com/fuminicodes)
- **Repository**: [AprendiendoLenguajes](https://github.com/fuminicodes/AprendiendoLenguajes)

## ?? Agradecimientos

- Azure por los servicios en la nube
- Microsoft por .NET 8 y Entity Framework Core
- PostgreSQL por la base de datos robusta
- Npgsql por el excelente proveedor de EF Core
- Dapper por el micro-ORM eficiente
- MediatR por el patrón Mediator
- Serilog por el logging estructurado
- Comunidad open source por las librerías utilizadas

---

? Si este proyecto te resulta útil, ¡dale una estrella en GitHub!

## ?? Notas de Desarrollo

### Comandos Útiles

```bash
# Restaurar dependencias
dotnet restore

# Crear nueva migración
dotnet ef migrations add NombreMigracion --project AprendiendoLenguajes.Infrastructure

# Aplicar migraciones
dotnet ef database update --project AprendiendoLenguajes.Infrastructure

# Ejecutar tests
dotnet test

# Compilar solución
dotnet build

# Ejecutar Functions localmente
func start --project AprendiendoLenguajes.Functions
```

### Estructura de Conexión PostgreSQL
```
Host=localhost;Database=AprendiendoLenguajes;Username=postgres;Password=tu_password;Port=5432
```

### Ejemplos de Consultas CQRS

#### Command (Escritura con EF Core)
```csharp
// Crear usuario con manejo de errores
try
{
    var user = new User(email, firstName, lastName);
    await _userRepository.AddAsync(user);
    await _unitOfWork.SaveChangesAsync();
}
catch (Exception ex) when (ex.Message.Contains("duplicate"))
{
    throw ConflictException.AlreadyExists("User", email);
}
```

#### Query (Lectura con Dapper)
```csharp
// Obtener progreso del usuario con cursos
try
{
    var progress = await _userProgressReadRepository
        .GetCoursesWithProgressByUserIdAsync(userId);
    
    if (!progress.Any())
        throw NotFoundException.For<UserProgress>(userId);
        
    return progress;
}
catch (Exception ex) when (!(ex is ApplicationException))
{
    _logger.LogError(ex, "Error querying user progress for {UserId}", userId);
    throw;
}
```

### Ejemplos de Manejo de Excepciones

```csharp
// Validación
if (string.IsNullOrEmpty(request.Email))
    throw ValidationException.For(nameof(request.Email), "El email es requerido");

// Recurso no encontrado
var user = await _userRepository.GetByIdAsync(id);
if (user == null)
    throw NotFoundException.For<User>(id);

// Conflicto
if (await _userRepository.GetByEmailAsync(request.Email) != null)
    throw ConflictException.AlreadyExists("User", request.Email);

// Autorización
if (!userCanAccess)
    throw UnauthorizedException.AccessDenied(userId, "access_course");
```

### Paquetes NuGet Principales

#### Infrastructure
- `Microsoft.EntityFrameworkCore.Design`
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Dapper`
- `Npgsql`
- `Microsoft.Extensions.Options.ConfigurationExtensions`
- `Microsoft.Extensions.Diagnostics.HealthChecks`

#### Application
- `MediatR`
- `Microsoft.Extensions.DependencyInjection.Abstractions`
- `Microsoft.Azure.Functions.Worker`
- `Microsoft.Azure.Functions.Worker.Extensions.Http`

#### Functions
- `Microsoft.Azure.Functions.Worker`
- `Microsoft.Azure.Functions.Worker.Extensions.Http`
- `Microsoft.ApplicationInsights.WorkerService`
- `Serilog.Extensions.Hosting`
- `Serilog.Sinks.ApplicationInsights`

### Convenciones de Naming

#### Entity Framework (Commands)
- Repositorios: `IUserRepository`, `UserRepository`
- Entidades: `User`, `Course`, `UserProgress`
- Configuraciones: `UserConfiguration`

#### Dapper (Queries)
- Repositorios: `IUserReadRepository`, `UserReadRepository`
- DTOs: `UserProgressDto`, `CourseWithProgressDto`
- Tablas: Usar comillas dobles para PostgreSQL `"Users"`

#### Excepciones
- Clase base: `ApplicationException`
- Específicas: `ValidationException`, `NotFoundException`, etc.
- Códigos: `VALIDATION_ERROR`, `NOT_FOUND`, `CONFLICT`

### Configuración de Logging

```json
{
  "Serilog": {
    "Using": ["Serilog.Sinks.Console", "Serilog.Sinks.ApplicationInsights"],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "ApplicationInsights" }
    ],
    "Enrich": ["FromLogContext"]
  }
}