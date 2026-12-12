using Biblioteca.Application;
using Biblioteca.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// En capas se registran CLASES CONCRETAS: cada capa conoce a la de abajo.
builder.Services.AddSingleton<SocioRepository>();
builder.Services.AddSingleton<NotificadorConsola>();
builder.Services.AddScoped<PrestamoAppService>();

var app = builder.Build();
app.MapControllers();
app.Run();
