# 01 · Qué hice mal en los parciales (y cómo se corrige)

> Antes de estudiar algo nuevo, entendé esto. Son **tus** errores reales, revisados línea por línea sobre el código de este repo (`1er parcial/` y `2doParcialKingEdwin/`).

---

## Lo más grave de los dos parciales: **no compilan en .NET Framework**

El encabezado del parcial dice: *"La resolución tiene que compilar para ser corregida."* Lo verifiqué compilando tu código:

| Parcial | En .NET 8 (lo que usaste) | En .NET Framework 4.8 (lo que piden) |
|---|---|---|
| 1er parcial | Compila | **No compila**: `Ciudad.cs(6,17): error CS0246: 'List<>' could not be found` |
| 2do parcial | **No compila**: `LogsRepository.cs(35,20): error CS1525` | **No compila**: además `Log.cs(9,23): error CS8370: 'primary constructors' is not available in C# 7.3` |

¿Por qué pasa?

- Elegiste la plantilla **"Aplicación de consola"** (que es .NET 8) en vez de **"Aplicación de consola (.NET Framework)"**. Se nota en tus `.csproj`: dicen `<TargetFramework>net8.0</TargetFramework>`, `<ImplicitUsings>enable</ImplicitUsings>` y `<Nullable>enable</Nullable>`.
- `ImplicitUsings` agrega solos los `using System.Collections.Generic;` y otros. Por eso tu `Ciudad.cs` compilaba sin escribirlo. En .NET Framework eso no existe: **hay que escribir los `using` a mano**.
- .NET Framework usa **C# 7.3**. Varias cosas que escribiste (o que te sugirió la IA) son de C# 9 a 12 y no existen ahí. La lista completa está en [programacion/00-setup-net-framework.md](programacion/00-setup-net-framework.md).

**Regla para el examen:** apenas creás la solución, abrís las propiedades del proyecto y verificás *"Plataforma de destino: .NET Framework 4.x"*. Si ves "net8.0", borrás y empezás de nuevo. Te cuesta 1 minuto; no verificarlo te cuesta el parcial.

---

## 1er parcial: Observer (clima por ciudad)

Corrección del profesor:
> *Se utiliza .Net Framework, no Net ni Net Core. BLL incompleta. La implementación del patrón es incompleta. No hay casos de prueba de la solución tampoco.*

### Error 1: "BLL incompleta" (en realidad, no había BLL)

```csharp
// 1er parcial/BLL/Class1.cs: la BLL entera
namespace BLL
{
    public class Class1
    {

    }
}
```

- La BLL estaba vacía. `Program.cs` hacía `new Ciudad(...)` y `new Usuario(...)` directamente, o sea, **la UI hablaba con las entidades sin pasar por el negocio**.
- La DAL (`InMemoryRepo`) existía, pero **nadie la usaba**: `examen.csproj` referencia BLL y DOMAIN, no DAL, y la BLL no tenía código.
- No había **ninguna regla de negocio**: se podía suscribir dos veces al mismo usuario, crear ciudades sin nombre o duplicadas, etc.

**Cómo se corrige** (ver [soluciones/01-Observer-Clima](../soluciones/01-Observer-Clima)):
- `ClimaService` (static) con `AgregarCiudad`, `ObtenerCiudades` y `ActualizarClima`, y `SuscripcionService` (static) con `Suscribir` y `Desuscribir`.
- Las reglas (ciudad repetida, suscripción repetida, temperatura fuera de rango) lanzan `throw new Exception("...")`.
- La BLL **usa la DAL**: `MemoryRepository` (static) guarda las ciudades y las suscripciones.
- La UI **solo** habla con la BLL.

### Error 2: "Implementación del patrón incompleta"

**Cómo lo resolvió el profesor** (resolución de este mismo ejercicio, vista en clase). Es bastante simple:
- `IObserver` con `Actualizar(Ciudad ciudad, Clima clima)`, y `Usuario : IObserver`, que hace el `Console.WriteLine` con la notificación.
- El **sujeto** es la **BLL**: un `ClimaService` estático con `ActualizarClima(ciudad, clima)`, que llama a `Notificar(...)` y recorre los suscriptos de esa ciudad.
- Un `SuscripcionService` estático con `Suscribir`, `Desuscribir` y `VerSuscripciones`.
- Las **suscripciones se guardan en la DAL**: un `MemoyRepository` estático con un `Dictionary<Ciudad, List<Usuario>>`, con control de duplicados al suscribir y al agregar ciudades.
- No usa una interfaz `ISujeto`, y escribir en consola desde `Usuario.Actualizar` es aceptado.

