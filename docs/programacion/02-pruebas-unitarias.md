# Programación 2 · Casos de prueba con MSTest (.NET Framework)

> El encabezado de los parciales dice: **"Generar casos de prueba con las herramientas que usted desee para cada punto."** En el 1er parcial no hubo ninguno y te lo marcaron.

## 1. Crear el proyecto

*Agregar → Nuevo proyecto →* **Proyecto de prueba unitaria (.NET Framework)** → nombre `Tests` → referenciar BE, DAL y BLL.
Ejecutar: *Prueba → Explorador de pruebas* → **Ejecutar todas** (`Ctrl+R, A`). Verde = pasó, rojo = falló.

## 2. Anatomía de un test

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BE;
using BLL;
using DAL;

namespace Tests
{
    [TestClass]                                  // clase que contiene tests
    public class ClienteBLLTests
    {
        private ClienteBLL _bll;

        [TestInitialize]                         // corre ANTES de CADA test
        public void Inicializar()
        {
            _bll = new ClienteBLL(new ClienteRepositorioMemoria());   // datos nuevos = tests independientes
        }

        [TestMethod]                             // un test
        public void Registrar_DatosValidos_LoAgrega()        // Metodo_Escenario_Resultado
        {
            // Arrange (preparar): ya está en Inicializar

            // Act (ejecutar)
            _bll.Registrar("Ana", "30111222");

            // Assert (verificar)
            Assert.AreEqual(1, _bll.ObtenerTodos().Count);
        }

        [TestMethod]
        public void Registrar_DniDuplicado_LanzaReglaDeNegocio()
        {
            _bll.Registrar("Ana", "30111222");

            Assert.ThrowsException<ReglaDeNegocioException>(() => _bll.Registrar("Otra", "30111222"));
        }

        [TestCleanup]                            // corre DESPUÉS de cada test (limpiar Singletons, archivos)
        public void Limpiar() { }
    }
}
```

## 3. Aserciones más usadas

| Aserción | Para qué |
|---|---|
| `Assert.AreEqual(esperado, actual)` | Igualdad (¡el **esperado va primero**!) |
| `Assert.AreNotEqual(a, b)` | Distintos |
| `Assert.IsTrue(cond)` / `Assert.IsFalse(cond)` | Condiciones |
| `Assert.IsNull(x)` / `Assert.IsNotNull(x)` | Nulos |
| `Assert.IsInstanceOfType(obj, typeof(X))` | Verificar el tipo que devuelve una **Factory** |
| `Assert.ThrowsException<TExc>(() => ...)` | Que se lance la excepción (reglas de negocio) |
| `StringAssert.Contains(texto, parte)` | Que un texto contenga algo |
| `CollectionAssert.Contains(lista, item)` | Que una colección contenga algo |
| `[ExpectedException(typeof(X))]` | Forma vieja de esperar una excepción (sigue funcionando) |

## 4. ¿Qué testear? (checklist por punto del enunciado)

- **Cada regla de la BLL**: un test del caso válido y uno de cada caso inválido.
- **Valores límite**: si la temperatura válida es de -90 a 60, probá -91 y 61.
- **Cada patrón:**
  - *Observer*: al cambiar el estado, **todos** los suscriptos reciben la notificación; el desuscripto, no.
  - *Decorator*: el decorador **agrega** su comportamiento **y delega** (el componente de abajo recibió el dato); dos decoradores apilados funcionan.
  - *Adapter*: guardar y leer devuelve **los mismos datos** (ida y vuelta).
  - *Factory*: para cada tipo devuelve **la clase correcta** (`IsInstanceOfType`).
  - *Composite*: una familia anidada devuelve **todas** las hojas; no se permiten ciclos ni duplicados.
  - *Singleton*: `Instancia` siempre es el mismo objeto (`Assert.AreSame(Sesion.Instancia, Sesion.Instancia)`).
- **Cálculos**: `PrecioCostoTotal()` con números hechos a mano (en el comentario, mostrá la cuenta).

## 5. Cómo hacer testeable el código (por qué las soluciones están escritas así)

| Problema | Solución |
|---|---|
| La entidad hace `Console.WriteLine` → no hay nada que verificar | Que guarde el dato (lista de notificaciones) y que la UI lo muestre |
| La BLL hace `new RepositorioMemoria()` adentro → todos los tests comparten datos | Constructor que **recibe la interfaz** del repositorio |
| Un decorador escribe en `Console` | Recibir un `TextWriter` (en el test: `new StringWriter()`) |
| Singleton con estado (sesión) | `[TestCleanup]` que lo limpie (por ejemplo, `Logout`) |
| Un archivo real | `Path.GetTempPath()` + `Guid.NewGuid()`; borrarlo en `[TestCleanup]` |

Ver los tests completos en `soluciones/*/Tests`.
