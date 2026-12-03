# Teoría 3 · Patrones de diseño

> Pregunta de parcial (25 puntos): **"¿Cuál es el objetivo de los patrones de diseño de creación, de estructura y de comportamiento?"**
> En la práctica te piden **aplicarlos** (y te descuentan si están incompletos). Por eso cada ficha tiene: intención, **participantes** (lo que te piden "completo"), diagrama, esqueleto de código y error típico.

## 1. ¿Qué es un patrón de diseño?

Una **solución probada, reutilizable y con nombre** a un **problema de diseño recurrente** en un contexto determinado. No es código para copiar: es una **plantilla** de clases e interfaces que se adapta al problema.

Popularizados por el libro *Design Patterns* (1994) de Gamma, Helm, Johnson y Vlissides, la **"Banda de los Cuatro" (GoF)**, con **23 patrones** en 3 categorías.

**Elementos de un patrón:** nombre · problema (cuándo aplicarlo) · solución (participantes y relaciones) · consecuencias (ventajas y costos).

**Ventajas:** vocabulario común en el equipo, diseños flexibles y mantenibles, **bajo acoplamiento**, reutilización de experiencia.
**Riesgo:** *sobreingeniería* (aplicar patrones donde no hacen falta).

Principios que hay detrás: **programar contra interfaces, no contra implementaciones** y **preferir composición sobre herencia**.

## 2. Las 3 categorías (respuesta a la pregunta del parcial)

| Categoría | Objetivo (lo que tenés que escribir) | Patrones GoF |
|---|---|---|
| **Creacionales** | **Abstraen el proceso de creación (instanciación) de objetos.** El sistema queda independiente de *cómo* se crean, componen y representan sus objetos: se encapsula *qué* clase concreta se crea, *quién*, *cómo* y *cuándo*. | **Singleton**, **Factory Method**, **Abstract Factory**, Builder, Prototype |
| **Estructurales** | **Se ocupan de cómo se componen clases y objetos para formar estructuras más grandes**, manteniéndolas flexibles y eficientes. Usan herencia y, sobre todo, **composición** para unir interfaces o implementaciones. | **Adapter**, **Decorator**, **Composite**, **Facade**, Bridge, Proxy, Flyweight |
| **De comportamiento** | **Se ocupan de los algoritmos y de la asignación de responsabilidades entre objetos**: cómo se comunican e interactúan, y cómo se distribuye el control, logrando bajo acoplamiento. | **Observer**, **Memento**, **Chain of Responsibility**, **Template Method**, **Strategy**, Command, State, Iterator, Mediator, Visitor, Interpreter |

> **Respuesta modelo (aprox. 8 líneas):** Los patrones de diseño son soluciones probadas y reutilizables a problemas recurrentes de diseño orientado a objetos (GoF). Los **creacionales** abstraen el proceso de instanciación: desacoplan al sistema de las clases concretas que crea, encapsulando qué objeto se crea, cómo y cuándo (por ejemplo, Singleton garantiza una única instancia y Factory centraliza la creación según un parámetro). Los **estructurales** resuelven cómo componer clases y objetos para formar estructuras mayores y flexibles (Adapter compatibiliza interfaces incompatibles, Decorator agrega responsabilidades dinámicamente, Composite arma jerarquías parte-todo). Los de **comportamiento** se ocupan de los algoritmos, la comunicación entre objetos y la asignación de responsabilidades (Observer notifica cambios de estado a múltiples interesados, Strategy permite intercambiar algoritmos). En conjunto buscan bajo acoplamiento, alta cohesión y facilidad de mantenimiento.

**Truco para recordar:** Creacionales = **nacer**; Estructurales = **armar**; Comportamiento = **hablar**.

---

## 3. Fichas de los patrones que más se toman

Notación de los diagramas: `<|..` realiza una interfaz, `<|--` hereda, `o--` agrega o contiene, `-->` usa.

