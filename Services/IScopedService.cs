// IScopedService.cs
// Interfaz para el servicio SCOPED: misma instancia dentro del mismo request.

namespace DiLifetimesDemo.Services;
public interface IScopedService
{
    string Id { get; }
}
