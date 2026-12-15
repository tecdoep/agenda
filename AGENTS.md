# AGENTS.md

Instrucciones para agentes de código trabajando en este repositorio. Responde en español; el repo y sus docs están en español.

## Comandos

Backend (.NET 10, desde la raíz):
```powershell
dotnet run --project Agenda        # perfil https: https://localhost:7069 (Swagger en /swagger); http: :5008
dotnet test                        # xUnit; Agenda.Test no compila (namespaces erróneos, preexistente)
dotnet test --filter NombreTest    # un solo test
```

Frontend (desde `agendafront/`):
```powershell
npm run dev      # Vite, sirve bajo base path /agenda/
npm run build    # ejecuta tsc -b primero: un error de tipos rompe el build
npm run lint
```

CI/CD: `origin` = `github.com/tecdoep/agenda`. Ramas `main` y `develop` (PRs de develop → main); los push a `main` disparan `.github/workflows/deploy.yml` (build + FTP a producción, usa secrets `FTP_SERVER`, `FTP_USERNAME`, `FTP_PASSWORD`, `FTP_API_DIR`). `Agenda/web.config` versionado quita WebDAV y el workflow verifica que el publish lo preserve.

## Configuración de arranque (el API crashea sin esto)

`Agenda/Program.cs` lanza excepción al iniciar si no existen: `ConnectionStrings:DBAgenda`, `ConnectionStrings:DBGestion` y `JWT:Key` (mínimo 32 caracteres). Colocarlos en:
- `Agenda/appsettings.Local.json` (gitignored; Program.cs lo carga con `reloadOnChange`)
- user secrets o variables de entorno (`ConnectionStrings__DBAgenda`, etc.)

`Agenda/appsettings.json` está commiteado pero con valores vacíos — no poner secretos ahí. `Agenda/uploads/*` también está gitignored.

Frontend: la URL del API viene de `agendafront/.env` → `VITE_API_BASE_URL` (local: `https://localhost:7069/api`). El `.env` real está gitignored; hay `.env.example`.

## Estructura (solución `Agenda.sln`, 6 proyectos + front)

| Carpeta | Rol |
|---|---|
| `Agenda/` | Host API: `Program.cs` (toda la DI vive aquí, sin auto-scan), Controllers, Security, uploads |
| `Agenda.Core/` | Models, DTOs, Enums, Interfaces, Reports |
| `Agenda.Db/` | Acceso a datos con ADO.NET puro |
| `Agenda.Infrastructure/` | Services, BackgroundServices, Mappers |
| `Agenda.Test/` | xUnit (stub) |
| `agendafront/` | React 19 + Vite 7 + TS: Radix/shadcn, Tailwind 3, TanStack Query/Table, react-hook-form + zod, FullCalendar, axios, react-router-dom 7 |

## Reglas de arquitectura (de `architecture.md`, verificar contra código)

- Clean Architecture. Sin EF Core ni ORM: SQL crudo vía `Microsoft.Data.SqlClient`.
- Dos bases de datos: `AgendaSqlExecutor` (DBAgenda) y `OtraBaseSqlExecutor` (DBGestion) — elegir el executor correcto al crear repositorios.
- Controllers sin lógica de negocio; Services sin SQL directo; Repositories solo acceso a datos; DTOs nunca en Domain; DI obligatoria.
- Todo repositorio/servicio nuevo se registra manualmente en `Program.cs`.
- `IEventoService` está decorado: el registro de DI envuelve `EventoService` en `EventoServiceNotificationDecorator` — no reemplazar el registro directo.
- Background services hospedados: `RefreshTokenCleanupService`, `EmailSenderHostedService`.
- Rate limiters nombrados: `Login` (5/min), `Strict` (10/min) — aplicar con `[EnableRateLimiting]`.
- Reportes (Word/Excel/PDF) vía `ReportGeneratorFactory`.

## Acceso a datos (gotchas de SQL Server 2008)

- Las BD son **SQL Server 2008 RTM** (`BD_Agenda` / `BDGestion2026`): no hay `OFFSET/FETCH` ni `STRING_SPLIT`.
- **Nunca** generar `IN (@id0, @id1, ...)` con cientos de ids: SQL 2008 tarda segundos compilando el plan. Usar `IdsXml.ToParameter(lista)` (parámetro único `SqlDbType.Xml`) con el patrón `col IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))`.
- El parámetro XML **debe** enviarse como `SqlDbType.Xml`; como `nvarchar` + `CAST` la misma consulta tarda ~12 s en vez de ~50 ms. `SqlExecutor` soporta valores `SqlParameter` en el diccionario de parámetros.
- Mantener `Microsoft.Data.SqlClient` ≥ 6.1.8: la 6.1.3 tiene un bug que hace que cada conexión física nueva tarde ~5 s contra SQL 2008.
- `sql/` contiene scripts de índices/diagnóstico que el dueño ejecuta manualmente (no hay migraciones automáticas).
- Caché de salida: los endpoints `[Authorize]` solo se cachean con la política `UserPolicy` (`Agenda/Security/UserOutputCachePolicy.cs`, varía por claim `id`). `UseAuthentication` y `UseAuthorization` deben ir antes de `UseOutputCache`. Tras escribir, evictar por tag (`EvictByTagAsync`).

## Convenciones frontend

- Alias de path: `@/` → `agendafront/src/`.
- Componentes < 300 líneas; lógica reutilizable en custom hooks; evitar prop drilling.
- No hay tests en el frontend; verificar cambios con `npm run build` + `npm run lint`.

## Otras fuentes de instrucciones

- `.github/copilot-instructions.md`: usar sintaxis C# 12/13, estilo .NET 9.
- `architecture.md` dice "ASP.NET Core 8" — está desactualizado; el target real es `net10.0` (ver csproj).

## Regla de flujo de git (obligatoria)

- **Pedir autorización al usuario antes de CUALQUIER `git push` a ramas remotas** (`origin/*`). Hacer commit local está bien; push solo con permiso explícito.
