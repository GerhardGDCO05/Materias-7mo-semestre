# Una misma funcionalidad, tres arquitecturas

Este material acompaña la clase de Arquitectura de Software. Es la Biblioteca Central de la clase, con **la misma lógica de negocio** implementada tres veces:

| Carpeta | Arquitectura |
|---|---|
| `01-Capas-DDD` | Capas, con DDD |
| `02-Hexagonal-DDD` | Hexagonal (puertos y adaptadores), con DDD |
| `03-Clean-DDD` | Clean Architecture, con DDD |

Cada carpeta es una solución .NET independiente (`.sln`) con una API de **dos endpoints**:

| Endpoint | Tipo de caso de uso |
|---|---|
| `GET  /api/socios/{socioId}/prestamos` | Sin lógica de negocio: consulta y traduce |
| `POST /api/prestamos` | Con lógica de negocio: las reglas viven en `Socio.Prestar` |

Reglas del negocio: **R1** máximo 3 préstamos activos, **R2** plazo de 7 días, **R3** con multa pendiente no se presta.

## Qué NO cambia

La carpeta `Biblioteca.Domain` es **idéntica** en las tres soluciones (`Socio`, `Prestamo` y las excepciones de negocio). La única diferencia es que en hexagonal y Clean existe `ISocioRepository`. Las respuestas HTTP también son idénticas: mismos códigos y mismos mensajes. Eso demuestra que la arquitectura no cambia el negocio: cambia cómo se protege.

## Qué SÍ cambia

| | Capas | Hexagonal | Clean |
|---|---|---|---|
| Proyectos | 4 | 5 | 4 |
| Quién conoce a quién | Cada capa conoce a la de abajo, incluida la infraestructura concreta | Todo apunta hacia el interior; el `Host` es el único que conoce todo | Todo apunta hacia el centro; `Web` arma las piezas |
| Interfaces de salida (repositorio, aviso, reloj) | No hay: se usan clases concretas | Puertos: `ISocioRepository` (dominio), `INotificador` e `IReloj` (aplicación) | Gateways: `ISocioRepository` (dominio), `INotificacionesGateway` e `IRelojGateway` (casos de uso) |
| Qué recibe el caso de uso en el constructor | `SocioRepository` y `NotificadorConsola` (clases) | `ISocioRepository`, `INotificador`, `IReloj` (interfaces) | `ISocioRepository`, `INotificacionesGateway`, `IRelojGateway` (interfaces) |
| Entrada al caso de uso | Se llama a la clase `PrestamoAppService` | Puerto de entrada `IPrestarLibro` | Interactor, que recibe un puerto de salida |
| Qué devuelve el caso de uso | Un DTO, o lanza una excepción | Una respuesta, o lanza una excepción | Nada: avisa el resultado a un presentador |
| Quién decide el código HTTP | El controlador (`try/catch`) | El adaptador REST (`try/catch`) | El presentador |
| Reloj | `DateTime.UtcNow` directo | Puerto `IReloj` | Gateway `IRelojGateway` |
| Para pasar a PostgreSQL | Hay que tocar `PrestamoAppService` y el registro | Un adaptador nuevo y una línea en `Host` | Una implementación nueva y una línea en `Web` |
| Para probar el caso de uso | Necesita las clases concretas | Con dobles de los puertos | Con dobles de los gateways y un presentador falso |
| Vocabulario | Capa, servicio de aplicación | Puerto, adaptador, host | Entidad, caso de uso, gateway, presentador |

## Cómo recorrerlos (orden sugerido)

1. Abrir `Biblioteca.Domain` en cualquiera de las tres. Es lo mismo.
2. Comparar el constructor del caso de uso de **Prestar**:
   - Capas: `Biblioteca.Application/PrestamoAppService.cs`
   - Hexagonal: `Biblioteca.Application/UseCases/PrestarLibro.cs`
   - Clean: `Biblioteca.UseCases/PrestarLibro/PrestarLibroInteractor.cs`
3. Comparar el archivo `Program.cs` de cada solución. Es la raíz de composición: en capas se registran clases, en las otras dos se conecta cada interfaz con su implementación.
4. Comparar el controlador: en Clean es el más delgado, porque el presentador decide la respuesta.
5. Abrir el diagrama de referencias entre proyectos de cada README.

## Cómo ejecutarlos

Requisitos: SDK de .NET 10 (si usa .NET 8 o 9, cambie `TargetFramework` en `Directory.Build.props`).

```
cd 01-Capas-DDD
dotnet run --project src/Biblioteca.Api --urls http://localhost:5000
```

Los proyectos web son `Biblioteca.Api` (capas), `Biblioteca.Host` (hexagonal) y `Biblioteca.Web` (Clean). El archivo `requests.http` de cada carpeta tiene las llamadas de ejemplo (VS Code con REST Client, Rider o Visual Studio).

Hay tres socios de ejemplo en memoria, sin base de datos:

| Socio | Id | Para probar |
|---|---|---|
| Ana Pérez | `11111111-1111-1111-1111-111111111111` | Préstamo permitido |
| Luis Gómez | `22222222-2222-2222-2222-222222222222` | R3: multa pendiente (409) |
| María Rojas | `33333333-3333-3333-3333-333333333333` | R1: ya tiene 3 préstamos (409) |

## Qué se dejó fuera a propósito

Para que se vea solo la arquitectura: sin base de datos real (el repositorio es en memoria), sin autenticación, sin eventos de dominio y sin pruebas automatizadas. Son buenos ejercicios para los estudiantes: cambiar el repositorio a EF Core y escribir la prueba del caso de uso con dobles en hexagonal y Clean, para comprobar cuánto cuesta en cada arquitectura.
