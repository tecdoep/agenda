# Arquitectura

Backend:
- ASP.NET Core 8
- Clean Architecture

Capas:
- API
- Application
- Domain
- Infrastructure

Reglas:
- Controllers no contienen lógica de negocio.
- Services no acceden directamente a SQL.
- Repositories sólo acceso a datos.
- DTOs nunca en Domain.
- Dependency Injection obligatoria.

Principios SOLID:
- SRP obligatorio
- DIP obligatorio
- OCP preferido

Frontend:
- React
- Componentes < 300 líneas
- Custom hooks para lógica reutilizable
- Evitar prop drilling