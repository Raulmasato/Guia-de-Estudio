# Diagramas 2 · Ejercicio resuelto: cadena de restaurantes (Parcial, Tema 1)

> ⏱️ **Primero hacelo vos.** Tenés 30 minutos y papel (como en el parcial). Usá el [método de 7 pasos](01-metodo-diagrama-de-clases.md). Recién después leé la solución.

## Enunciado (resumen del parcial)

Diseñar una aplicación que administre **compras, ventas y BOM** (*Bill of Materials*) de una cadena de restaurantes:

1. **Compras:** las materias primas tienen **stock por sucursal**. Atributos: nombre, categoría, unidad de medida, punto de pedido y precio unitario (según la U.M.). Las compras se hacen a un **proveedor** registrando la fecha, el monto total de la factura abonada y el **detalle**. **El precio de la compra revaloriza el stock.**
2. **Ventas:** a un **cliente final** (nombre y DNI). Una venta tiene uno o varios **platos** y/o **ítems individuales** (bebidas, postres, cafetería). Sin impuestos. Al vender se **descuenta el stock** de materias primas.
3. **BOM:** un plato está formado por materias primas con **cantidad y unidad de medida**. Ejemplo: milanesa con puré = 150 g de bola de lomo + 120 g de papa + 50 g de pan rallado + 1 huevo; si había 10 kg de lomo, quedan **9,85 kg**. Sin desperdicio. **Precio de costo total = Σ (precio unitario × cantidad)**, con **conversión de unidades**. **Precio de venta sugerido = costo × 1,7.**
4. Bebidas, pan y cualquier producto de **reventa** pueden ir en compras **y** en ventas.
5. Registrar cada **movimiento** (compra, venta o ajuste) en un **repositorio aparte**: fecha, acción, cantidad anterior y cantidad actual, sobre las materias primas.
6. El **traspaso entre sucursales** queda **fuera de alcance**.

---

<details>
<summary><b>👉 Solución (abrir solo después de intentarlo)</b></summary>

## Análisis (pasos 1 y 2)

| Sustantivo | Decisión | Por qué |
|---|---|---|
| Materia prima | **Clase** `MateriaPrima` | Atributos dados por el enunciado + `Revalorizar()` |
| Stock | **Clase** `Stock` | Es de *una* MP *en una* sucursal y tiene cantidad: clase intermedia |
| Sucursal | **Clase** `Sucursal` | Tiene los stocks y recibe compras, ventas y ajustes |
| Categoría | **Clase** `Categoria` | Se comparte entre muchas MP (también puede ser un enum; justificalo) |
| Unidad de medida | **Enum** `UnidadMedida` + `ConversorUnidades` | Conjunto cerrado (kg, g, l, ml, unidad) y la conversión es una regla |
| Compra, detalle | `Compra` *-- `DetalleCompra` | El detalle no existe sin la compra |
| Proveedor | **Clase** `Proveedor` | |
| Factura abonada | **Atributo** `montoFactura` de Compra | El enunciado solo pide el monto |
| Venta, detalle | `Venta` *-- `DetalleVenta` | |
| Cliente | **Clase** `Cliente` (nombre, DNI) | |
| Plato / BOM | **Clase** `Plato` + `ItemReceta` | La BOM es la lista de ítems de receta; cada ítem tiene MP, cantidad y U.M. propia |
| Bebida, postre, pan, reventa | **Clase** `ProductoReventa` | Se compra (es una MP: tiene stock) **y** se vende |
| "Plato o ítem individual" en una venta | **Interfaz** `IVendible` | El detalle de venta acepta las dos cosas: polimorfismo |
| Movimiento | **Clase** `Movimiento` + enum `TipoMovimiento` | |
| Repositorio aparte | **Interfaz** `IRepositorioMovimientos` | Patrón Repository |
| Traspaso entre sucursales | **No se modela** | Fuera de alcance |

## Diagrama

