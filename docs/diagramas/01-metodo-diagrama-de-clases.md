# Diagramas 1 · Método para hacer un diagrama de clases del dominio (sin IA)

> Consigna típica: *"Se solicita realizar el diagrama de clases del dominio de su solución."*
> El error más común es empezar a dibujar. **Primero se analiza el texto, después se dibuja.**

## Los 7 pasos

### Paso 1. Subrayá los **sustantivos** → candidatos a clase
Leé el enunciado **dos veces**. En la segunda, subrayá cada sustantivo importante. Ejemplo (Tema 1): *materia prima, stock, sucursal, categoría, unidad de medida, compra, proveedor, factura, detalle, venta, cliente, plato, ítem, bebida, postre, BOM, movimiento*.

### Paso 2. Filtrá: ¿clase, atributo o nada?
| Pregunta | Si la respuesta es sí… |
|---|---|
| ¿Tiene datos propios **y** comportamiento o identidad? | **Clase** (`MateriaPrima`, `Venta`) |
| ¿Es un solo valor simple que describe a otra cosa? | **Atributo** (`nombre`, `DNI`, `fecha`) |
| ¿Es un conjunto cerrado de valores? | **Enum** (`UnidadMedida`, `TipoMovimiento`) |
| ¿Es un sinónimo de otra clase? | Unificar ("BOM" = la receta del `Plato`) |
| ¿Es el sistema en sí o un actor externo sin datos? | Descartar ("cadena de restaurantes", "la aplicación") |
| ¿Es un cálculo? | **Método** (`PrecioCostoTotal()`), no atributo |

### Paso 3. Atributos de cada clase
Copiá **literalmente** los que da el enunciado (*"Como atributos identificaremos: Nombre, categoría, unidad de medida, punto de pedido y precio unitario"*). El corrector busca esas palabras.

### Paso 4. Relaciones: para cada par de clases, preguntá
- ¿**Es un** tipo de…? → **herencia** (`ProductoReventa` es una `MateriaPrima`).
- ¿**Puede hacer** lo mismo que otra cosa distinta? → **interfaz** (Plato y ProductoReventa *se pueden vender* → `IVendible`).
- ¿**Está formado por**… y la parte **no existe sola**? → **composición** (`Venta` y sus `DetalleVenta`).
- ¿**Está formado por**… y la parte **existe sola**? → **agregación** (`Plato` y las `MateriaPrima` de la receta, a través de `ItemReceta`).
- ¿Solo **conoce** a…? → **asociación** (`Venta` → `Cliente`).
- ¿La relación **tiene datos propios**? → **clase intermedia** (stock *de una MP en una sucursal* → `Stock` con `cantidad`; ingrediente *de un plato con cantidad y U.M.* → `ItemReceta`).

### Paso 5. Multiplicidades
Para cada relación leé en voz alta en los dos sentidos: *"una venta tiene uno o más detalles; un detalle pertenece a una sola venta"* → `Venta "1" *-- "1..*" DetalleVenta`.

### Paso 6. Métodos importantes
Solo los que expresan **reglas del enunciado**: `PrecioCostoTotal()`, `PrecioVentaSugerido()`, `RegistrarVenta()`, `Revalorizar()`, `Convertir()`. No hace falta poner getters y setters.

### Paso 7. Patrones y verificación contra el enunciado
- ¿Algún punto pide un patrón? ("registrar cada movimiento en un repositorio aparte" → Repository; "notificar" → Observer; "simple y compuesto" → Composite).
- **Recorré el enunciado punto por punto** y marcá en el diagrama dónde se resuelve cada uno. Si un punto no tiene dónde resolverse, falta algo.
- Lo que el enunciado deja **fuera de alcance** ("el traspaso entre sucursales queda fuera") **no se modela**, y conviene decirlo en una nota.

## Plantilla Mermaid (para pasar en limpio en el repo)

```text
classDiagram
    class NombreClase {
        -tipo atributoPrivado
        +tipo PropiedadPublica
        +Metodo(param) tipoRetorno
    }
    class IInterfaz {
        <<interface>>
        +Metodo() tipo
    }
    class Abstracta {
        <<abstract>>
    }
    class TipoEnum {
        <<enumeration>>
        VALOR1
        VALOR2
    }
    Padre <|-- Hija
    IInterfaz <|.. Implementa
    Todo "1" *-- "1..*" ParteFuerte
    Todo "1" o-- "0..*" ParteDebil
    A "1" --> "1" B : nombreRol
    A ..> B : usa
```

En papel: rombo **lleno** = composición, rombo **vacío** = agregación, triángulo **vacío** con línea llena = herencia, triángulo vacío con línea **punteada** = interfaz.

## Errores que restan puntos

- Poner las **FK como atributos** (`idCliente : int` en Venta). En el diagrama de clases se usa la **relación** con `Cliente`, no el id.
- Listas como atributo **y** como relación a la vez (duplicado).
- Clases sin atributos que no aportan nada, o al revés: todo metido en una clase gigante.
- Olvidar la **conversión de unidades** o el **margen 1,7**: son reglas explícitas del enunciado.
- No modelar lo que el enunciado **remarca** (en el Tema 1: stock **por sucursal**, la **revalorización** con el precio de la compra y el **repositorio aparte** de movimientos).
