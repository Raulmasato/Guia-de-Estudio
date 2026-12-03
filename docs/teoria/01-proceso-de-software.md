# Teoría 1 · Procesos y productos para la creación de software

> Objetivo del parcial: *"Comprender las pautas del proceso para la creación de software desde la perspectiva de la Ing. SW."*
> Bibliografía clásica: Sommerville, *Ingeniería de Software*; Pressman, *Ingeniería del Software: un enfoque práctico*.

## 1. Ingeniería de software

**Definición:** disciplina de la ingeniería que abarca **todos los aspectos de la producción de software**, desde la especificación inicial hasta el mantenimiento, aplicando un enfoque **sistemático, disciplinado y cuantificable** (IEEE).

¿Por qué existe? Por la **crisis del software**: proyectos que se pasaban de tiempo y de costo, no cumplían los requisitos y eran imposibles de mantener. Programar no alcanza: hay que **gestionar, especificar, diseñar, probar y mantener**.

Tres capas (Pressman): **calidad** (la base) → **proceso** → **métodos** → **herramientas**.

## 2. Producto vs. proceso

| | Producto | Proceso |
|---|---|---|
| ¿Qué es? | El software **y su documentación** (código, manuales, modelos, datos de configuración) | El **conjunto de actividades** que lleva a producir el software |
| Ejemplos | Ejecutable, diagrama de clases, manual de usuario, casos de prueba | Especificar, diseñar, programar, probar, desplegar |
| Pregunta | ¿**Qué** entregamos? | ¿**Cómo** lo hacemos? |

**Tipos de producto:** *genéricos* (se venden a cualquiera: Word) y *personalizados / a medida* (para un cliente: el sistema de un restaurante).

**Atributos de un buen producto (Sommerville):**
- **Mantenibilidad**: puede evolucionar ante cambios. (Es lo que buscan las capas y los patrones.)
- **Confiabilidad y seguridad**: no causa daños ni falla seguido; resiste ataques.
- **Eficiencia**: no malgasta recursos (memoria, CPU, tiempo de respuesta).
- **Aceptabilidad / usabilidad**: los usuarios lo entienden y lo usan.

## 3. Actividades fundamentales de todo proceso

1. **Especificación**: qué tiene que hacer el sistema y con qué restricciones (requerimientos).
2. **Diseño e implementación**: arquitectura, modelado (UML) y programación.
3. **Validación**: verificar que hace lo que el cliente quiere (pruebas, revisiones).
4. **Evolución**: mantenimiento y cambios.

Además, **actividades de soporte (paraguas)**: gestión del proyecto, **gestión de riesgos**, gestión de configuración (versionado, Git), aseguramiento de la calidad, métricas.

## 4. Requerimientos

- **Funcionales (RF):** lo que el sistema **hace**. *"El sistema debe descontar el stock de materias primas al registrar una venta."*
- **No funcionales (RNF):** **cómo** lo hace o con qué restricciones: rendimiento, seguridad, usabilidad, portabilidad, tecnología. *"Debe desarrollarse en .NET Framework."* *"El login no debe tardar más de 2 s."* *"Las contraseñas se guardan con hash."*
- **De dominio:** salen del negocio. *"Precio sugerido = costo × 1,7."*

Ingeniería de requerimientos: **obtención** (entrevistas, cuestionarios, observación, prototipos) → **análisis** → **especificación** (documento, casos de uso, historias de usuario) → **validación**.

## 5. Modelos de proceso (ciclos de vida)

| Modelo | Idea | Ventaja | Desventaja | Cuándo |
|---|---|---|---|---|
| **Cascada** | Fases secuenciales: requisitos → diseño → código → pruebas → mantenimiento | Simple, muy documentado, fácil de controlar | Rígido: un error en requisitos se descubre al final | Requisitos estables y claros |
| **Incremental** | Se entrega el sistema por partes funcionales | Valor temprano; el cliente opina pronto | La arquitectura puede degradarse | Requisitos que se van conociendo |
| **Prototipos** | Versión rápida para validar requisitos y se descarta o evoluciona | Aclara lo que el cliente quiere | El cliente cree que el prototipo es el producto | Requisitos difusos |
| **Espiral (Boehm)** | Ciclos: planificar → **análisis de riesgos** → construir → evaluar | **Centrado en el riesgo** | Complejo, requiere experiencia en riesgos | Proyectos grandes y riesgosos |
| **RUP / Proceso Unificado** | Iterativo e incremental, dirigido por casos de uso y centrado en la arquitectura. Fases: Inicio, Elaboración, Construcción, Transición | Usa UML, ordenado | Pesado para equipos chicos | Proyectos medianos y grandes |
| **Ágiles (Scrum, XP)** | Iteraciones cortas, entregas frecuentes, cambio bienvenido | Flexible, feedback constante | Poca documentación; depende del equipo | Requisitos cambiantes, equipos chicos |

**Manifiesto ágil (2001):** individuos e interacciones > procesos y herramientas; software funcionando > documentación exhaustiva; colaboración con el cliente > negociación contractual; responder al cambio > seguir un plan.

**Scrum en 30 segundos:** roles *Product Owner*, *Scrum Master*, *Developers*; artefactos *Product Backlog*, *Sprint Backlog*, *Incremento*; eventos *Sprint* (1 a 4 semanas), *Planning*, *Daily*, *Review*, *Retrospectiva*.

**XP:** programación de a pares, **TDD** (test primero), integración continua, refactorización, diseño simple.

## 6. Verificación, validación y pruebas

- **Verificación:** *¿construimos el producto correctamente?* (cumple la especificación).
- **Validación:** *¿construimos el producto correcto?* (es lo que el cliente necesita).

**Niveles de prueba:**
1. **Unitarias**: una clase o método aislado (se automatizan con frameworks como MSTest o NUnit).
2. **Integración**: varias piezas juntas (BLL + DAL).
3. **Sistema**: todo el sistema contra los requisitos.
4. **Aceptación**: el cliente valida (alfa y beta).

**Técnicas:** *caja negra* (probar entradas y salidas sin mirar el código: particiones de equivalencia, valores límite) y *caja blanca* (mirando el código: cubrir caminos y condiciones). **Regresión:** volver a correr las pruebas después de un cambio.

> Ejemplo de valores límite: temperatura válida de -90 a 60 → probar -91, -90, 60 y 61.

## 7. Mantenimiento

- **Correctivo**: arreglar errores.
- **Adaptativo**: adaptar a un entorno nuevo (otro sistema operativo, nueva ley).
- **Perfectivo**: mejorar o agregar funciones.
- **Preventivo**: refactorizar para facilitar cambios futuros.

> La mayor parte del costo de un sistema está en el mantenimiento. Por eso importan las capas y los patrones: **bajo acoplamiento y alta cohesión** hacen más barato cambiar.

---

### Autoevaluación (respondé sin mirar, después corregí)
1. Diferencia entre producto y proceso, con un ejemplo de cada uno.
2. Nombrá las 4 actividades fundamentales del proceso.
3. ¿Qué modelo de proceso pone el análisis de riesgos en el centro?
4. Diferencia entre verificación y validación.
5. Dos RF y dos RNF del sistema de restaurantes del Tema 1.
