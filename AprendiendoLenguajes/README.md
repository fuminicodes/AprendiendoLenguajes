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
         "ConnectionStrings__DefaultConnection": "Host=localhost;Database=AprendiendoLenguajes;Username=tu_usuario;Password=tu_password"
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

### Optimizaciones con Dapper
- **Consultas SQL raw**: Optimizadas específicamente para PostgreSQL
- **DTOs especializados**: Para consultas que combinan múltiples tablas
- **Conexiones directas**: Sin overhead de ORM para operaciones de lectura
- **Proyecciones optimizadas**: Solo los campos necesarios en cada consulta

## ?? Servicios de Azure

### Azure Functions
- **API RESTful**: Endpoints para la aplicación
- **Procesamiento de Audio**: Análisis de grabaciones de voz
- **Autenticación**: Gestión de usuarios y sesiones

### Azure Cognitive Services
- **Speech-to-Text**: Conversión de voz a texto
- **Pronunciation Assessment**: Evaluación automática de pronunciación
- **Language Understanding**: Procesamiento de lenguaje natural

### Azure Database for PostgreSQL
- **Base de datos principal**: Almacenamiento de datos de la aplicación
- **Escalabilidad**: Configuración flexible según demanda
- **Backup automático**: Respaldo y recuperación de datos

### Azure Storage
- **Blob Storage**: Almacenamiento de archivos de audio y contenido multimedia
- **File Storage**: Contenido estático y recursos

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
- Cifrado de datos sensibles
- Configuración segura de Azure
- Protección de datos personales según GDPR

## ?? Patrones de Diseño Implementados

- **Clean Architecture**: Separación clara de responsabilidades
- **Domain-Driven Design**: Modelado del dominio rico
- **CQRS**: Separación de comandos y consultas con EF Core y Dapper
- **Event Sourcing**: Eventos de dominio para auditoría
- **Repository Pattern**: Abstracciones separadas para lectura y escritura
- **Unit of Work**: Gestión de transacciones para comandos
- **Mediator Pattern**: MediatR para desacoplar requests/handlers

## ??? Roadmap

### Fase 1 (MVP) ?
- [x] Modelo de datos completo
- [x] Configuraciones de Entity Framework
- [x] Arquitectura base con Clean Architecture
- [x] Eventos de dominio
- [x] Implementación CQRS con Entity Framework y Dapper
- [x] Repositorios de lectura optimizados
- [x] DTOs para consultas complejas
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
- [ ] Monitoreo de performance de consultas

### Fase 3 ??
- [ ] Gamificación y badges
- [ ] Features sociales (comunidad, chat)
- [ ] Análisis avanzado con ML
- [ ] Mobile app (React Native/MAUI)
- [ ] Integración con servicios externos
- [ ] Read replicas para optimización de consultas
- [ ] Event Store para análisis histórico

## ?? Testing

El proyecto incluirá:
- **Unit Tests**: Para lógica de dominio y handlers
- **Integration Tests**: Para infraestructura, Entity Framework y Dapper
- **API Tests**: Para endpoints de Azure Functions
- **Performance Tests**: Para consultas Dapper y commands EF Core
- **End-to-End Tests**: Para flujos completos de usuario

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

### Guías para CQRS

#### Commands (Escritura)
- Usar Entity Framework Core y repositorios de escritura
- Implementar validación de dominio
- Manejar transacciones con Unit of Work
- Publicar eventos de dominio

#### Queries (Lectura)
- Usar Dapper para consultas optimizadas
- Crear DTOs específicos para cada consulta
- Optimizar SQL para PostgreSQL
- Evitar N+1 queries con proyecciones apropiadas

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
// Crear usuario
var user = new User(email, firstName, lastName);
await _userRepository.AddAsync(user);
await _unitOfWork.SaveChangesAsync();
```

#### Query (Lectura con Dapper)
```csharp
// Obtener progreso del usuario con cursos
var progress = await _userProgressReadRepository
    .GetCoursesWithProgressByUserIdAsync(userId);
```

### Paquetes NuGet Principales

#### Infrastructure
- `Microsoft.EntityFrameworkCore.Design`
- `Npgsql.EntityFrameworkCore.PostgreSQL`
- `Dapper`
- `Npgsql`

#### Application
- `MediatR`
- `Microsoft.Extensions.DependencyInjection.Abstractions`

#### Functions
- `Microsoft.Azure.Functions.Worker`
- `Microsoft.Azure.Functions.Worker.Extensions.Http`
- `Microsoft.ApplicationInsights.WorkerService`

### Convenciones de Naming

#### Entity Framework (Commands)
- Repositorios: `IUserRepository`, `UserRepository`
- Entidades: `User`, `Course`, `UserProgress`
- Configuraciones: `UserConfiguration`

#### Dapper (Queries)
- Repositorios: `IUserReadRepository`, `UserReadRepository`
- DTOs: `UserProgressDto`, `CourseWithProgressDto`
- Tablas: Usar comillas dobles para PostgreSQL `"Users"`