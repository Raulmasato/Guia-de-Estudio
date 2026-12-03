# Kata 0 · Calentamiento: cada patrón en 10 minutos

> Hacelo **antes de cada sesión de estudio** (elegí 2 patrones al azar). Es como hacer escalas en un instrumento: el objetivo es que el **esqueleto** te salga sin pensar, para que en el parcial gastes la cabeza en el problema y no en recordar la estructura.

**Reglas:** proyecto de consola .NET Framework nuevo (o papel). 10 minutos por patrón. Sin mirar nada. Al terminar, compará con la [ficha](../../teoria/03-patrones-de-diseno.md) y anotá qué te faltó.

| # | Patrón | Mini-problema | Tiene que tener |
|---|---|---|---|
| 1 | Singleton | `Configuracion` con una propiedad `Idioma` | constructor privado, instancia estática, propiedad `Instancia` |
| 2 | Simple Factory | `NotificadorFactory.Crear(TipoNotificacion)` → Email, SMS o WhatsApp | interfaz `INotificador`, 3 concretas, `switch` con `default` que lanza una excepción |
| 3 | Factory Method | `CreadorReporte` abstracto con `CrearReporte()`; `CreadorPdf`, `CreadorExcel` | método abstracto de creación + un método que lo usa |
| 4 | Adapter | Tu sistema espera `ITemperatura.ObtenerCelsius()`; tenés `SensorYanqui.LeerFahrenheit()` | el adapter implementa el target, contiene al adaptee y convierte: `(f - 32) * 5 / 9` |
| 5 | Decorator | `ICafe { decimal Costo(); string Descripcion(); }`, `CafeSimple`, extras `ConLeche` (+200) y `ConCrema` (+350) | decorador abstracto; `new ConCrema(new ConLeche(new CafeSimple()))` cuesta lo correcto |
| 6 | Composite | `Archivo` (tamaño) y `Carpeta` (contiene archivos y carpetas); `TamañoTotal()` | componente abstracto, recursión en el compuesto |
| 7 | Observer | `Producto` (sujeto) avisa a los `Cliente`s cuando vuelve a haber stock | 2 interfaces, la lista en el sujeto, estado + notificar al cambiar |
| 8 | Strategy | `CalculadoraEnvio` con estrategias `Moto`, `Correo`, `RetiroEnLocal` | interfaz de estrategia; el contexto la recibe y se puede cambiar |
| 9 | Template Method | `Bebida.Preparar()` = hervir agua → `AgregarIngrediente()` → servir; `Te`, `Mate` | método plantilla no virtual + pasos abstractos |
| 11 | Memento | `Editor` con un `Texto`; el `Historial` (caretaker) permite `Deshacer()` el último cambio | memento con una copia del texto, `Stack<Memento>` en el caretaker |
| 12 | Chain of Responsibility | Reintegros de gastos: el supervisor aprueba hasta $50.000, el gerente hasta $200.000 y el director el resto | handler abstracto con sucesor, la cadena se arma afuera, caso "sin sucesor" |
| 10 | Repository | `IProductoRepositorio` + `ProductoRepositorioMemoria` | interfaz + implementación con una lista; `BuscarPorCodigo` con LINQ |

**Prueba rápida:** para los patrones 4, 5 y 6, escribí en el `Main` un caso que muestre el resultado esperado (por ejemplo, el costo del café decorado).

### Respuesta esperada del 5 (para que verifiques)
`new ConCrema(new ConLeche(new CafeSimple()))` con un café simple de $1000 → `Costo()` = 1000 + 200 + 350 = **1550**, y `Descripcion()` = `"Café, con leche, con crema"`.
