using Biblioteca.Adapters.In.Rest;
using Biblioteca.Adapters.Out;
using Biblioteca.Application.Ports.In;
using Biblioteca.Application.Ports.Out;
using Biblioteca.Application.UseCases;
using Biblioteca.Domain;

var builder = WebApplication.CreateBuilder(args);

// Adaptador de ENTRADA: se "enchufa" el adaptador REST (vive en otro proyecto).
builder.Services.AddControllers().AddApplicationPart(typeof(PrestamosController).Assembly);

// RAÍZ DE COMPOSICIÓN: el único lugar que conecta cada puerto con su adaptador.
builder.Services.AddSingleton<ISocioRepository, SocioRepositoryEnMemoria>();
builder.Services.AddSingleton<INotificador, NotificadorConsola>();
builder.Services.AddSingleton<IReloj, RelojDelSistema>();
builder.Services.AddScoped<IPrestarLibro, PrestarLibro>();
builder.Services.AddScoped<IConsultarPrestamosActivos, ConsultarPrestamosActivos>();

var app = builder.Build();
app.MapControllers();
app.Run();
