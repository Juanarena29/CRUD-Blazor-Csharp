# CE - Centro Deportivo (Blazor Server)

Proyecto académico CRUD para gestión de eventos deportivos, personas, usuarios y reservas. Incluye capa de aplicación con casos de uso, repositorios EF Core con SQLite y UI Blazor Server.

## Estructura
- `CE.Aplicacion/`: entidades, validadores, casos de uso y contratos de repositorio/servicios.
- `CE.Repositorios/`: implementación de repositorios y servicio de autorización sobre EF Core + SQLite (`RepositorioContext`).
- `CE.UI/`: aplicación Blazor Server (componentes, modelos de formularios, registro de DI en `Program.cs`).
- Datos de ejemplo: `datos_prueba.sql`, `Eventos.csv`, `Personas.csv`, `Reservas.csv`.

## Requisitos
- .NET 8 SDK

## Configuración y ejecución
1. Restaurar dependencias y compilar:
   ```bash
   dotnet build CE.sln
   ```
2. Ejecutar la UI (Blazor Server):
   ```bash
   dotnet run --project CE.UI/CE.UI.csproj
   ```
3. Base de datos: SQLite se inicializa automáticamente en `RepositorioSqlite.Inicializar()` con `EnsureCreated()`; se usa `RepositorioProyecto.sqlite` en el directorio de trabajo. El repositorio incluye una versión pre-poblada con personas, eventos y reservas de prueba (sin usuarios).

## Credenciales y datos
- No se incluyen credenciales por defecto. Cree un usuario desde la UI de registro. El primer usuario obtiene todos los permisos (ver `UsuarioAltaUseCase`).
- Los CSV/SQL provistos son de prueba (personas, eventos y reservas), sin usuarios, para que cada ejecutor cree su propio usuario inicial. La base SQLite incluida ya está cargada con esos datos de ejemplo.
- Las capturas de estadísticas incluidas fueron generadas con Power BI sobre esos datos de prueba.

## Calidad y lineamientos
- Compilación limpia (sin warnings) con `dotnet build`.
- Validaciones de dominio centralizadas en validadores de la capa de aplicación.
- Manejo de permisos vía `ServicioAutorizacion` y la relación `UsuarioPermisos`.

## Notas de seguridad
- No hay secrets en el repo ni credenciales hardcodeadas.
- `appsettings*.json` contienen configuración de desarrollo.


