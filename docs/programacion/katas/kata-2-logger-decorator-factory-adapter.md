# Kata 2 · Rehacer el 2do parcial: Logger con Decorator + Factory + Adapter

**Objetivo:** corregir exactamente lo marcado: **capas, Decorator bien aplicado, Factory y Adapter para los logs.**
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 90 min → 3.ª vez 60 min.
**Reglas:** sin IA, sin mirar la solución.

## Enunciado

Desarrollar un sistema de **logs**. Un log tiene **mensaje**, **severidad** (Baja, Media, Alta) y **fecha**. La interfaz del logger es:

```csharp
public interface ILogger
{
    void Store(Log log);
    List<Log> GetAll();
}
```

- Los logs se pueden guardar en **memoria**, en un **archivo de texto** o en una **base de datos**.
- Para el archivo y la base se cuenta con dos **librerías externas que no se pueden modificar**:
  ```csharp
  public class ArchivoDeTexto     { public ArchivoDeTexto(string ruta); public void EscribirLinea(string linea); public string[] LeerLineas(); }
  public class MotorSqlSimulado  { public void Insertar(string tabla, Dictionary<string, object> fila); public List<Dictionary<string, object>> Seleccionar(string tabla); }
  ```
- Se debe poder agregar **opcionalmente y en cualquier combinación**: (a) **filtrar** por severidad mínima; (b) **mostrar por consola** cada log guardado.
- El cliente elige el destino con un `enum TipoLogger` y **no debe conocer las clases concretas**.
- Validar: el mensaje es obligatorio y tiene como máximo 500 caracteres.
- Usar **Decorator**, **Factory** y **Adapter**. Arquitectura en **capas**. **Casos de prueba**.

## Antes de programar: completá esta tabla en papel

| Patrón | Participante | Tu clase |
|---|---|---|
| Adapter | Target | |
| Adapter | Adaptee (×2) | |
| Adapter | Adapter (×2) | |
| Decorator | Componente | |
| Decorator | Componentes concretos (×3) | |
| Decorator | Decorador abstracto | |
| Decorator | Decoradores concretos (×2) | |
| Factory | Producto | |
| Factory | Fábrica | |

<details><summary>Ver la tabla resuelta</summary>

| Patrón | Participante | Clase |
|---|---|---|
| Adapter | Target | `ILogger` |
| Adapter | Adaptee | `ArchivoDeTexto`, `MotorSqlSimulado` |
| Adapter | Adapter | `ArchivoLoggerAdapter`, `SqlLoggerAdapter` |
| Decorator | Componente | `ILogger` |
| Decorator | Componentes concretos | `LoggerMemoria`, `ArchivoLoggerAdapter`, `SqlLoggerAdapter` |
| Decorator | Decorador abstracto | `LoggerDecorator` |
| Decorator | Decoradores concretos | `FiltroSeveridadDecorator`, `ConsolaDecorator` |
| Factory | Producto | `ILogger` |
| Factory | Fábrica | `LoggerFactory` |

Fijate que `ILogger` es **a la vez** el Target del Adapter y el Componente del Decorator, y que los **adapters son componentes concretos** (lo que se decora). **Ahí estaba tu error.**
</details>

## Hitos

- [ ] **H1**: solución BE / DAL / BLL / UI / Tests en .NET Framework.
- [ ] **H2**: BE: `Log` (¡constructor clásico, sin primary constructor!), `Severidad`, `TipoLogger`.
- [ ] **H3**: DAL: `ILogger`, `LoggerMemoria`, las 2 librerías externas en una carpeta `Externos`, y los 2 adapters.
- [ ] **H4**: test de ida y vuelta de cada adapter (guardar → leer → mismos datos).
- [ ] **H5**: BLL: `LoggerDecorator` **abstract**, `FiltroSeveridadDecorator` y `ConsolaDecorator`.
- [ ] **H6**: test con dos decoradores **apilados**.
- [ ] **H7**: `LoggerFactory.Crear(tipo, ruta, severidadMinima, mostrarEnConsola)` + tests con `IsInstanceOfType`.
- [ ] **H8**: `LogBLL` con validaciones; la UI solo conoce `LogBLL` y los enums.

## Pistas

<details><summary>Pista 1: ¿cómo convierto un Log a una línea de texto y de vuelta?</summary>

`fecha|severidad|mensaje` con `fecha.ToString("o", CultureInfo.InvariantCulture)` y `(int)severidad`. Para leer: `linea.Split(new[] { '|' }, 3)` (con el 3, el mensaje puede contener `|`), `DateTime.Parse(...)` y `(Severidad)int.Parse(...)`.
</details>

<details><summary>Pista 2: ¿en qué orden envuelve la factory?</summary>

Primero el destino; si hay consola, `logger = new ConsolaDecorator(logger)`; si hay filtro, `logger = new FiltroSeveridadDecorator(logger, minima)`. El filtro queda **afuera**, así lo descartado ni siquiera se muestra.
</details>

<details><summary>Pista 3: ¿cómo testeo el decorador de consola?</summary>

Dale un segundo constructor que reciba un `TextWriter`. En el test pasale un `new StringWriter()` y después verificá `salida.ToString()`.
</details>

<details><summary>Pista 4: la base de datos "se vacía" cada vez que pido un logger</summary>

Si la factory hace `new MotorSqlSimulado()` cada vez, cada logger tiene su propia "base". Guardá **una** instancia en un campo `static readonly` de la factory (simula el servidor).
</details>

## Autocorrección

| Criterio | ✅/❌ |
|---|---|
| Compila en .NET Framework (sin primary constructors, sin `new()`, con todos los `using`) | |
| 4 proyectos + Tests; la UI no referencia DAL | |
| Archivo y SQL **no** heredan de `LoggerDecorator` | |
| `LoggerDecorator` es `abstract`, recibe un `ILogger` y delega | |
| Cada decorador concreto llama a `base.Store(log)` (salvo cuando el filtro descarta) | |
| Los adapters **contienen** al adaptee y traducen en los dos sentidos | |
| Solo la factory hace `new` de los destinos y de los decoradores | |
| Tests de los 3 patrones + la BLL, todos en verde | |

Comparalo con [soluciones/02-Logger-Decorator-Factory-Adapter](../../../soluciones/02-Logger-Decorator-Factory-Adapter).

## Extensión (para la 3.ª vuelta)
Agregá un `EncriptarMensajeDecorator` (por ejemplo, invierte el texto al guardar y lo revierte al leer). **No tenés que tocar ninguna clase existente** salvo la factory: eso es el principio Abierto/Cerrado.
