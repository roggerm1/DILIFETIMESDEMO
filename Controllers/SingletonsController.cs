// SingletonsController.cs
// Controlador que demuestra cómo el Singleton resuelve un Scoped de forma segura.

using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/singletons")]
public class SingletonsController : ControllerBase
{
    private readonly ISingletonService _singleton;
    private readonly IServiceProvider _provider;

    public SingletonsController(ISingletonService singleton, IServiceProvider provider)
    {
        _singleton = singleton;
        _provider = provider;
    }

    [HttpGet("safe-scoped")]
    public IActionResult SafeScoped()
    {
        // Pedimos al singleton que cree un scope temporal y resuelva el scoped ahí
        var scopedId = _singleton.GetScopedIdSafely(_provider);

        return Ok(new
        {
            singleton_id = _singleton.Id,
            scoped_resuelto_desde_singleton = scopedId
        });
    }
}
