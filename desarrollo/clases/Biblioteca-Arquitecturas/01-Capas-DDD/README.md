# Capas con DDD

**Idea:** separar por responsabilidad. Cada capa usa a la de abajo.

```
Biblioteca.Api  (presentación)
      |
      v
Biblioteca.Application  (casos de uso)
      |                \
      v                 v
Biblioteca.Infrastructure ---> Biblioteca.Domain  (reglas)
```

| Proyecto | Capa | Contenido |
|---|---|---|
| `Biblioteca.Api` | Presentación | `PrestamosController`, `Program.cs` |
| `Biblioteca.Application` | Aplicación | `PrestamoAppService` (los dos casos de uso) |
| `Biblioteca.Domain` | Dominio | `Socio`, `Prestamo`, excepciones de negocio |
| `Biblioteca.Infrastructure` | Infraestructura | `SocioRepository` y `NotificadorConsola` (clases concretas) |

## Lo que hay que ver

- `PrestamoAppService` recibe **clases concretas** (`SocioRepository`, `NotificadorConsola`) en su constructor. No hay interfaces.
- No hay puerto de reloj: usa `DateTime.UtcNow` directamente.
- `Application` referencia a `Infrastructure`: la capa de arriba conoce a la de abajo.
- En `Program.cs` se registran las clases concretas.

## Qué cuesta esta decisión

- Para probar el caso de uso hacen falta las clases reales de infraestructura.
- Para cambiar el almacenamiento hay que abrir la capa de aplicación.
- `Infrastructure` tiene que referenciar a `Domain` para construir las entidades. Esa flecha cruzada es la señal de que las capas clásicas llegan a su límite. La forma de resolverlo es invertir la dependencia con interfaces, y eso ya es la arquitectura hexagonal.

## Ejecutar

```
dotnet run --project src/Biblioteca.Api --urls http://localhost:5000
```
