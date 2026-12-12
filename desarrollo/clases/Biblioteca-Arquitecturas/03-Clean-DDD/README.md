# Clean Architecture con DDD

**Idea:** círculos concéntricos. Las dependencias del código solo apuntan hacia el centro. El caso de uso no devuelve datos: le habla a un presentador.

```
Biblioteca.Web ----------> Biblioteca.UseCases ---> Biblioteca.Domain
(controladores,                  ^                        ^
 presentadores,                  |                        |
 composición)  Biblioteca.Infrastructure -----------------+
```

| Proyecto | Círculo | Contenido |
|---|---|---|
| `Biblioteca.Domain` | Entidades | `Socio`, `Prestamo`, excepciones, `ISocioRepository` |
| `Biblioteca.UseCases` | Casos de uso | Interactores, requests y responses, puertos de salida (`I...OutputPort`) y gateways |
| `Biblioteca.Infrastructure` | Gateways y frameworks | `SocioRepositoryEnMemoria`, `NotificacionesConsola`, `RelojDelSistema` |
| `Biblioteca.Web` | Adaptadores de interfaz y frameworks | Controladores, presentadores y `Program.cs` |

## Lo que hay que ver

- El interactor **no devuelve nada y no lanza excepciones hacia afuera**: cada resultado posible es un método del puerto de salida (`Prestado`, `SocioNoEncontrado`, `ReglaDeNegocioRota`).
- El **presentador** (en `Web/Presenters`) convierte ese resultado en la respuesta HTTP. Por eso el controlador no decide códigos de estado.
- Los datos que cruzan la frontera son `Request` y `Response` simples, nunca entidades.
- Las interfaces que necesita el caso de uso se llaman **gateways** y viven en `UseCases/Gateways`.

## Qué se gana

- El caso de uso no sabe que existe HTTP: cambiar la forma de presentar el resultado (JSON, consola, otra API) es escribir otro presentador.
- Es la estructura más estricta de las tres: más piezas, a cambio de más aislamiento.

## Ejecutar

```
dotnet run --project src/Biblioteca.Web --urls http://localhost:5000
```
