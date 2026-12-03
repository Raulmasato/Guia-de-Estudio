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

Toda la guía está escrita con este estilo. Ejemplo completo: el [tutorial del login](03-tutorial-login-composite.md).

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
| 2 | **Domain** | Clases con `{ get; set; }`, enums y las interfaces o clases abstractas del patrón (`IObserver`, `Componente`) | ✅ |
| 3 | **DAL** | Repositorio `static` en memoria: una `List<>` (o `Dictionary<>`) `static`, métodos `Agregar` / `Buscar` / `ObtenerTodos` y datos de prueba en un constructor `static` ([explicación](04-repositorio-memoria-y-sql.md)) | ✅ |
| 4 | **BLL** | Clases `static` `XxxService`: llaman a la DAL, tienen las reglas (`throw new Exception("...")`) y usan el patrón | ✅ |
| 5 | **UI + demo** | Solo llama a los servicios. `try { ... } catch (Exception ex) { mostrar ex.Message }`. Armá la demo como **casos de prueba** numerados: por cada punto del enunciado, 1 caso que funciona + 1 que da error, y por cada patrón un caso que lo muestre ([cómo](02-casos-de-prueba-demo.md)) | ✅ ▶️ ejecutar |
| 6 | **Documentación** | Comentarios que digan el **rol de cada clase en el patrón** (`// PATRÓN OBSERVER - SUJETO`) | ✅ |

> **Compilá después de cada paso** (Ctrl+Shift+B). Diez errores juntos al final te hacen perder el parcial; uno por vez se arregla en un minuto.

## 2. Plantillas mínimas por capa (C# 7.3)

Ejemplo: registrar clientes sin DNI repetido. (Visual Studio ya pone arriba los `using System; using System.Collections.Generic; ...`; acá solo se muestran los que tenés que agregar vos.)

**Domain: la entidad**
```csharp
namespace Domain
{
    public class Cliente
    {
        public string Nombre { get; set; }

        public string Dni { get; set; }
    }
}
```

**DAL: el repositorio en memoria**
```csharp
using Domain;

namespace DAL
{
    public static class ClienteRepository
    {
        private static List<Cliente> clientes = new List<Cliente>();

        public static void Agregar(Cliente cliente)
        {
            clientes.Add(cliente);
        }

        public static Cliente BuscarPorDni(string dni)
        {
            foreach (Cliente item in clientes)
            {
                if (item.Dni == dni)
                    return item;
            }
            return null;
        }

        public static List<Cliente> ObtenerTodos()
        {
            return clientes;
        }
    }
}
```

**BLL: el servicio con las reglas**
```csharp
using DAL;
using Domain;

namespace BLL
{
    public static class ClienteService
    {
        public static void Registrar(Cliente cliente)
        {
            if (string.IsNullOrEmpty(cliente.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (ClienteRepository.BuscarPorDni(cliente.Dni) != null)
                throw new Exception("Ya existe un cliente con ese DNI");

            ClienteRepository.Agregar(cliente);
        }

        public static List<Cliente> ObtenerTodos()
        {
            return ClienteRepository.ObtenerTodos();
        }
    }
}
```

**UI: la demo en consola**
```csharp
using BLL;
using Domain;

namespace UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CASO 1: registrar a Ana (esperado: queda 1 cliente)");
            Cliente ana = new Cliente();
            ana.Nombre = "Ana";
            ana.Dni = "30111222";
            ClienteService.Registrar(ana);
            Console.WriteLine("   Clientes: " + ClienteService.ObtenerTodos().Count);

            Console.WriteLine("CASO 2: registrar otro con el mismo DNI (esperado: error)");
            try
            {
                Cliente otro = new Cliente();
                otro.Nombre = "Otro";
                otro.Dni = "30111222";
                ClienteService.Registrar(otro);
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
```

**Las referencias:** UI → Domain, BLL · BLL → Domain, DAL · DAL → Domain. La UI **nunca** llama al repositorio: siempre pasa por el servicio.

## 3. Puntos de la grilla: cómo conseguir los 100

| Ítem (20 c/u) | Qué mira el profesor | Cómo asegurarlo |
|---|---|---|
| **Patrones** | Que estén **todos los participantes**, que el patrón se **use** de verdad y que no esté forzado | Tabla de participantes en papel; un caso de la demo por patrón; comentario `// PATRÓN X: rol Y` |
| **Interfaz de usuario** | Que funcione, que muestre los errores y que **evidencie lo pedido** ("dos usuarios distintos", "menú según el perfil") | Hacer la demo que pide el enunciado; mensajes claros; nada de lógica en los forms |
| **Capas** | Un proyecto por capa, referencias correctas, BLL con reglas | La tabla de referencias; UI sin `using DAL;` |
| **Persistencia** | Que los datos se guarden en la **DAL** (memoria o BD) y no sueltos en la UI o en la BLL | Repositorio `static` en memoria; si te lo piden, el script SQL y [la versión con SQL Server](04-repositorio-memoria-y-sql.md#3-el-mismo-repositorio-en-sql-server) |
| **Claridad y documentación** | Nombres claros en español, PascalCase, sin código muerto ni `using` sin usar, comentarios útiles | `Ctrl+K, Ctrl+D`; borrar lo no usado; comentarios en las clases del patrón |

## 4. Si te quedan 5 minutos

1. Compilá en limpio: *Compilar → Recompilar solución*.
2. Ejecutá la UI y recorré **todos** los casos de la demo, como se los vas a mostrar al profesor.
3. Revisá que cada caso dé lo que dice "Esperado".
4. Borrá los `Console.WriteLine` de debug, el código comentado y los `using` grises.
5. Verificá que **todos** los `.csproj` sean .NET Framework.