Comparado con eso, a tu parcial le faltaba **la parte del patrón que pasa por las capas**:

| Lo que faltaba | Cómo está en la resolución del profesor |
|---|---|
| Un **servicio en la BLL** que haga de sujeto (actualizar el clima y notificar) | `ClimaService.ActualizarClima()` → `Notificar()` |
| Que las **suscripciones** pasen por la BLL y se **guarden en la DAL** | `SuscripcionService` → `MemoyRepository` (diccionario ciudad → usuarios) |
| No permitir **suscribir dos veces** al mismo usuario | Control de duplicados en `MemoyRepository.Suscribir` |
| Restos de otro ejemplo: `// Crear revistas`, `"Nueva noticia publicada"` | Mostraba que el código venía del ejemplo de revistas sin adaptarlo al clima |

> **La solución de referencia de esta guía** ([01-Observer-Clima](../soluciones/01-Observer-Clima)) sigue el estilo del profesor: `IObserver`, `Usuario` que escribe en consola, `ClimaService` como sujeto y `MemoryRepository` con el diccionario de suscripciones. **Lo que no puede faltar:** la interfaz del observador, el sujeto que recorre a sus suscriptos y les llama `Actualizar`, y que todo pase por BLL → DAL.

### Error 3: el repositorio genérico usaba reflection

```csharp
var prop = typeof(T).GetProperty("Nombre");   // si T no tiene "Nombre", falla en ejecución
```

Funciona, pero es frágil y más complicado de lo necesario. El profesor usa un repositorio **estático y simple**, con una lista por cada cosa que guarda y un `foreach` para buscar. No hace falta un repositorio genérico.

### Error 4: sin casos de prueba

El encabezado lo pide: *"Generar casos de prueba con las herramientas que usted desee para cada punto."* No había **ninguno**: el `Program` solo creaba objetos y escribía en consola. **Corrección:** armar el `Program` como **casos de prueba numerados**, donde cada caso dice qué se espera y muestra qué pasó, incluidos los errores de negocio. Es la herramienta que vas a usar al mostrar el programa funcionando delante de los profesores. Ver [programacion/02-casos-de-prueba-demo.md](programacion/02-casos-de-prueba-demo.md) y la demo de 8 casos en [01-Observer-Clima/UI/Program.cs](../soluciones/01-Observer-Clima/UI/Program.cs).

---

## 2do parcial: Logger (Decorator + Factory + Adapter)

Corrección del profesor:
> *No aplica separación en capas. No aplica correctamente el patrón Decorador. Faltó patrones Factory y Adapter para el manejo de logs.*

### Error 1: "No aplica separación en capas"

Todo estaba en **un solo proyecto** (`ConsoleApp1`): entidad `Log`, interfaz, decoradores, repositorio y `Program`. Las carpetas **no son capas**: una capa es un **proyecto** (una DLL) con referencias en un solo sentido.

**Corrección** ([soluciones/02-Logger-Decorator-Factory-Adapter](../soluciones/02-Logger-Decorator-Factory-Adapter)):

```
UI  ──► BLL ──► DAL ──► Domain
 └──────────────────────► Domain
Domain : Log, Severidad, TipoLogger
DAL : ILogger, LoggerMemoria, ArchivoDeTexto (la "librería externa") y ArchivoLoggerAdapter
BLL : decoradores, LoggerFactory y LogService (static, con la validación)
UI  : Program (solo conoce LogService y los enums)
```

### Error 2: "No aplica correctamente el patrón Decorador"

Esto es lo que más hay que entender:

```csharp
internal class FileLogger : LoggerDecorator   // ❌ el destino como decorador
{
    public override void Store(Log log) { throw new NotImplementedException(); }
}
internal class Logger : LoggerDecorator      // ❌ un "decorador" que recibe tipo y path y no los usa
{
    public Logger(TipoArchivo Archivo, string path, ILogger logger) : base(logger) { }
}
```

| Problema | Explicación |
|---|---|
| **Archivo y SQL eran decoradores** | Archivo y SQL son **destinos**: son los *componentes concretos*, lo que se decora. Un decorador **agrega comportamiento** (filtrar, mostrar por consola, agregar fecha, encriptar) **y después delega** en el componente que envuelve. Si el decorador *es* el destino, no hay nada que decorar. |
| `LoggerDecorator` **no era abstracto** | El decorador base no debería poder instanciarse: es la plantilla de la que heredan los decoradores concretos. |
| Los decoradores tiraban `NotImplementedException` | No delegaban (`base.Store(log)`), así que se rompía la cadena. |
| `Logger` recibía `TipoArchivo` y `path` | Elegir el destino según un tipo es trabajo de la **Factory**, no del decorador. Mezclaste dos patrones en una clase. |
| No había dos decoradores **apilados** | La gracia del Decorator es combinar: `new Filtro(new Consola(new Archivo()))`. |

