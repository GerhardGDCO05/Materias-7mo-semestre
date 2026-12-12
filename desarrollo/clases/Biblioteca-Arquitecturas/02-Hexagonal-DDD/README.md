# Hexagonal (puertos y adaptadores) con DDD

**Idea:** el interior define interfaces (puertos) y el exterior las implementa (adaptadores). Todas las flechas apuntan hacia adentro.

```
Biblioteca.Adapters.In.Rest ---+
                               v
                    Biblioteca.Application ---> Biblioteca.Domain
                               ^                      ^
Biblioteca.Adapters.Out -------+----------------------+

Biblioteca.Host  (referencia a todos, solo para armar las piezas)
```

| Proyecto | Rol | Contenido |
|---|---|---|
| `Biblioteca.Domain` | Interior | `Socio`, `Prestamo`, excepciones, `ISocioRepository` |
| `Biblioteca.Application` | Interior | Puertos de entrada (`Ports/In`), puertos de salida (`Ports/Out`) y casos de uso (`UseCases`) |
| `Biblioteca.Adapters.In.Rest` | Adaptador de entrada | `PrestamosController` |
| `Biblioteca.Adapters.Out` | Adaptadores de salida | `SocioRepositoryEnMemoria`, `NotificadorConsola`, `RelojDelSistema` |
| `Biblioteca.Host` | Raíz de composición | `Program.cs` |

## Lo que hay que ver

- El caso de uso `PrestarLibro` solo recibe **interfaces**: `ISocioRepository`, `INotificador`, `IReloj`.
- Los puertos de salida los define el interior (`Ports/Out`); los adaptadores del proyecto `Adapters.Out` los implementan. La flecha va hacia adentro.
- El controlador usa los **puertos de entrada** (`IPrestarLibro`, `IConsultarPrestamosActivos`), no las clases.
- El adaptador REST tiene su propio modelo (`PrestarLibroHttpRequest`) y lo traduce al comando del puerto.
- `Program.cs` es el único lugar que sabe qué adaptador se conecta a cada puerto.

## Qué se gana

- Cambiar el almacenamiento o el canal de aviso es crear un adaptador y cambiar una línea en `Host`. El interior no se toca.
- El caso de uso se prueba con dobles de los puertos, sin infraestructura.

## Ejecutar

```
dotnet run --project src/Biblioteca.Host --urls http://localhost:5000
```
