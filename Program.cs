// Program.cs
// Comentarios: Punto de entrada. Registramos servicios con sus lifetimes y activamos Controllers + Swagger.

using DiLifetimesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Registro de servicios según el enunciado:
// - Transient: nueva instancia cada vez que se solicita.
// - Scoped: misma instancia dentro de un request.
// - Singleton: una única instancia durante toda la vida de la app.
builder.Services.AddTransient<ITransientService, TransientService>();
builder.Services.AddScoped<IScopedService, ScopedService>();
builder.Services.AddSingleton<ISingletonService, SingletonService>();

// Activar controllers y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Método provisto por Swashbuckle.AspNetCore

var app = builder.Build();

// Habilitar Swagger (documentación)
app.UseSwagger();
app.UseSwaggerUI();

// Mapear controllers
app.MapControllers();

app.Run();