**Corrección:** `abstract class LoggerDecorator : ILogger` que **contiene** un `ILogger` y delega. Decoradores concretos: `FiltroSeveridadDecorator` (descarta lo de menor severidad) y `ConsolaDecorator` (muestra y delega). Los destinos (`LoggerMemoria` y `ArchivoLoggerAdapter`) son componentes concretos.

### Error 3: "Faltó Factory"

Tenías un `enum TipoArchivo { SQL, FILE }`, pero nada lo usaba. **Corrección:** `LoggerFactory.Crear(TipoLogger tipo)` con un `switch` que hace el `new` del destino correcto. Después `LogService.Configurar` le pone los decoradores pedidos. Quien usa el logger recibe un `ILogger` y no sabe qué clase concreta hay detrás.

### Error 4: "Faltó Adapter"

Tu `LogsRepository` tenía `Write(string)` y `ReadAll(): string[]`, una interfaz basada en **texto** e incompatible con `ILogger` (que trabaja con objetos `Log`). Ese era exactamente el **Adaptee**. Faltaba la clase que traduce:

```
ILogger (Target)  ◄── ArchivoLoggerAdapter ──contiene──► ArchivoDeTexto (Adaptee: EscribirLinea / LeerLineas)
                      Store(Log)  → convierte Log → "fecha;severidad;mensaje" → EscribirLinea
                      GetAll()    → LeerLineas → parsea cada línea → List<Log>
```

Con SQL sería igual: un adapter que traduce `Log` ↔ fila de una tabla. La versión simplificada de la guía usa solo el archivo, que alcanza para mostrar el patrón.

### Errores de código que no te marcaron, pero existen

| Código | Problema |
|---|---|
| `return string[string.Empty];` | **No compila** (error CS1525). Por esto solo ya no se podía corregir. Era `return new string[0];` |
| `class Log(string mensaje, Enum Severity)` | Primary constructor: **C# 12**, no existe en .NET Framework |
| `Enum Severity` como tipo | `Enum` es la clase base de *todos* los enums: aceptaría cualquier enum. El tipo correcto era `Severidad` |
| Enum anidado `Severity` con el mismo nombre que el parámetro del constructor | Confuso; obligaba al `using static ConsoleApp1.Log;` |
| `message`, `Severity1` | Convención de C#: propiedades en PascalCase y en un solo idioma: `Mensaje`, `Severidad` |
| `AgregarLog`: el `foreach` agrega **otra vez el primer log** y hace `return` | Bug: a partir del segundo log, nunca se guarda el nuevo, se duplica el primero |
| `using System.Net.Mail; using System.Reflection; using System.Xml.Schema;` sin usar | Ruido: muestra código pegado sin entender |
| `LogsRepository` todo `static` haciendo de destino | Un `static` está bien para un repositorio (lo usa el profesor), pero un **destino de logs** tiene que ser una **instancia** que implemente `ILogger`, para poder decorarlo y crearlo con la Factory |

---

## Repo: no subir `bin/`, `obj/` ni `.vs/`

Las dos carpetas de los parciales tienen subidos `bin/`, `obj/` y `.vs/` (compilados y archivos de Visual Studio). Agregué un `.gitignore` en la raíz para que no vuelva a pasar. Tus carpetas originales quedan como están, como registro.

---

## Checklist anti-errores (pegalo al lado del monitor)

- [ ] Plantillas **"(.NET Framework)"** en todos los proyectos. Verificado en Propiedades.
- [ ] **Un proyecto por capa** (Domain, DAL, BLL, UI y, si hace falta, Servicios).
- [ ] Referencias: UI→BLL,Domain · BLL→DAL,Domain · DAL→Domain · Domain→nada. **UI nunca → DAL.**
- [ ] La BLL tiene **reglas** (validaciones que lanzan excepción), no solo "pasamanos".
- [ ] Cada patrón tiene **todos sus participantes** (sé nombrarlos de memoria).
- [ ] La demo tiene **casos de prueba** para cada punto del enunciado (camino feliz + al menos un error), y cada caso dice qué se espera.
- [ ] **Compilé** (Ctrl+Shift+B) y **ensayé la demo completa** antes de mostrarla.
- [ ] Nada de: `record`, primary constructors, `namespace X;`, `new()`, `string?`, `global using`, switch con `=>`.
