# Programación 1 · Receta: resolver un parcial práctico en capas (orden y tiempos)

> La grilla de la práctica (foto del parcial): **20 patrones · 20 interfaz de usuario · 20 aplicación en capas · 20 persistencia · 20 claridad, legibilidad y documentación.** Esta receta cubre los cinco.

## El nivel que piden: el estilo de los ejemplos de clase

Los ejemplos del profesor (préstamos con Chain of Responsibility, clima con Observer, casas con Template Method, personaje con Memento) son **programas chicos y directos**. No hace falta más que esto:

| Capa | Cómo la hace el profesor |
|---|---|
| **Domain** (o `DomainModel`) | Clases con propiedades `public … { get; set; }`, enums y las interfaces o clases abstractas del patrón (`IObserver`, `Handler`). Un constructor solo cuando hace falta inicializar algo (`Estado = Solicitado`) |
| **BLL** | Clases **`static`** con nombre `XxxService` (`ClimaService`, `PrestamoService`, `SuscripcionService`). Ahí van las reglas y se usa el patrón (el sujeto que notifica, la cadena de aprobación) |
| **DAL** | Un repositorio **`static`** en memoria (`MemoyRepository`) con `List<>` o `Dictionary<>`, métodos `Agregar`, `Obtener`, `GetByX`, y control de duplicados con un `foreach` |
| **UI** | El `Program.cs` (o el form) arma los datos de prueba y llama a los servicios, mostrando el resultado en pantalla |

Detalles que se repiten en sus ejemplos:
- Comentarios que marcan el **rol de cada clase en el patrón** (`//SUBJECT`, `// Crear el Originator`).
- Mensajes por consola dentro de las clases del patrón (`Console.WriteLine($"Ejecutando la aprobación -> Lider")`) para que se **vea funcionar** en la demo.
- Para errores, `throw new Exception("...")` alcanza.
- Las capas pueden ser **proyectos** (préstamos: `DomainModel`, `BLL` y la UI) o **carpetas** dentro de un proyecto (clima: `Domain`, `Bll`, `Dal`). Cuando el enunciado dice *"mínimamente 4 capas (UI + BLL + DAL + DomainModel)"*, usá **proyectos**: es lo que te pidieron corregir en el 2do parcial.

> Las plantillas de abajo usan interfaces para los repositorios y constructores que los reciben. Eso **está bien y suma**, pero no es obligatorio: con el estilo de la tabla de arriba aprobás. Elegí uno y sé consistente. Ejemplo del estilo de clase completo: el [tutorial del login](03-tutorial-login-composite.md).

## 0. Antes de tocar la PC (10 % del tiempo)

