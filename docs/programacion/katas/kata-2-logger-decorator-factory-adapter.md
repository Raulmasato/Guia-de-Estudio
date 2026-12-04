# Kata 2 · Rehacer el 2do parcial: Logger con Decorator + Factory + Adapter

**Objetivo:** corregir exactamente lo marcado: **capas, Decorator bien aplicado, Factory y Adapter para los logs.**
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 60 min → 3.ª vez 45 min.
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

- Los logs se pueden guardar en **memoria** o en un **archivo de texto**.
- Para el archivo se cuenta con una **librería externa que no se puede modificar**, que solo trabaja con líneas de texto:
  ```csharp
  public class ArchivoDeTexto
  {
      public ArchivoDeTexto(string ruta) { ... }
      public void EscribirLinea(string linea) { ... }
      public string[] LeerLineas() { ... }
  }
  ```
- Se debe poder agregar, **opcionalmente y combinadas**: (a) **mostrar por consola** cada log guardado; (b) **filtrar** para guardar solo los de severidad Media o Alta.
- El destino se elige con un `enum TipoLogger`.
- El mensaje es obligatorio.
- Usar **Decorator**, **Factory** y **Adapter**. Arquitectura en **capas**. **Casos de prueba**.

## Antes de programar: completá esta tabla en papel

| Patrón | Participante | Tu clase |
|---|---|---|
| Adapter | Target | |
| Adapter | Adaptee | |
| Adapter | Adapter | |
| Decorator | Componente | |
| Decorator | Componentes concretos (×2) | |
| Decorator | Decorador abstracto | |
| Decorator | Decoradores concretos (×2) | |
| Factory | Producto | |
| Factory | Fábrica | |

<details><summary>Ver la tabla resuelta</summary>

| Patrón | Participante | Clase |
|---|---|---|
| Adapter | Target | `ILogger` |
| Adapter | Adaptee | `ArchivoDeTexto` |
| Adapter | Adapter | `ArchivoLoggerAdapter` |
| Decorator | Componente | `ILogger` |
| Decorator | Componentes concretos | `LoggerMemoria`, `ArchivoLoggerAdapter` |
| Decorator | Decorador abstracto | `LoggerDecorator` |
| Decorator | Decoradores concretos | `ConsolaDecorator`, `FiltroSeveridadDecorator` |
| Factory | Producto | `ILogger` |
| Factory | Fábrica | `LoggerFactory` |

Fijate que `ILogger` es **a la vez** el Target del Adapter y el Componente del Decorator, y que el **adapter es un componente concreto** (lo que se decora). **Ahí estaba tu error:** en tu parcial el archivo y SQL eran decoradores.
</details>

## Hitos

- [ ] **H1**: solución Domain / DAL / BLL / UI en .NET Framework.
- [ ] **H2**: Domain: `Log` con `{ get; set; }` (**sin** primary constructor), y los enums `Severidad` y `TipoLogger`.
- [ ] **H3**: DAL: `ILogger`, `LoggerMemoria`, `ArchivoDeTexto` y `ArchivoLoggerAdapter`.
- [ ] **H4**: BLL: `LoggerDecorator` **abstract**, `ConsolaDecorator` y `FiltroSeveridadDecorator`.
- [ ] **H5**: BLL: `LoggerFactory.Crear(TipoLogger)` con un `switch`.
- [ ] **H6**: BLL: `LogService` static con `Configurar(tipo, mostrarEnConsola, soloImportantes)` (la Factory crea el destino y después se le ponen los decoradores), `Registrar(mensaje, severidad)` y `ObtenerTodos()`.
- [ ] **H7**: `Program` armado como **casos de prueba** numerados ([cómo](../02-casos-de-prueba-demo.md)): memoria, mensaje vacío, archivo + consola, y memoria + consola + filtro.

## Pistas

<details><summary>Pista 1: ¿cómo convierte el adapter un Log en una línea y al revés?</summary>

Al guardar: `archivo.EscribirLinea(log.Fecha + ";" + log.Severidad + ";" + log.Mensaje);`.
Al leer: `string[] partes = linea.Split(';');` y después `DateTime.Parse(partes[0])`, `(Severidad)Enum.Parse(typeof(Severidad), partes[1])` y `partes[2]`.
</details>

<details><summary>Pista 2: ¿cómo se ve el decorador de consola?</summary>

```csharp
public override void Store(Log log)
{
    Console.WriteLine("[CONSOLA] " + log.Mensaje);   // lo que AGREGA
    base.Store(log);                                 // y DELEGA en el logger que envuelve
}
```
</details>

<details><summary>Pista 3: ¿en qué orden se ponen los decoradores?</summary>

`logger = LoggerFactory.Crear(tipo);` → si hay consola: `logger = new ConsolaDecorator(logger);` → si hay filtro: `logger = new FiltroSeveridadDecorator(logger);`. El filtro queda **afuera**, así lo que se descarta ni siquiera se muestra.
</details>

## Autocorrección

| Criterio | ✅/❌ |
|---|---|
| Compila en .NET Framework (sin primary constructors, sin `new()`, con todos los `using`) | |
| 4 proyectos (Domain, DAL, BLL, UI); la UI no referencia DAL | |
| El adapter de archivo **no** hereda de `LoggerDecorator` | |
| `LoggerDecorator` es `abstract`, recibe un `ILogger` en el constructor y delega | |
| Cada decorador concreto llama a `base.Store(log)` (salvo cuando el filtro descarta) | |
| El adapter **contiene** al `ArchivoDeTexto` y traduce en los dos sentidos | |
| Solo la factory hace `new` de los loggers concretos | |
| La demo muestra los 3 patrones funcionando y el error del mensaje vacío | |

Comparalo con [soluciones/02-Logger-Decorator-Factory-Adapter](../../../soluciones/02-Logger-Decorator-Factory-Adapter).

## Extensión (para la 3.ª vuelta)
Agregá un `MayusculasDecorator` que guarde el mensaje en mayúsculas. **No tenés que tocar ninguna clase existente**, salvo `LogService` para poder activarlo: eso es el principio Abierto/Cerrado.
