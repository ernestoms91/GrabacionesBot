**TelegramRRelojBot**

Bot de Telegram ligero para enviar recordatorios y gestionar actualizaciones mediante la API de Telegram.

**Descripción**
- **Proyecto**: TelegramRRelojBot — un bot construido en .NET para interactuar con usuarios de Telegram y enviar audios.
- **Framework**: .NET 9.0 (según [TelegramRRelojBot.csproj](TelegramRRelojBot.csproj)).

**Requisitos**
- **SDK**: .NET 9.0 o superior instalado en la máquina.
- **Token**: Un token de bot de Telegram (obtenido de @BotFather).

**Configuración**
- **Archivo**: [appsettings.json](appsettings.json) — contiene la configuración usada por la aplicación.
- **Token**: Inserta tu token en `appsettings.json` o configúralo mediante variables de entorno según tu flujo de despliegue.

**Instalación y ejecución (local)**
- **Clonar**: Clona el repositorio y sitúate en la carpeta del proyecto.
- **Restaurar**: `dotnet restore`
- **Compilar**: `dotnet build`
- **Ejecutar**: `dotnet run`

**Ejecución con Docker**
- Si usas Docker y hay `docker-compose.yml`, construye y levanta el servicio con:

```bash
docker compose up --build
```

**Estructura relevante**
- **Archivo principal**: [Program.cs](Program.cs)
- **Configuración**: [appsettings.json](appsettings.json)
- **Handlers**: `Handlers/` — `UpdateHandler.cs`, `ErrorHandler.cs` (manejo de eventos y errores)
- **Services**: `Services/` — `AudioService.cs`, `KeyboardFactory.cs`
- **Infrastructure**: `Infrastructure/TelegramClientFactory.cs`

**Notas de seguridad**
- Nunca subas tokens ni secretos al repositorio. Considera añadir `appsettings.json` a `.gitignore` si guardas secretos localmente.

**Cómo contribuir**
- Abre un issue para discutir cambios grandes o envía un pull request con una breve descripción de tus cambios.


**Contacto**
- Para dudas o mejoras, abre un issue en el repositorio.

