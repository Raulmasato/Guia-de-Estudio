# Guía de Estudio · Ingeniería de Software / Trabajo de Campo 1 (UAI)

Guía para preparar **teoría, diagramas y programación** de la materia, armada a partir de **mis dos parciales corregidos**, con el objetivo de **volver a programar bien sin depender de la IA**.

> **Regla de esta guía:** la IA sirvió para armar el material. **Para estudiar, no se usa.** Cada ejercicio se hace primero solo, después se compara con la solución y se repite hasta que salga de memoria y en tiempo.

---

## Por dónde empezar

1. 📌 **[Qué hice mal en los parciales](docs/01-correcciones-de-mis-parciales.md)**: los dos parciales **no compilaban en .NET Framework**. Leelo primero.
2. ⚙️ **[Crear la solución en .NET Framework](docs/programacion/00-setup-net-framework.md)**: las plantillas correctas y lo que no existe en C# 7.3.
3. Después seguí el plan de estudio.

## Contenido

### Teoría
| # | Tema | Pregunta de parcial que cubre |
|---|---|---|
| 1 | [Procesos y productos de software](docs/teoria/01-proceso-de-software.md) | Proceso vs. producto, modelos, requerimientos, pruebas |
| 2 | [Gestión de riesgos](docs/teoria/02-gestion-de-riesgos.md) | *"¿Qué es la gestión de riesgos desde la perspectiva de la Ing. de SW?"* |
| 3 | [Patrones de diseño](docs/teoria/03-patrones-de-diseno.md) | *"¿Cuál es el objetivo de los patrones de creación, estructura y comportamiento?"* + fichas |
| 4 | [Arquitectura en capas y web](docs/teoria/04-arquitectura-en-capas.md) | n-layers, layers vs. tiers, MVC, HTTP/REST |
| 5 | [POO y UML](docs/teoria/05-poo-y-uml.md) | Pilares, interfaces vs. abstractas, relaciones UML |
| 6 | [Bases de datos](docs/teoria/06-bases-de-datos.md) | Modelo relacional, Composite en tablas, ADO.NET |
| ★ | [Banco de preguntas con respuestas guía](docs/teoria/banco-de-preguntas.md) | 18 preguntas tipo parcial |

### Diagramas
- [Método de 7 pasos para el diagrama de clases del dominio](docs/diagramas/01-metodo-diagrama-de-clases.md)
- [Ejercicio resuelto: cadena de restaurantes (Tema 1)](docs/diagramas/02-ejercicio-restaurantes.md)

