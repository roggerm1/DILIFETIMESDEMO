// ITransientService.cs
// Interfaz para el servicio TRANSIENT: su Id cambia en cada resolución.

namespace DiLifetimesDemo.Services;
public interface ITransientService
{
    string Id { get; }
}