```mermaid
classDiagram
    direction LR

    class Sucursal {
        +string Nombre
        +ObtenerStock(MateriaPrima) decimal
        +RegistrarCompra(Compra)
        +RegistrarVenta(Venta)
        +AjustarStock(MateriaPrima, decimal, string)
    }
    class Stock {
        +decimal Cantidad
        +bool DebePedir
    }
    class Categoria {
        +string Nombre
    }
    class UnidadMedida {
        <<enumeration>>
        Kilogramo
        Gramo
        Litro
        Mililitro
        Unidad
    }
    class ConversorUnidades {
        <<static>>
        +Convertir(decimal, UnidadMedida, UnidadMedida)$ decimal
    }
    class MateriaPrima {
        +string Nombre
        +UnidadMedida UnidadMedida
        +decimal PuntoPedido
        +decimal PrecioUnitario
        +Revalorizar(decimal)
    }
    class IVendible {
        <<interface>>
        +string Nombre
        +decimal PrecioVenta
        +ObtenerConsumo(decimal) Dictionary
    }
    class ProductoReventa {
        +decimal PrecioVenta
    }
    class Plato {
        +string Nombre
        +PrecioCostoTotal() decimal
        +PrecioVentaSugerido() decimal
    }
    class ItemReceta {
        +decimal Cantidad
        +UnidadMedida UnidadMedida
        +CantidadEnUnidadDeLaMateriaPrima() decimal
        +Costo() decimal
    }
    class Proveedor {
        +string RazonSocial
        +string Cuit
    }
    class Compra {
        +DateTime Fecha
        +decimal MontoFactura
    }
    class DetalleCompra {
        +decimal Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }
    class Cliente {
        +string Nombre
        +string Dni
    }
    class Venta {
        +DateTime Fecha
        +decimal Total
    }
    class DetalleVenta {
        +decimal Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }
    class TipoMovimiento {
        <<enumeration>>
        Compra
        Venta
        Ajuste
    }
    class Movimiento {
        +DateTime Fecha
        +TipoMovimiento Accion
        +decimal CantidadAnterior
        +decimal CantidadActual
        +string Motivo
    }
    class IRepositorioMovimientos {
        <<interface>>
        +Registrar(Movimiento)
        +ObtenerTodos() List~Movimiento~
    }

    Sucursal "1" *-- "0..*" Stock
    Stock "0..*" --> "1" MateriaPrima
    MateriaPrima "0..*" --> "1" Categoria
    MateriaPrima <|-- ProductoReventa
    IVendible <|.. ProductoReventa
    IVendible <|.. Plato
    Plato "1" *-- "1..*" ItemReceta : BOM
    ItemReceta "0..*" --> "1" MateriaPrima
    ItemReceta ..> ConversorUnidades
    Compra "0..*" --> "1" Proveedor
    Compra "1" *-- "1..*" DetalleCompra
    DetalleCompra "0..*" --> "1" MateriaPrima
    Sucursal ..> Compra : registra
    Venta "0..*" --> "1" Cliente
    Venta "1" *-- "1..*" DetalleVenta
    DetalleVenta "0..*" --> "1" IVendible
    Sucursal ..> Venta : registra
    Sucursal --> IRepositorioMovimientos : registra movimientos
    IRepositorioMovimientos o-- "0..*" Movimiento
    Movimiento --> "1" MateriaPrima
    Movimiento --> "1" Sucursal
```

## Decisiones de diseño (escribilas al lado del diagrama: suman puntos)

