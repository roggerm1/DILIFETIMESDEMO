# DiLifetimesDemo (con Swagger)
Proyecto de demostración de lifetimes en ASP.NET Core (net8.0).

## Estructura
- Controllers/: Contiene los endpoints con Controllers (no Minimal API).
- Services/: Contiene las interfaces y clases para Transient, Scoped y Singleton.
- Program.cs: Registra servicios y configura Swagger.

## Endpoints
1. `GET /api/diagnostics/lifetimes` - Devuelve dos instancias de cada servicio para evidenciar su lifetime.
2. `GET /api/scopes/compare` - Compara scoped del request vs scoped resuelto en un scope manual.
3. `GET /api/singletons/safe-scoped` - Muestra cómo un Singleton resuelve un Scoped creando un scope temporal.

## Cómo ejecutar
1. `dotnet restore`
2. `dotnet build`
3. `dotnet run`
4. Abrir `https://localhost:5001/swagger` (o la URL que muestre la consola)

Comentarios en español incluidos en los archivos fuente.