### Programación
- [Setup .NET Framework y C# 7.3](docs/programacion/00-setup-net-framework.md)
- [Receta para resolver un práctico en capas](docs/programacion/01-receta-n-capas.md)
- [Casos de prueba: la demo en vivo delante de los profesores](docs/programacion/02-casos-de-prueba-demo.md)
- [El repositorio: en memoria y en SQL Server](docs/programacion/04-repositorio-memoria-y-sql.md)
- 🧭 **[Tutorial paso a paso: login + permisos Composite (WinForms)](docs/programacion/03-tutorial-login-composite.md)**: el ejercicio de la foto resuelto y explicado línea por línea
- **Katas** (ejercicios para repetir hasta dominarlos):
  - [Kata 0: cada patrón en 10 minutos](docs/programacion/katas/kata-0-calentamiento.md)
  - [Kata 1: rehacer el 1er parcial (Observer en capas)](docs/programacion/katas/kata-1-observer-clima.md)
  - [Kata 2: rehacer el 2do parcial (Decorator + Factory + Adapter)](docs/programacion/katas/kata-2-logger-decorator-factory-adapter.md)
  - [Kata 3: login + permisos Composite en WinForms](docs/programacion/katas/kata-3-login-composite.md)
- [Simulacros de parcial](docs/simulacros.md)

### Soluciones de referencia (código que compila, con su demo de casos de prueba)
| Solución | Patrones | Demo |
|---|---|---|
| [01-Observer-Clima](soluciones/01-Observer-Clima) | Observer | Consola, 8 casos |
| [02-Logger-Decorator-Factory-Adapter](soluciones/02-Logger-Decorator-Factory-Adapter) | Decorator, Factory, Adapter | Consola, 4 casos |
| [03-Login-Permisos-Composite](soluciones/03-Login-Permisos-Composite) | Composite | WinForms, 2 usuarios |
| [04-Restaurante-BOM](soluciones/04-Restaurante-BOM) | Dominio del Tema 1 (BOM, conversión, stock) | Consola, 6 casos |

Detalles y cómo abrirlas: [soluciones/README.md](soluciones/README.md). **Mis parciales originales** quedan en `1er parcial/` y `2doParcialKingEdwin/`, sin tocar, como registro.

---

## Plan de estudio (14 días, aprox. 2 h por día)

Ajustalo a la fecha del parcial. Cada sesión empieza con **2 patrones de la Kata 0** (20 minutos).

| Día | Teoría (40 min) | Práctica (60 min) |
|---|---|---|
| 1 | Leer las [correcciones](docs/01-correcciones-de-mis-parciales.md) | [Setup](docs/programacion/00-setup-net-framework.md): crear 3 veces una solución en capas desde cero (tiempo < 5 min) |
| 2 | [Patrones §1-2](docs/teoria/03-patrones-de-diseno.md) + escribir la respuesta P1 a mano | Kata 0: Singleton, Factory, Adapter |
| 3 | Fichas Decorator y Composite | Kata 0: Decorator, Composite + [casos de prueba en la demo](docs/programacion/02-casos-de-prueba-demo.md) |
| 4 | [Capas](docs/teoria/04-arquitectura-en-capas.md) + [receta](docs/programacion/01-receta-n-capas.md) | **Kata 1**, 1.ª vuelta (sin límite de tiempo) |
| 5 | [Riesgos](docs/teoria/02-gestion-de-riesgos.md) + escribir la respuesta P2 a mano | **Kata 2**, 1.ª vuelta |
| 6 | [Proceso de software](docs/teoria/01-proceso-de-software.md) | Terminar la Kata 2 y compararla con la solución |
| 7 | [POO y UML](docs/teoria/05-poo-y-uml.md) | [Método de diagramas](docs/diagramas/01-metodo-diagrama-de-clases.md) + **restaurante** en papel (30 min) |
| 8 | Repaso: banco de preguntas P3-P9 | **[Tutorial login + Composite](docs/programacion/03-tutorial-login-composite.md)**, pasos 0-4 |
| 9 | [Bases de datos](docs/teoria/06-bases-de-datos.md) | Tutorial, pasos 5-8 (WinForms) → al día siguiente, Kata 3 sin el tutorial |
| 10 | Banco P10-P18 | **Kata 1**, 2.ª vuelta (90 min) |
| 11 | Repasar los ❌ del registro de errores | **Kata 2**, 2.ª vuelta (90 min) |
| 12 | **Simulacro A**: teoría | Simulacro A: práctica |
| 13 | Repasar los ❌ | **Kata 3**, 2.ª vuelta (2 h) |
| 14 | **Simulacro B** completo | Repasar la checklist anti-errores |

### Técnica: cómo estudiar sin IA y que quede
- **Recuperar, no releer:** cerrá el material y escribí lo que te acordás. Después corregí. Lo que no salió es lo que hay que estudiar.
- **Repetición espaciada:** volvé a hacer cada kata a los 2 días y a la semana.
- **Error = dato:** cuando no compila, leé el mensaje (código `CSxxxx`), hacé doble clic en el error y buscá el código en learn.microsoft.com. Es lo que vas a tener que hacer en el parcial.
- **Explicalo en voz alta:** si podés explicar por qué `ILogger` es el Target del Adapter *y* el Componente del Decorator, lo entendiste.
- **Depurá con F10/F11** en vez de preguntarle a la IA: mirá los valores de las variables en cada paso.

## Registro de errores

Copiá esta tabla y completala después de cada kata o simulacro. Repasala antes del parcial.

| Fecha | Ejercicio | Qué me salió mal | Regla para no repetirlo |
|---|---|---|---|
| | | | |