1. **`ProductoReventa` hereda de `MateriaPrima`** porque se compra, tiene stock y tiene U.M. igual que una MP; e **implementa `IVendible`** porque además se vende tal cual. Así `DetalleCompra` acepta MP y productos de reventa (punto 4) sin duplicar código.
2. **`IVendible.ObtenerConsumo(cantidad)` es polimorfismo**: el `Plato` devuelve su receta multiplicada por la cantidad (convertida a la U.M. de cada MP) y el `ProductoReventa` se devuelve a sí mismo. `Sucursal.RegistrarVenta` descuenta sin preguntar *qué* es cada ítem.
3. **`ItemReceta` tiene su propia U.M.** (la BOM está en gramos y la MP en kg) y convierte con `ConversorUnidades`. Por eso 150 g de lomo a $10.000/kg cuestan $1.500, y 10 kg quedan en 9,85 kg.
4. **`Stock` es una clase intermedia** entre `Sucursal` y `MateriaPrima`: el mismo lomo tiene 10 kg en la sucursal X y 4 kg en la Y.
5. **Revalorización:** al registrar una compra, `MateriaPrima.Revalorizar(precio)` actualiza el precio unitario con el **último precio de compra**, y el costo de los platos se recalcula solo. (Otra interpretación válida: el **precio promedio ponderado**; si elegís esa, aclaralo.)
6. **`DetalleVenta` guarda el `PrecioUnitario`** al momento de la venta, para que un cambio de precio posterior no modifique las ventas pasadas.
7. **Movimientos:** cada cambio de stock (compra, venta o ajuste) crea un `Movimiento` con la cantidad anterior y la actual, y se guarda en `IRepositorioMovimientos` (el "repositorio aparte", patrón Repository).
8. La venta **valida todo el stock antes de descontar** (o se descuenta todo, o nada).
9. **Fuera de alcance:** traspaso entre sucursales e impuestos.

## Trazabilidad: punto del enunciado → dónde se resuelve

| Punto | Clases o métodos |
|---|---|
| 1. Stock por sucursal | `Sucursal *-- Stock --> MateriaPrima` |
| 1. Atributos de la MP | `MateriaPrima` (nombre, categoría, U.M., punto de pedido, precio unitario) |
| 1. Compra con proveedor, fecha, monto y detalle | `Compra`, `Proveedor`, `DetalleCompra` |
| 1. Revaloriza | `MateriaPrima.Revalorizar()` llamado desde `Sucursal.RegistrarCompra()` |
| 2. Cliente (nombre, DNI) | `Cliente` |
| 2. Platos + ítems individuales | `DetalleVenta --> IVendible` (Plato o ProductoReventa) |
| 2. Descontar stock | `Sucursal.RegistrarVenta()` + `IVendible.ObtenerConsumo()` |
| 3. BOM con cantidad y U.M. | `Plato *-- ItemReceta` |
| 3. Costo y precio sugerido ×1,7 | `Plato.PrecioCostoTotal()`, `PrecioVentaSugerido()` |
| 3. Conversión de unidades | `ConversorUnidades.Convertir()` |
| 4. Reventa en compras y ventas | `ProductoReventa : MateriaPrima, IVendible` |
| 5. Movimientos en un repositorio aparte | `Movimiento`, `TipoMovimiento`, `IRepositorioMovimientos` |
| 6. Traspaso | No modelado |

## El código que demuestra que el diagrama funciona

[soluciones/04-Restaurante-BOM](../../soluciones/04-Restaurante-BOM): 9 tests, entre ellos `PrecioCostoTotal_Milanesa_SumaConConversion` (= $2.030), `PrecioVentaSugerido_EsCostoPor1Coma7` (= $3.451) y `RegistrarVenta_UnaMilanesa_LomoQuedaEn9Coma85`.

</details>

## Variantes para practicar (sin solución: comparalas con un compañero)

1. Agregá **descuentos** por día de la semana a las ventas (pista: Strategy).
2. Agregá una **alerta** cuando una MP baja de su punto de pedido (pista: Observer, donde el `Stock` es el sujeto).
3. Agregá **combos** (un combo contiene platos y productos, y un combo puede contener otro combo; pista: Composite sobre `IVendible`).
4. Pasá el diagrama a **tablas** (ver [06-bases-de-datos.md §4](../teoria/06-bases-de-datos.md#4-tablas-del-tema-1-restaurantes-ejercicio)).
