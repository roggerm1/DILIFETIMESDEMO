// DiagnosticsController.cs
// Controlador que devuelve dos instancias de cada servicio para probar lifetimes.

using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    private readonly ITransientService _t1;
    private readonly ITransientService _t2;
    private readonly IScopedService _s1;
    private readonly IScopedService _s2;
    private readonly ISingletonService _g1;
    private readonly ISingletonService _g2;

    // Se inyectan dos veces los mismos tipos para demostrar el comportamiento:
    // - Transient: dos ids distintos en el mismo request.
    // - Scoped: dos ids iguales en el mismo request.
    // - Singleton: dos ids iguales siempre.
    public DiagnosticsController(
        ITransientService t1,
        ITransientService t2,
        IScopedService s1,
        IScopedService s2,
        ISingletonService g1,
        ISingletonService g2)
    {
        _t1 = t1; _t2 = t2;
        _s1 = s1; _s2 = s2;
        _g1 = g1; _g2 = g2;
    }

    [HttpGet("lifetimes")]
    public IActionResult GetLifetimes()
    {
        return Ok(new
        {
            transient1 = _t1.Id,
            transient2 = _t2.Id,
            scoped1 = _s1.Id,
            scoped2 = _s2.Id,
            singleton1 = _g1.Id,
            singleton2 = _g2.Id
        });
    }
}
