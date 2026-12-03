# Simulacros de parcial

> **Condiciones reales:** teoría en papel (30 min, sin apuntes); práctica en Visual Studio **sin IA y sin internet**, cronometrada. Al terminar, corregite con la grilla y anotá los errores en la tabla del [README](../README.md#registro-de-errores).

---

## Simulacro A

### Teoría (25 puntos cada una, 30 min en total)
1. ¿Cuál es el objetivo de los patrones de diseño creacionales, estructurales y de comportamiento? Dé un ejemplo de cada categoría.
2. ¿Qué es la gestión de riesgos desde la perspectiva de la ingeniería de software? Describa sus etapas.
3. Explique la arquitectura en capas: responsabilidades de cada capa y reglas de dependencia.
4. Diferencie verificación y validación, y describa los niveles de prueba.

### Práctica 1: diagrama (30 min, papel)
**Gimnasio.** Un gimnasio con varias **sedes** ofrece **actividades** (nombre, cupo máximo, profesor). Cada actividad tiene **clases** en día y horario en una sede. Los **socios** (nombre, DNI, fecha de alta) contratan un **plan** (mensual, trimestral o anual, con un precio base). Un socio se **inscribe** a clases sin superar el cupo. Algunas actividades son **combos** que agrupan otras actividades (y un combo puede incluir otro combo); el precio de un combo es la suma de sus actividades con un 15 % de descuento. Al **cancelarse** una clase, se debe **avisar** a todos los inscriptos. El **pago** de la cuota puede hacerse con efectivo, tarjeta (con recargo del 10 %) o transferencia; el cálculo varía según el medio.
→ Realizar el **diagrama de clases del dominio** indicando los patrones utilizados.

<details><summary>Qué se espera (abrir al corregir)</summary>

- **Composite**: `Actividad` (abstracta) ← `ActividadSimple` (hoja) y `Combo` (compuesto; `Precio()` = Σ hijos × 0,85).
- **Observer**: `Clase` (sujeto) notifica a los `Socio`s inscriptos al cancelarse.
- **Strategy**: `IMedioPago.CalcularTotal(monto)` ← `Efectivo`, `Tarjeta` (×1,10), `Transferencia`.
- `Inscripcion` como clase intermedia entre `Socio` y `Clase`, con una regla de cupo en `Clase.Inscribir()`.
- `Plan` como enum o clase con precio base. `Sede *-- Clase`. `Pago` con fecha, monto y medio.
</details>

### Práctica 2: código (90 min)
Implementar en **capas** (.NET Framework) el **pago de cuotas** del gimnasio: `PagoService.Pagar(dni, medio)` calcula el total con **Strategy**, elige la estrategia con una **Factory** a partir de un `enum MedioPago`, registra el pago en un repositorio en memoria y valida que el socio exista y que no haya pagado ya el mes. Todo pago se registra en un log usando el **Decorator** de consola que hiciste en la Kata 2. **Casos de prueba** para cada medio de pago y cada validación.

---

## Simulacro B

### Teoría (25 c/u)
1. Explique el patrón Decorator: intención, participantes y un ejemplo. ¿En qué se diferencia del Adapter?
2. Describa tres modelos de proceso de software, con sus ventajas y desventajas.
3. Defina requerimientos funcionales y no funcionales. Dé dos ejemplos de cada uno para un sistema de turnos médicos.
4. ¿Qué es la POO? Explique sus pilares con un ejemplo en C#.

### Práctica 1: diagrama (30 min)
**Delivery de comidas.** Los **comercios** publican **productos** con precio. Un **pedido** lo hace un **cliente** (nombre, dirección, teléfono) a un comercio y tiene uno o más ítems con cantidad. A cada producto se le pueden agregar **extras** opcionales y combinables (queso +$500, bacon +$800, doble carne +$1500) que modifican el precio y la descripción. El **repartidor** se asigna al pedido; el pedido pasa por los estados *pendiente → en preparación → en camino → entregado*, y el **cliente es notificado** en cada cambio de estado. Los pagos se procesan con **un servicio externo** (`PasarelaXPay.Cobrar(string tarjeta, int centavos)`) que no se puede modificar.

<details><summary>Qué se espera</summary>

**Decorator** (los extras sobre `IProducto`), **Observer** (`Pedido` → `Cliente` al cambiar el estado), **Adapter** (`IProcesadorPago` ← `XPayAdapter`, que contiene `PasarelaXPay` y convierte pesos a centavos), `EstadoPedido` como enum (o el patrón State para sumar puntos), `Pedido *-- ItemPedido`.
</details>

### Práctica 2: código (90 min)
Hacer la **Kata 3 (login + Composite)** completa en 90 minutos, **sin mirar nada**. Corregir con su tabla de autocorrección.

---

## Grilla de autocorrección de la práctica (la del parcial)

| Ítem | 0 | 10 | 20 |
|---|---|---|---|
| **Patrones** | Ausentes o mal aplicados | Presentes pero falta algún participante o no se usan | Todos los participantes, usados y con un caso de la demo que lo muestra |
| **Interfaz** | No funciona | Funciona pero no muestra lo pedido o no maneja los errores | Demuestra todo lo pedido y muestra los errores de negocio |
| **Capas** | Un solo proyecto | Proyectos, pero la BLL está vacía o la UI usa la DAL | Proyectos con las referencias correctas y la BLL con reglas |
| **Persistencia** | No hay | Listas sueltas en la UI o la BLL | Repositorios con interfaz en la DAL |
| **Claridad** | No compila o el código es confuso | Compila, pero con código muerto, nombres malos o sin casos de prueba | Limpio, documentado y con una demo de casos de prueba que da lo esperado |