### 3.1 Singleton (creacional)

**Intención:** garantizar que una clase tenga **una única instancia** y un **punto de acceso global** a ella.
**Participantes:** la clase Singleton con **constructor privado**, campo **estático** con la instancia y propiedad o método estático `Instancia`.
**En los enunciados:** sesión del usuario logueado, conexión o "base de datos en memoria", configuración.

```mermaid
classDiagram
    class Sesion {
        -Sesion instancia$
        -Sesion()
        +Instancia()$ Sesion
        +UsuarioActual Usuario
    }
```

```csharp
public sealed class Sesion
{
    private static readonly Sesion _instancia = new Sesion();
    private Sesion() { }                          // nadie puede hacer new
    public static Sesion Instancia { get { return _instancia; } }
    public Usuario UsuarioActual { get; private set; }
}
```
**Error típico:** dejar el constructor `public` (entonces no es Singleton). **Contra:** es estado global (cualquier parte del programa lo modifica) y aumenta el acoplamiento.
**En los ejemplos de clase** se usa una clase `static` (como `LoginService.UsuarioLogueado` o `MemoryRepository`), que también garantiza una sola copia. Si te preguntan la diferencia: una clase `static` no se puede instanciar ni pasar como parámetro y no implementa interfaces; el Singleton es un objeto común del que hay uno solo.

### 3.2 Factory: Simple Factory / Factory Method / Abstract Factory (creacionales)

**Intención:** **encapsular la creación** de objetos. El cliente pide un *producto* por su interfaz y no hace `new` de clases concretas.

| Variante | Cómo es | Cuándo |
|---|---|---|
| **Simple Factory** (no es GoF formalmente, pero es la que más se usa) | Una clase con un método (normalmente estático) y un `switch` sobre un parámetro que devuelve la interfaz | "Según el tipo X, crear el objeto adecuado" |
| **Factory Method** (GoF) | Una clase **abstracta creadora** declara `abstract IProducto Crear()`; cada **subclase** decide qué producto concreto crear | Cuando cada subclase necesita su propio producto |
| **Abstract Factory** (GoF) | Interfaz de fábrica que crea **familias** de productos relacionados (`CrearBoton()`, `CrearVentana()`) | Varias familias que tienen que ir juntas (tema claro/oscuro, SQL/Oracle) |

**Participantes (Factory Method):** Producto (interfaz) · ProductoConcreto · Creador (abstracto, con el *factory method*) · CreadorConcreto.

```mermaid
classDiagram
    class ILogger {
        <<interface>>
        +Store(Log)
        +GetAll() List~Log~
    }
    class LoggerFactory {
        +Crear(TipoLogger)$ ILogger
    }
    ILogger <|.. LoggerMemoria
    ILogger <|.. ArchivoLoggerAdapter
    LoggerFactory ..> ILogger : crea
```

```csharp
// Simple Factory
public static class LoggerFactory
{
    public static ILogger Crear(TipoLogger tipo)
    {
        switch (tipo)
        {
            case TipoLogger.Memoria: return new LoggerMemoria();
            case TipoLogger.Archivo: return new ArchivoLoggerAdapter(new ArchivoDeTexto("logs.txt"));
            default: throw new Exception("Tipo no soportado");
        }
    }
}

// Factory Method (GoF)
public abstract class CreadorLogger
{
    public abstract ILogger CrearLogger();             // ← el factory method
    public void Registrar(Log log) { CrearLogger().Store(log); }
}
public class CreadorLoggerArchivo : CreadorLogger
{
    public override ILogger CrearLogger() { return new ArchivoLoggerAdapter(new ArchivoDeTexto("logs.txt")); }
}
```
**Error típico (tu 2do parcial):** tener el `enum` de tipos pero hacer los `new` desperdigados, o meter la elección del tipo dentro de un decorador.

### 3.3 Adapter (estructural)

