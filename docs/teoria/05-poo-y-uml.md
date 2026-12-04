# Teoría 5 · POO y UML (modelado)

## 1. Los 4 pilares de la POO

| Pilar | Qué es | En C# |
|---|---|---|
| **Abstracción** | Quedarse con lo esencial de una entidad para el problema y ignorar el resto | Clases e interfaces que modelan el dominio (`MateriaPrima` tiene nombre, U.M. y precio, no "color del envase") |
| **Encapsulamiento** | Ocultar el estado interno y exponer solo lo necesario; el objeto protege sus reglas | campos `private` (`private List<Componente> hijos`) y métodos públicos para usarlos (`Agregar`, `ObtenerHijos`); `{ get; private set; }` si solo la clase lo puede cambiar (`LoginService.UsuarioLogueado`) |
| **Herencia** | Una clase deriva de otra y reutiliza o especializa su comportamiento (relación **es-un**) | `class ProductoReventa : MateriaPrima` |
| **Polimorfismo** | El mismo mensaje produce comportamientos distintos según el objeto concreto | `IVendible.ObtenerPrecioVenta()`: el `Plato` calcula costo × 1,7 y el `ProductoReventa` devuelve su precio; `abstract`/`override` en `Patente` y `Familia` |

### Clase, objeto, interfaz, clase abstracta

- **Clase**: el molde. **Objeto**: una instancia concreta (`new`).
- **Interfaz**: un **contrato** (qué se puede hacer, sin implementación). Una clase puede implementar **varias**. Se usa para *"puede hacer"*: `IObservador`, `ILogger`.
- **Clase abstracta**: no se instancia; puede tener código y estado compartido y métodos `abstract` que las hijas **deben** implementar. Herencia **simple**. Se usa para *"es un tipo de"* con código común: `Componente`, `LoggerDecorator`.

| | Interfaz | Clase abstracta |
|---|---|---|
| ¿Tiene implementación? | No (en C# 7.3) | Sí, puede tener |
| ¿Tiene campos? | No | Sí |
| ¿Cuántas puedo heredar o implementar? | Muchas | Una |
| ¿Constructor? | No | Sí (protected) |

### Modificadores de acceso
`public` (todos) · `private` (solo la clase) · `protected` (la clase y sus hijas) · `internal` (solo el mismo proyecto o assembly; ojo: si creás una clase sin poner nada, es `internal` y **no se ve desde otro proyecto**; en capas las clases van `public`).

### Sobrecarga vs. sobrescritura
- **Sobrecarga (overload)**: mismo nombre, distintos parámetros, en la misma clase (`LoggerFactory.Crear(tipo)` y `Crear(tipo, ruta)`).
- **Sobrescritura (override)**: la clase hija redefine un método `virtual` o `abstract` de la padre.

## 2. Principios de diseño

- **Alta cohesión**: cada clase hace una sola cosa bien.
- **Bajo acoplamiento**: las clases dependen lo menos posible unas de otras, y de interfaces antes que de clases concretas.
- **SOLID**:
  - **S**ingle Responsibility: una sola razón para cambiar.
  - **O**pen/Closed: abierto a la extensión, cerrado a la modificación (agregar un decorador nuevo sin tocar los que existen).
  - **L**iskov: una subclase tiene que poder usarse donde se usa su padre.
  - **I**nterface Segregation: interfaces chicas y específicas.
  - **D**ependency Inversion: depender de abstracciones (interfaces), no de concreciones. Ejemplo: `LogService` trabaja con `ILogger` y no sabe si es memoria o archivo.

## 3. UML: diagramas que tenés que saber

- **Estructurales**: **clases**, objetos, componentes, despliegue, paquetes.
- **De comportamiento**: **casos de uso**, **secuencia**, actividades, estados.

### 3.1 Diagrama de clases: notación

Una clase tiene 3 compartimentos: **nombre**, **atributos** y **métodos**. Visibilidad: `+` público, `-` privado, `#` protegido, `~` interno. Lo subrayado (o con `$` en Mermaid) es **estático**; lo que está en *cursiva* es **abstracto**.

| Relación | Significado | Símbolo UML | Mermaid | Ejemplo |
|---|---|---|---|---|
| **Asociación** | "conoce a" / usa de forma estable | línea | `A --> B` | `Venta --> Cliente` |
| **Agregación** | todo-parte **débil**: la parte puede existir sin el todo | rombo **vacío** en el todo | `A o-- B` | `Familia o-- Componente` (una patente existe sin la familia) |
| **Composición** | todo-parte **fuerte**: la parte nace y muere con el todo | rombo **lleno** en el todo | `A *-- B` | `Venta *-- DetalleVenta` (un detalle no existe sin su venta) |
| **Herencia / generalización** | "es un" | flecha con triángulo vacío hacia el padre | `Padre <\|-- Hija` | `MateriaPrima <\|-- ProductoReventa` |
| **Realización** | implementa una interfaz | flecha punteada con triángulo vacío | `IInterfaz <\|.. Clase` | `IVendible <\|.. Plato` |
| **Dependencia** | usa temporalmente (un parámetro o una variable local) | flecha punteada | `A ..> B` | `LoggerFactory ..> ILogger` |

**Multiplicidad**: `1`, `0..1`, `*` o `0..*`, `1..*`. Ejemplo: `Venta "1" *-- "1..*" DetalleVenta` = una venta tiene uno o más detalles.

**Clase de asociación**: cuando la relación tiene datos propios. Por ejemplo, el **stock** es de una materia prima **en** una sucursal (`Stock` con `Cantidad`).

### 3.2 Casos de uso
Actores (monigotes), casos de uso (óvalos con verbo: "Registrar venta"), límite del sistema (rectángulo). Relaciones: **include** (siempre se ejecuta: "Registrar venta" *include* "Descontar stock"), **extend** (opcional o condicional: "Aplicar descuento" *extend* "Registrar venta"), generalización entre actores.

### 3.3 Secuencia
Muestra los **mensajes entre objetos en el tiempo**: líneas de vida verticales, flechas de mensaje, retorno punteado, bloques `alt` (si/sino) y `loop`. Ejemplo: el login en [04-arquitectura-en-capas.md](04-arquitectura-en-capas.md#4-flujo-de-un-caso-de-uso-ejemplo-login).

## 4. Del código al diagrama (practicá esto)

```csharp
public class Familia : Componente
{
    private List<Componente> hijos;
}
```
→ `Componente <|-- Familia` (herencia) y `Familia o-- "0..*" Componente` (agregación, porque los hijos existen por sí mismos).

```csharp
public class Venta
{
    public List<DetalleVenta> Detalles { get; set; }   // los detalles son parte de la venta
    public Cliente Cliente { get; set; }
}
```
→ `Venta "1" *-- "1..*" DetalleVenta` (composición) y `Venta --> "1" Cliente` (asociación).
