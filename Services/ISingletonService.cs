// ISingletonService.cs
// Interfaz para el servicio SINGLETON: instancia única en toda la aplicación.
// Incluye método para obtener un Scoped de manera segura (sin captive dependency).

namespace DiLifetimesDemo.Services;
public interface ISingletonService
{
    string Id { get; }
    string GetScopedIdSafely(IServiceProvider provider);
}