**Intención:** **convertir la interfaz de una clase en otra que el cliente espera.** Permite que clases con interfaces **incompatibles** trabajen juntas. Ejemplo de la vida real: el adaptador de enchufe.
**Participantes:** **Target** (interfaz que espera el cliente) · **Adaptee** (clase existente incompatible, que no se puede o no se quiere modificar, por ejemplo una librería de terceros) · **Adapter** (implementa Target y **contiene** al Adaptee, traduciendo las llamadas) · **Cliente**.
**En los enunciados:** "integrar una librería o servicio externo", "un sistema legado", "guardar en archivo o en BD con APIs distintas".

```mermaid
classDiagram
    class ILogger {
        <<interface>>
        +Store(Log)
        +GetAll() List~Log~
    }
    class ArchivoDeTexto {
        +EscribirLinea(string)
        +LeerLineas() string[]
    }
    class ArchivoLoggerAdapter {
        -ArchivoDeTexto archivo
        +Store(Log)
        +GetAll() List~Log~
    }
    ILogger <|.. ArchivoLoggerAdapter : Target
    ArchivoLoggerAdapter o-- ArchivoDeTexto : Adaptee
```

```csharp
public class ArchivoLoggerAdapter : ILogger            // implementa el Target
{
    private ArchivoDeTexto archivo;                    // contiene el Adaptee
    public ArchivoLoggerAdapter(ArchivoDeTexto archivo) { this.archivo = archivo; }

    public void Store(Log log)                         // traduce: Log → string
    {
        archivo.EscribirLinea(log.Fecha + ";" + log.Severidad + ";" + log.Mensaje);
    }
    public List<Log> GetAll() { /* traduce: string[] → List<Log> */ }
}
```
Hay dos variantes: **de objetos** (por composición, la que se usa en C#) y **de clases** (por herencia múltiple, que C# no tiene para clases).
**Error típico:** que el "adapter" no tenga un adaptee (si no traduce nada, no es un adapter).

### 3.4 Decorator (estructural)

**Intención:** **agregar responsabilidades a un objeto dinámicamente**, en tiempo de ejecución, como alternativa flexible a la herencia. Los decoradores se pueden **apilar**.
**Participantes:** **Componente** (interfaz) · **ComponenteConcreto** (el objeto base que se decora) · **Decorador** (abstracto: **implementa Componente Y contiene un Componente**) · **DecoradoresConcretos** (agregan algo antes o después de delegar).
**En los enunciados:** "agregar funcionalidad opcional", "combinar comportamientos" (filtrar, encriptar, comprimir, mostrar, cobrar extras: café con leche + crema).

```mermaid
classDiagram
    class ILogger {
        <<interface>>
        +Store(Log)
        +GetAll() List~Log~
    }
    class LoggerDecorator {
        <<abstract>>
        #ILogger logger
        +Store(Log)
        +GetAll()
    }
    ILogger <|.. LoggerMemoria : componente concreto
    ILogger <|.. LoggerDecorator
    LoggerDecorator o-- ILogger : envuelve
    LoggerDecorator <|-- FiltroSeveridadDecorator
    LoggerDecorator <|-- ConsolaDecorator
```

```csharp
public abstract class LoggerDecorator : ILogger
{
    protected ILogger logger;
    public LoggerDecorator(ILogger logger) { this.logger = logger; }
    public virtual void Store(Log log) { logger.Store(log); }           // delega
    public virtual List<Log> GetAll() { return logger.GetAll(); }
}

public class ConsolaDecorator : LoggerDecorator
{
    public ConsolaDecorator(ILogger c) : base(c) { }
    public override void Store(Log log)
    {
        Console.WriteLine("[CONSOLA] " + log.Mensaje);   // AGREGA comportamiento
        base.Store(log);          // y DELEGA
    }
}

// Uso: se apilan
ILogger logger = new FiltroSeveridadDecorator(new ConsolaDecorator(new LoggerMemoria()));
```
**Cómo darte cuenta de que lo hiciste bien:** (1) el decorador base es **abstracto**; (2) **recibe un Componente en el constructor**; (3) cada decorador concreto **llama a `base.Metodo()`** (o al componente); (4) podés apilar dos o más; (5) el objeto del fondo **no es un decorador**.
**Error típico (tu 2do parcial):** hacer que Archivo y SQL sean decoradores, o que el decorador no delegue.

### 3.5 Composite (estructural)

**Intención:** componer objetos en **estructuras de árbol** para representar jerarquías **parte-todo**, y que el cliente trate **igual** a los objetos simples y a los compuestos.
**Participantes:** **Componente** (abstracto: operaciones comunes y de manejo de hijos) · **Hoja** (sin hijos) · **Compuesto** (tiene una lista de Componentes y **delega recursivamente**) · Cliente.
**En los enunciados:** **permisos/perfiles** (funcionalidad simple vs. compuesta), menús y submenús, carpetas y archivos, productos y combos, organigramas.

```mermaid
classDiagram
    class Componente {
        <<abstract>>
        +Nombre
        +Agregar(Componente)
        +ObtenerHijos() List~Componente~
    }
    class Patente {
    }
    class Familia {
        -List~Componente~ hijos
    }
    Componente <|-- Patente : hoja
    Componente <|-- Familia : compuesto
    Familia o-- "0..*" Componente : hijos
```

```csharp
public abstract class Componente
{
    public string Nombre { get; set; }
    public abstract void Agregar(Componente c);
    public abstract List<Componente> ObtenerHijos();
}
public class Patente : Componente                       // hoja
{
    public override void Agregar(Componente c) { throw new Exception("Una patente no tiene hijos"); }
    public override List<Componente> ObtenerHijos() { return new List<Componente>(); }
}
public class Familia : Componente                       // compuesto
{
    private List<Componente> hijos = new List<Componente>();   // List<Componente>: patentes u otras familias
    public override void Agregar(Componente c) { hijos.Add(c); }
    public override List<Componente> ObtenerHijos() { return hijos; }
}

// El cliente recorre el árbol con RECURSIÓN (en el login: para armar el menú)
private ToolStripMenuItem CrearItem(Componente c)
{
    ToolStripMenuItem item = new ToolStripMenuItem(c.Nombre);
    if (c is Patente)
        item.Click += (s, e) => MessageBox.Show("Abriendo: " + c.Nombre);
    else
        foreach (Componente hijo in c.ObtenerHijos())
            item.DropDownItems.Add(CrearItem(hijo));
    return item;
}
```
**Dos variantes:** *transparente* (`Agregar` está en Componente y la hoja lanza una excepción; es la de GoF) o *segura* (`Agregar` solo en Compuesto). Decí cuál usaste.
**Detalle que suma (opcional):** no permitir agregar dos veces el mismo hijo.
Código completo: [soluciones/03-Login-Permisos-Composite](../../soluciones/03-Login-Permisos-Composite) y el [tutorial](../programacion/03-tutorial-login-composite.md).

### 3.6 Observer (comportamiento)

**Intención:** definir una dependencia **uno a muchos**: cuando un objeto (**sujeto**) cambia de estado, **todos sus dependientes (observadores) son notificados** automáticamente.
**Participantes:** **Sujeto** (tiene la lista de observadores y los notifica: `Suscribir`, `Desuscribir`, `Notificar`) · **Observador** (interfaz: `Actualizar`) · **ObservadorConcreto** (implementa `Actualizar`). En la versión de GoF el sujeto también tiene una interfaz, pero no es obligatoria.
**Modelos:** *push* (el sujeto manda el dato en `Actualizar(dato)`) o *pull* (el observador le pide el estado al sujeto).
**En los enunciados:** "notificar", "suscribirse", "avisar cuando cambia", alertas de stock, clima, noticias. En .NET existen `event` / `delegate` (son un Observer del lenguaje), pero en el examen **implementalo con interfaces**.

```mermaid
classDiagram
    class IObserver {
        <<interface>>
        +Actualizar(Ciudad, Clima)
    }
    class Usuario {
        +Nombre
        +Actualizar(Ciudad, Clima)
    }
    class ClimaService {
        <<static>>
        +ActualizarClima(Ciudad, Clima)$
        -Notificar(Ciudad, Clima)$
    }
    class MemoryRepository {
        <<static>>
        -Dictionary~Ciudad, List~Usuario~~ suscripciones$
        +ObtenerSuscriptos(Ciudad)$ List~Usuario~
    }
    IObserver <|.. Usuario
    ClimaService ..> MemoryRepository : pide los suscriptos
    ClimaService ..> IObserver : Actualizar()
```
```csharp
public interface IObserver                              // OBSERVADOR
{
    void Actualizar(Ciudad ciudad, Clima clima);
}

public class Usuario : IObserver                        // OBSERVADOR CONCRETO
{
    public string Nombre { get; set; }
    public void Actualizar(Ciudad ciudad, Clima clima)
    {
        Console.WriteLine("Soy " + Nombre + " y me llegó: " + ciudad.Nombre + " " + clima.Temperatura + " °C");
    }
}

public static class ClimaService                        // SUJETO (en la BLL)
{
    public static void ActualizarClima(Ciudad ciudad, Clima clima)
    {
        ciudad.ClimaActual = clima;       // cambia el estado...
        Notificar(ciudad, clima);         // ...y avisa
    }

    private static void Notificar(Ciudad ciudad, Clima clima)
    {
        foreach (Usuario usuario in MemoryRepository.ObtenerSuscriptos(ciudad))
            usuario.Actualizar(ciudad, clima);
    }
}
```
Es como lo resolvió el profesor en el parcial del clima: el **sujeto es un servicio de la BLL** y las suscripciones se guardan en la DAL (`Dictionary<Ciudad, List<Usuario>>`). En el ejemplo de clase de las revistas, el sujeto es la propia `Revista`, que tiene la lista de suscriptores adentro. Las dos formas son válidas. Lo mínimo indispensable: **interfaz del observador + un sujeto que tiene la lista de suscriptos y les llama `Actualizar`**.
Código completo: [soluciones/01-Observer-Clima](../../soluciones/01-Observer-Clima).
**Error típico (tu 1er parcial):** que las suscripciones y la notificación no pasen por la BLL ni por la DAL, y que se pueda suscribir dos veces al mismo usuario.

### 3.7 Memento (comportamiento) — visto en clase

**Intención:** **guardar el estado interno** de un objeto para poder **restaurarlo después** ("deshacer"), sin romper el encapsulamiento.
**Participantes:** **Originator** (el objeto cuyo estado se guarda; crea y restaura mementos) · **Memento** (la "foto" del estado) · **Caretaker** (guarda los mementos, normalmente en una pila, sin mirarlos por dentro).
**En los enunciados:** "deshacer", "volver al estado anterior", "recuperar", "historial de cambios".
**Ejemplo de clase:** un `Personaje` (originator) guarda su salud en un `Memento` antes de recibir cada golpe; el `Caretaker` apila los mementos en un `Stack<Memento>` y, al quinto golpe dado, el personaje recupera la salud del último memento.

```csharp
public class Memento                        // la "foto"
{
    public int Salud { get; private set; }
    public Memento(int salud) { Salud = salud; }
}

public class Personaje                      // Originator
{
    public int Salud { get; private set; }
    public Memento CrearMemento() { return new Memento(Salud); }
    public void RestaurarMemento(Memento m) { Salud = m.Salud; }
}

public class Caretaker                      // guarda las fotos
{
    private Stack<Memento> mementos = new Stack<Memento>();
    private Personaje originator;
    public Caretaker(Personaje originator) { this.originator = originator; }
    public void GuardarEstado() { mementos.Push(originator.CrearMemento()); }
    public Memento ObtenerUltimoMemento() { return mementos.Count > 0 ? mementos.Pop() : null; }
}
```
**Error típico:** que el Caretaker modifique el estado del memento, o guardar el objeto entero en vez de una copia de su estado (si guardás la referencia, la "foto" cambia junto con el objeto).

### 3.8 Chain of Responsibility (comportamiento) — visto en clase

**Intención:** pasar una solicitud por una **cadena de objetos**; cada uno decide si la **resuelve** o la **pasa al siguiente** (sucesor). Quien envía no sabe quién la va a resolver.
**Participantes:** **Handler** (abstracto: tiene una referencia al **sucesor** y el método que atiende la solicitud) · **ConcreteHandlers** (cada eslabón con su regla) · **Cliente** (arma la cadena y manda la solicitud al primero).
**En los enunciados:** "aprobaciones por niveles", "según el monto lo aprueba…", "escalar", "filtros en cadena".
**Ejemplo de clase:** aprobación de préstamos. El `EjecutivoCuenta` aprueba hasta $100.000; si es más, lo pasa al `Lider` (hasta $500.000); si nadie puede, queda desaprobado.

```csharp
public abstract class Handler
{
    public Handler Successor { get; set; }
    public void SetSuccessor(Handler handler) { Successor = handler; }
    public abstract void Aprobar(Prestamo prestamo);
}

public class EjecutivoCuenta : Handler
{
    public override void Aprobar(Prestamo prestamo)
    {
        if (prestamo.Monto <= 100000)
            prestamo.Estado = EnumEstadoAprobacion.Aprobado;     // lo resuelve
        else if (Successor != null)
            Successor.Aprobar(prestamo);                          // lo pasa al siguiente
        else
            prestamo.Estado = EnumEstadoAprobacion.Desaprobado;   // fin de la cadena
    }
}

// Armado de la cadena (en el servicio de la BLL):
Handler ejecutivo = new EjecutivoCuenta();
ejecutivo.SetSuccessor(new Lider());
ejecutivo.Aprobar(prestamo);
```
**Error típico:** olvidar el caso "no hay sucesor" (la solicitud se pierde sin resolverse) o armar la cadena dentro de cada handler en vez de afuera.

### 3.9 Strategy (comportamiento)

**Intención:** definir una **familia de algoritmos**, encapsular cada uno y hacerlos **intercambiables**. El algoritmo varía sin cambiar al cliente.
**Participantes:** **Estrategia** (interfaz) · **EstrategiasConcretas** · **Contexto** (tiene una referencia a la Estrategia y la usa).
**En los enunciados:** "distintas formas de calcular" (descuentos, envío, impuestos, precio sugerido con distintos márgenes), ordenamientos.

```csharp
public interface IEstrategiaPrecio { decimal Calcular(decimal costo); }
public class MargenFijo : IEstrategiaPrecio { public decimal Calcular(decimal c) { return c * 1.7m; } }
public class Promocion : IEstrategiaPrecio { public decimal Calcular(decimal c) { return c * 1.3m; } }
public class Plato {
        public IEstrategiaPrecio Estrategia { get; set;
    } /* PrecioVenta = Estrategia.Calcular(Costo()) */ }
```
**Strategy vs. Decorator:** Strategy **reemplaza** el algoritmo; Decorator **suma** comportamiento alrededor.

### 3.10 Template Method (comportamiento) — visto en clase

**Intención:** definir el **esqueleto de un algoritmo** en un método de una clase abstracta y dejar que las subclases redefinan **algunos pasos** sin cambiar la estructura.
**Ejemplo de clase:** `ConstruccionCasa.ConstruirCasa()` siempre hace planos → cimientos → primer piso → (segundo piso) → techo → (sótano) → acabados → (pintar). `CasaLadrillo` y `CasaMadera` implementan cada paso a su manera. Los pasos opcionales se deciden con **hooks**: métodos `virtual` como `PintarRequerido()`, que devuelven `true` por defecto y la subclase puede cambiar.
```csharp
public abstract class Exportador
{
    public void Exportar() { Abrir(); EscribirDatos(); Cerrar(); }   // template method (no virtual)
    protected abstract void EscribirDatos();                          // paso que varía
    protected virtual void Abrir() { } protected virtual void Cerrar() { }
}
```

### 3.11 Facade (estructural)

**Intención:** dar una **interfaz unificada y simple** a un conjunto de interfaces de un subsistema. **Tu BLL funciona como fachada**: la UI llama a `LogService.Registrar()` y no sabe de factories, adapters ni decoradores.

### 3.12 Repository (no es GoF, pero se usa en todos los TP)

**Intención:** juntar en una clase de la DAL todo el acceso a los datos (`Agregar`, `Eliminar`, `BuscarPorX`, `ObtenerTodos`). La BLL le pide los datos al repositorio y no sabe si están en memoria, en SQL o en un archivo. En los TP se hace en memoria con una clase `static`; con **DAO + Factory** se puede elegir entre memoria y SQL. Explicación completa: [repositorio en memoria y en SQL](../programacion/04-repositorio-memoria-y-sql.md).

---

## 4. ¿Qué patrón uso? (detector de enunciados)

| Si el enunciado dice… | Pensá en… |
|---|---|
| "una única instancia", "sesión", "configuración global" | **Singleton** |
| "según el tipo, crear…", "el usuario elige dónde guardar" | **Factory** |
| "librería externa", "sistema legado", "interfaz incompatible", "integrar" | **Adapter** |
| "agregar funcionalidad opcional", "combinar", "extras", "sin modificar la clase" | **Decorator** |
| "simple y compuesto", "jerarquía", "árbol", "perfil formado por permisos", "menú y submenú" | **Composite** |
| "notificar", "suscribir", "cuando cambia… avisar" | **Observer** |
| "distintas formas de calcular", "algoritmo intercambiable" | **Strategy** |
| "mismos pasos, distinto detalle" | **Template Method** |
| "deshacer", "volver al estado anterior", "recuperar" | **Memento** |
| "aprobación por niveles", "si no puede, lo pasa al siguiente", "escalar" | **Chain of Responsibility** |
| "simplificar el acceso a un subsistema" | **Facade** |

## 5. Flashcards (tapá la columna derecha)

| Pregunta | Respuesta |
|---|---|
| Participantes del Decorator | Componente, ComponenteConcreto, Decorador (abstracto), DecoradorConcreto |
| Participantes del Adapter | Target, Adaptee, Adapter, Cliente |
| Participantes del Composite | Componente, Hoja, Compuesto, Cliente |
| Participantes del Observer | Sujeto, SujetoConcreto, Observador, ObservadorConcreto |
| Participantes del Factory Method | Producto, ProductoConcreto, Creador, CreadorConcreto |
| Participantes del Memento | Originator, Memento, Caretaker |
| Participantes del Chain of Responsibility | Handler (con su sucesor), ConcreteHandlers, Cliente |
| Participantes del Template Method | Clase abstracta (con el método plantilla y los pasos), clases concretas (implementan los pasos) |
| ¿Qué tiene de especial el constructor del Singleton? | Es privado |
| ¿Qué relación hay entre Decorador y Componente? | El decorador ES-UN componente (implementa) y TIENE-UN componente (lo contiene) |
| ¿Qué relación hay entre Compuesto y Componente? | El compuesto ES-UN componente y TIENE MUCHOS componentes |
| Adapter vs. Decorator | Adapter **cambia** la interfaz; Decorator **mantiene** la interfaz y agrega comportamiento |
| Composite vs. Decorator | Ambos son recursivos, pero Composite tiene *muchos* hijos (árbol) y Decorator envuelve *uno* (cadena) |
