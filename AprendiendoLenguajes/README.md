# AprendiendoLenguajes

Una aplicación completa para el aprendizaje de idiomas con reconocimiento de voz desarrollada en .NET 8 y Azure.

## ?? Descripción

AprendiendoLenguajes es una plataforma moderna de aprendizaje de idiomas que utiliza tecnologías de reconocimiento de voz y Azure para proporcionar una experiencia educativa interactiva y personalizada. La aplicación permite a los usuarios aprender nuevos idiomas a través de cursos estructurados, ejercicios de pronunciación y seguimiento del progreso.

## ??? Arquitectura del Proyecto

El proyecto sigue una arquitectura de Clean Architecture con Domain-Driven Design (DDD):

```
AprendiendoLenguajes/
??? AprendiendoLenguajes.Domain/          # Entidades del dominio y lógica de negocio
??? AprendiendoLenguajes.Application/     # Casos de uso y servicios de aplicación
??? AprendiendoLenguajes.Infrastructure/  # Implementaciones de infraestructura
??? AprendiendoLenguajes.Functions/       # Azure Functions (API)
```

### Tecnologías Utilizadas

- **.NET 8**: Framework principal
- **Azure Functions v4**: API serverless
- **Azure PostgreSQL**: Base de datos
- **Azure App Service**: Frontend
- **Azure Cognitive Services**: Reconocimiento de voz
- **Entity Framework Core**: ORM
- **Clean Architecture**: Patrón arquitectural

## ?? Características Principales

- **Reconocimiento de Voz**: Evaluación de pronunciación en tiempo real
- **Cursos Estructurados**: Contenido organizado por niveles de dificultad
- **Seguimiento de Progreso**: Monitoreo detallado del avance del usuario
- **Múltiples Idiomas**: Soporte para diversos idiomas
- **Ejercicios Interactivos**: Diferentes tipos de ejercicios (pronunciación, escucha, lectura)
- **Puntuación y Feedback**: Sistema de evaluación automática

## ?? Modelo de Datos

### Entidades Principales

- **User**: Gestión de usuarios y perfiles
- **Language**: Idiomas disponibles en la plataforma
- **Course**: Cursos organizados por idioma y nivel
- **Lesson**: Lecciones dentro de cada curso
- **Exercise**: Ejercicios específicos con diferentes tipos
- **VoiceRecording**: Grabaciones de voz con evaluación
- **UserProgress**: Seguimiento del progreso del usuario

### Tipos de Ejercicios

- Pronunciación
- Escucha (Listening)
- Lectura (Reading)
- Conversación
- Vocabulario

## ?? Configuración del Entorno de Desarrollo

### Prerrequisitos

- .NET 8 SDK
- Visual Studio 2022 o VS Code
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

3. **Configurar variables de entorno**
   - Crear archivo `local.settings.json` en el proyecto Functions
   - Configurar cadenas de conexión a PostgreSQL
   - Configurar claves de Azure Cognitive Services

4. **Ejecutar migraciones de base de datos**
   ```bash
   dotnet ef database update
   ```

5. **Ejecutar el proyecto**
   ```bash
   dotnet run --project AprendiendoLenguajes.Functions
   ```

## ??? Base de Datos

La aplicación utiliza Azure PostgreSQL como base de datos principal con las siguientes tablas:

- `Users`: Información de usuarios
- `Languages`: Idiomas disponibles
- `Courses`: Cursos de idiomas
- `Lessons`: Lecciones de cursos
- `Exercises`: Ejercicios de lecciones
- `VoiceRecordings`: Grabaciones de voz de usuarios
- `UserLanguages`: Relación usuarios-idiomas
- `UserProgresses`: Progreso de usuarios

## ??? Servicios de Azure

### Azure Functions
- **API RESTful**: Endpoints para la aplicación
- **Procesamiento de Audio**: Análisis de grabaciones de voz
- **Autenticación**: Gestión de usuarios

### Azure Cognitive Services
- **Speech-to-Text**: Conversión de voz a texto
- **Pronunciation Assessment**: Evaluación de pronunciación
- **Language Understanding**: Procesamiento de lenguaje natural

### Azure Storage
- **Blob Storage**: Almacenamiento de archivos de audio
- **File Storage**: Contenido estático

## ?? Frontend

El frontend será desplegado en Azure App Service y consumirá la API de Azure Functions para:

- Gestión de usuarios y autenticación
- Navegación por cursos y lecciones
- Grabación y reproducción de audio
- Visualización del progreso
- Ejercicios interactivos

## ?? Seguridad

- Autenticación basada en JWT
- Validación de entrada en todos los endpoints
- Cifrado de datos sensibles
- Configuración segura de Azure

## ?? Roadmap

### Fase 1 (MVP)
- [x] Modelo de datos básico
- [ ] API de usuarios y autenticación
- [ ] CRUD de cursos y lecciones
- [ ] Integración básica con Speech Services

### Fase 2
- [ ] Sistema de ejercicios completo
- [ ] Evaluación de pronunciación
- [ ] Dashboard de progreso
- [ ] Frontend responsive

### Fase 3
- [ ] Gamificación
- [ ] Social features
- [ ] Análisis avanzado de datos
- [ ] Mobile app

## ?? Contribución

1. Fork el proyecto
2. Crear una rama feature (`git checkout -b feature/AmazingFeature`)
3. Commit los cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## ?? Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## ?? Contacto

- **Desarrollador**: [Tu Nombre]
- **Email**: [tu-email@ejemplo.com]
- **GitHub**: [@fuminicodes](https://github.com/fuminicodes)

## ?? Agradecimientos

- Azure por los servicios en la nube
- Microsoft por .NET 8
- Comunidad open source por las librerías utilizadas

---

? Si este proyecto te resulta útil, ¡dale una estrella en GitHub!