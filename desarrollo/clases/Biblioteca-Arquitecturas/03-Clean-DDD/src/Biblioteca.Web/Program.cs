using Biblioteca.Domain;
using Biblioteca.Infrastructure;
using Biblioteca.UseCases.ConsultarPrestamos;
using Biblioteca.UseCases.Gateways;
using Biblioteca.UseCases.PrestarLibro;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Círculo externo (frameworks y drivers): aquí se conectan los gateways con sus implementaciones.
builder.Services.AddSingleton<ISocioRepository, SocioRepositoryEnMemoria>();
builder.Services.AddSingleton<INotificacionesGateway, NotificacionesConsola>();
builder.Services.AddSingleton<IRelojGateway, RelojDelSistema>();
builder.Services.AddScoped<PrestarLibroInteractor>();
builder.Services.AddScoped<ConsultarPrestamosInteractor>();

var app = builder.Build();
app.MapControllers();
app.Run();
