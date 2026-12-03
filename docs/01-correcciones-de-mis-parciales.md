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
- `CiudadBLL` y `UsuarioBLL` con **casos de uso**: `Registrar`, `Obtener`, `ReportarClima`, `Suscribir`, `Desuscribir`.
- Cada caso de uso **valida** (nombre obligatorio, duplicados, temperatura en rango, ciudad existente) y lanza `ReglaDeNegocioException`.
- La BLL **usa la DAL** a través de una interfaz (`IRepositorio<T>`).
- La UI **solo** habla con la BLL.

### Error 2: "Implementación del patrón incompleta"

| Lo que faltaba o estaba mal | Por qué está mal | Corrección |
|---|---|---|
| No había interfaz **Sujeto** (`ISujeto`) | El Observer tiene 4 participantes: Sujeto, SujetoConcreto, Observador, ObservadorConcreto. Tenías 3. | `interface ISujeto { Suscribir; Desuscribir; Notificar; }` y `Ciudad : ISujeto` |
| El sujeto **no guardaba estado** | `ActualizarCondicion` creaba el objeto y lo notificaba, pero la ciudad nunca "tenía" un clima. El patrón es *"cuando el estado del sujeto cambia, se notifica"*. | `CondicionActual` en `Ciudad`; `CambiarCondicion()` asigna el estado y después llama a `Notificar()` |
| `Usuario.Actualizar` hacía `Console.WriteLine` | Una entidad no puede saber de la pantalla (eso es UI) y además así **la UI no puede decidir cómo mostrarlo** | El usuario guarda las notificaciones en una lista; la UI las muestra |
| Se podía suscribir dos veces al mismo | Recibe la notificación duplicada | `if (!_observadores.Contains(o))` y una regla en la BLL |
| Restos de otro ejemplo: `// Crear revistas`, `"Nueva noticia publicada"` | Muestra que el código se copió de otro problema (diario/revistas) sin adaptarlo | Escribirlo desde cero entendiendo el problema |

### Error 3: el repositorio genérico usaba reflection

```csharp
var prop = typeof(T).GetProperty("Nombre");   // si T no tiene "Nombre", falla en ejecución
```

Funciona, pero es frágil y se nota que no se diseñó. **Corrección:** una interfaz `IEntidadConNombre { string Nombre { get; } }` y `where T : IEntidadConNombre`. Así el compilador garantiza que existe `Nombre`.

### Error 4: sin casos de prueba

El encabezado lo pide: *"Generar casos de prueba con las herramientas que usted desee para cada punto."* No había **ninguno**: el `Program` solo creaba objetos y escribía en consola. **Corrección:** armar el `Program` como **casos de prueba numerados**, donde cada caso dice qué se espera y muestra qué pasó, incluidos los errores de negocio. Es la herramienta que vas a usar al mostrar el programa funcionando delante de los profesores. Ver [programacion/02-casos-de-prueba-demo.md](programacion/02-casos-de-prueba-demo.md) y la demo de 9 casos en [01-Observer-Clima/UI/Program.cs](../soluciones/01-Observer-Clima/UI/Program.cs).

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
DAL : ILogger, LoggerMemoria, adaptadores (archivo, SQL) y las "librerías externas"
BLL : decoradores, LoggerFactory, LogBLL (validaciones)
UI  : Program (solo conoce LogBLL y los enums)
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

**Corrección:** `abstract class LoggerDecorator : ILogger` que **contiene** un `ILogger` y delega. Decoradores concretos: `FiltroSeveridadDecorator` (descarta lo de menor severidad) y `ConsolaDecorator` (muestra y delega). Los destinos (`LoggerMemoria`, `ArchivoLoggerAdapter`, `SqlLoggerAdapter`) son componentes concretos.

### Error 3: "Faltó Factory"

Tenías un `enum TipoArchivo { SQL, FILE }`, pero nada lo usaba. **Corrección:** `LoggerFactory.Crear(TipoLogger tipo, ...)` con un `switch` que hace el `new` del destino correcto y lo envuelve con los decoradores pedidos. Quien pide un logger recibe un `ILogger` y no sabe qué clase concreta hay detrás.

### Error 4: "Faltó Adapter"

Tu `LogsRepository` tenía `Write(string)` y `ReadAll(): string[]`, una interfaz basada en **texto** e incompatible con `ILogger` (que trabaja con objetos `Log`). Ese era exactamente el **Adaptee**. Faltaba la clase que traduce:

```
ILogger (Target)  ◄── ArchivoLoggerAdapter ──contiene──► ArchivoDeTexto (Adaptee: EscribirLinea / LeerLineas)
                      Store(Log)  → convierte Log → "fecha|severidad|mensaje" → EscribirLinea
                      GetAll()    → LeerLineas → parsea cada línea → List<Log>
```

Lo mismo para SQL: `SqlLoggerAdapter` traduce `Log` ↔ fila (`Dictionary<string, object>`) del `MotorSqlSimulado`.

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
| `LogsRepository` todo `static` | No se puede reemplazar por otra implementación. Mejor una instancia que implemente una interfaz |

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
- [ ] Ninguna entidad hace `Console.WriteLine` ni `MessageBox`.
- [ ] La demo tiene **casos de prueba** para cada punto del enunciado (camino feliz + al menos un error), y cada caso dice qué se espera.
- [ ] **Compilé** (Ctrl+Shift+B) y **ensayé la demo completa** antes de mostrarla.
- [ ] Nada de: `record`, primary constructors, `namespace X;`, `new()`, `string?`, `global using`, switch con `=>`.
