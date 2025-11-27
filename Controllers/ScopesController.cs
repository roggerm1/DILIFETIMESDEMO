// ScopesController.cs
// Controlador que compara el IScopedService del request vs. uno resuelto en un scope manual.

using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers;

[ApiController]
[Route("api/scopes")]
public class ScopesController : ControllerBase
{
    private readonly IServiceProvider _provider;
    private readonly IScopedService _scopedInRequest;

    public ScopesController(IServiceProvider provider, IScopedService scopedInRequest)
    {
        _provider = provider;
        _scopedInRequest = scopedInRequest;
    }

    [HttpGet("compare")]
    public IActionResult Compare()
    {
        // Crear un scope manual aquí dentro del endpoint
        using var scope = _provider.CreateScope();
        var scopedManual = scope.ServiceProvider.GetRequiredService<IScopedService>();

        return Ok(new
        {
            scoped_request = _scopedInRequest.Id,
            scoped_manual = scopedManual.Id
        });
    }
}