1. Leé el enunciado entero **dos veces**.
2. En papel, hacé **3 listas**:
   - **Entidades (Domain)**: sustantivos con datos.
   - **Casos de uso (BLL)**: verbos ("loguearse", "registrar", "notificar", "calcular").
   - **Patrones**: los que pide explícitamente + los que detectás ([tabla detector](../teoria/03-patrones-de-diseno.md#4-qué-patrón-uso-detector-de-enunciados)).
3. Para **cada** patrón, escribí sus **participantes** y qué clase tuya cumple cada rol:

   ```
   DECORATOR → Componente: ILogger · Concretos: LoggerMemoria, ArchivoAdapter
               Decorador: LoggerDecorator (abstract) · Dec. concretos: Filtro, Consola
   ```
   Si no podés completar la tabla, **todavía no entendiste el patrón**: releé la ficha.
4. Dibujá un mini diagrama de clases (5 minutos).

## 1. Orden de construcción (de abajo hacia arriba)

| # | Paso | Qué hacer | Compilar |
|---|---|---|---|
| 1 | **Solución** | Proyectos .NET Framework + referencias ([setup](00-setup-net-framework.md)) | ✅ |
| 2 | **Domain** | Entidades con constructor y `{ get; private set; }`. Enums. `ReglaDeNegocioException`. Interfaces del patrón que sean del dominio (`IObservador`, `Componente`) | ✅ |
| 3 | **DAL** | `interface IRepositorio` + `RepositorioMemoria` (lista). Si hay "base en memoria" compartida: Singleton con datos de prueba | ✅ |
| 4 | **BLL** | Una clase `XxxBLL` por caso de uso, con **validaciones** que lanzan excepción. Dos constructores: uno por defecto (para la UI) y uno que recibe la interfaz del repositorio (para poder cambiarlo, por ejemplo por uno SQL). Factories y decoradores | ✅ |
| 5 | **UI + demo** | Solo llama a la BLL. `try { ... } catch (ReglaDeNegocioException ex) { mostrar ex.Message }`. Armá la demo como **casos de prueba** numerados: por cada caso de uso, 1 camino feliz + 1 o 2 errores, y por cada patrón un caso que lo muestre funcionando ([cómo](02-casos-de-prueba-demo.md)) | ✅ ▶️ ejecutar |
| 6 | **Documentación** | Comentarios `///` en las clases clave indicando el **rol en el patrón**, y un README corto | ✅ |

> **Compilá después de cada paso** (Ctrl+Shift+B). Diez errores juntos al final te hacen perder el parcial; uno por vez se arregla en un minuto.

## 2. Plantillas mínimas por capa (C# 7.3)

**Domain: entidad**
```csharp
using System;

namespace Domain
{
    public class Cliente
    {
        public Cliente(string nombre, string dni)
        {
            Nombre = nombre;
            Dni = dni;
        }

        public string Nombre { get; private set; }
        public string Dni { get; private set; }
    }

    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string mensaje) : base(mensaje) { }
    }
}
```

**DAL: repositorio**
```csharp
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public interface IClienteRepositorio
    {
        void Agregar(Cliente c);
        Cliente BuscarPorDni(string dni);
        List<Cliente> ObtenerTodos();
    }

    public class ClienteRepositorioMemoria : IClienteRepositorio
    {
        private readonly List<Cliente> _clientes = new List<Cliente>();
        public void Agregar(Cliente c) { _clientes.Add(c); }
        public Cliente BuscarPorDni(string dni) { return _clientes.FirstOrDefault(c => c.Dni == dni); }
        public List<Cliente> ObtenerTodos() { return new List<Cliente>(_clientes); }
    }
}
```

**BLL: reglas de negocio**
```csharp
using System.Collections.Generic;
using Domain;
using DAL;

namespace BLL
{
    public class ClienteBLL
    {
        private readonly IClienteRepositorio _repo;

        public ClienteBLL() : this(new ClienteRepositorioMemoria()) { }     // UI
        public ClienteBLL(IClienteRepositorio repo) { _repo = repo; }       // otro repositorio (ej. SQL)

        public Cliente Registrar(string nombre, string dni)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ReglaDeNegocioException("El nombre es obligatorio.");
            if (_repo.BuscarPorDni(dni) != null)
                throw new ReglaDeNegocioException("Ya existe un cliente con ese DNI.");

            Cliente c = new Cliente(nombre.Trim(), dni);
            _repo.Agregar(c);
            return c;
        }

        public List<Cliente> ObtenerTodos() { return _repo.ObtenerTodos(); }
    }
}
```
> Ojo: si dos BLL tienen que ver **los mismos datos**, el `new ClienteRepositorioMemoria()` del constructor por defecto crea listas distintas. Solución: un Singleton `BaseDeDatosMemoria.Instancia` en la DAL ([ejemplo](../../soluciones/01-Observer-Clima/DAL/Repositorios.cs)).

**UI: consola**
```csharp
using System;
using Domain;
using BLL;

namespace UI
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            ClienteBLL clientes = new ClienteBLL();
            try
            {
                clientes.Registrar("Ana", "30111222");
                clientes.Registrar("", "1");          // provoca la regla
            }
            catch (ReglaDeNegocioException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            Console.ReadKey();
        }
    }
}
```

## 3. Puntos de la grilla: cómo conseguir los 100

| Ítem (20 c/u) | Qué mira el profesor | Cómo asegurarlo |
|---|---|---|
| **Patrones** | Que estén **todos los participantes**, que el patrón se **use** de verdad y que no esté forzado | Tabla de participantes en papel; un caso de la demo por patrón; comentario `// PATRÓN X: rol Y` |
| **Interfaz de usuario** | Que funcione, que muestre los errores y que **evidencie lo pedido** ("dos usuarios distintos", "menú según el perfil") | Hacer la demo que pide el enunciado; mensajes claros; nada de lógica en los forms |
| **Capas** | Un proyecto por capa, referencias correctas, BLL con reglas | La tabla de referencias; UI sin `using DAL;` |
| **Persistencia** | Repositorio detrás de una interfaz (memoria o BD); los datos sobreviven entre pantallas | Interfaz `IRepositorio`; Singleton de datos en memoria; script SQL si te lo piden |
| **Claridad y documentación** | Nombres claros en español, PascalCase, sin código muerto ni `using` sin usar, comentarios útiles | `Ctrl+K, Ctrl+D`; borrar lo no usado; `///` en las clases del patrón |

## 4. Si te quedan 5 minutos

1. Compilá en limpio: *Compilar → Recompilar solución*.
2. Ejecutá la UI y recorré **todos** los casos de la demo, como se los vas a mostrar al profesor.
3. Revisá que cada caso dé lo que dice "Esperado".
4. Borrá los `Console.WriteLine` de debug, el código comentado y los `using` grises.
5. Verificá que **todos** los `.csproj` sean .NET Framework.
