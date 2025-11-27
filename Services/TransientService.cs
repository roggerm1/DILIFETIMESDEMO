// TransientService.cs
// Implementación de Transient que genera un GUID en construcción.

namespace DiLifetimesDemo.Services;
public class TransientService : ITransientService
{
    public string Id { get; } = System.Guid.NewGuid().ToString();
}
