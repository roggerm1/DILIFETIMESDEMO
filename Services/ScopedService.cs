// ScopedService.cs
// Implementación de Scoped que genera un GUID en construcción.

namespace DiLifetimesDemo.Services;
public class ScopedService : IScopedService
{
    public string Id { get; } = System.Guid.NewGuid().ToString();
}
