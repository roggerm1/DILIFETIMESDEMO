// SingletonService.cs
// Implementación de Singleton que contiene un método para resolver un Scoped mediante un scope temporal.
// Esto evita inyectar un Scoped directamente en el Singleton (captured dependency).

namespace DiLifetimesDemo.Services;
public class SingletonService : ISingletonService
{
    public string Id { get; } = System.Guid.NewGuid().ToString();

    // Crea un scope temporal y resuelve el IScopedService dentro de él.
    public string GetScopedIdSafely(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var scoped = scope.ServiceProvider.GetRequiredService<IScopedService>();
        return scoped.Id;
    }
}
