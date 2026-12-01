# Teoría 2 · Gestión de riesgos

> Pregunta de parcial (vale 25 puntos): **"¿Qué es la gestión de riesgos desde la perspectiva de la ingeniería de software?"**

## 1. Definiciones

- **Riesgo:** evento **incierto** que, **si ocurre**, tiene un efecto **negativo** sobre el proyecto, el producto o el negocio. Tiene dos componentes: **probabilidad** e **impacto**.
- **Gestión de riesgos:** actividad **paraguas** de la gestión de proyectos que consiste en **identificar, analizar, planificar y monitorear** los riesgos para **anticiparse** a los problemas en lugar de reaccionar cuando ya ocurrieron.
- Un **problema** es un riesgo que **ya ocurrió**.

**Exposición al riesgo** (Pressman): `ER = Probabilidad × Costo (impacto)`. Sirve para priorizar.

**Estrategias:**
- **Reactiva** ("bombero"): se actúa cuando el problema aparece. Es la que hay que evitar.
- **Proactiva**: se identifican y tratan los riesgos **antes**. Es la que propone la ingeniería de software.

## 2. Tipos de riesgo (Sommerville)

| Tipo | Afecta a | Ejemplos |
|---|---|---|
| **De proyecto** | Cronograma o recursos | Renuncia un desarrollador clave; cambia la gerencia; el hardware no llega a tiempo |
| **De producto** | Calidad o rendimiento del software | Una herramienta o un componente no funciona como se esperaba; mal rendimiento de la BD |
| **De negocio** | La organización que desarrolla o compra | Un competidor saca un producto antes; cambia una ley; el producto deja de ser rentable |

Pressman agrega: **conocidos**, **predecibles** e **impredecibles**; y genéricos vs. específicos del producto.

Fuentes típicas: requerimientos cambiantes o mal entendidos, estimaciones subestimadas, tecnología nueva, personal sin experiencia, dependencia de terceros.

## 3. El proceso (las 4 etapas)

```mermaid
flowchart LR
    A[1. Identificación] --> B[2. Análisis]
    B --> C[3. Planificación]
    C --> D[4. Monitoreo]
    D -->|nuevos riesgos / cambios| A
```

1. **Identificación**: listar los riesgos posibles (brainstorming, checklists, experiencia de proyectos anteriores).
2. **Análisis**: estimar para cada uno la **probabilidad** (muy baja → muy alta) y el **impacto o efecto** (insignificante, tolerable, serio, catastrófico). Se **priorizan**.
3. **Planificación**: definir una estrategia para cada riesgo importante:
   - **Evitar**: reducir la probabilidad de que ocurra.
   - **Minimizar o mitigar**: reducir el impacto si ocurre.
   - **Plan de contingencia**: qué hacer cuando ocurre.
   - (También: **transferir**, como un seguro o la tercerización, y **aceptar**.)
4. **Monitoreo**: revisar periódicamente si cambiaron la probabilidad o el impacto, y si aparecieron indicadores de que se va a materializar.

En Pressman es **RMMM**: *Risk Mitigation, Monitoring and Management* (mitigación, supervisión y gestión), documentado en un plan.

## 4. Ejemplo: tabla de riesgos (proyecto del restaurante)

| Riesgo | Tipo | Prob. | Impacto | Estrategia |
|---|---|---|---|---|
| El cliente cambia la fórmula del precio sugerido | Producto/requisitos | Alta | Tolerable | **Minimizar**: dejar el margen (1,7) parametrizable, no fijo en el código |
| Se va el único desarrollador que conoce la BD | Proyecto | Media | Serio | **Evitar**: documentar y hacer revisiones de código cruzadas. **Contingencia**: tener a alguien capacitado |
| El equipo no conoce .NET Framework | Proyecto | Media | Serio | **Minimizar**: capacitación y prototipo temprano |
| La BD no rinde con muchas sucursales | Producto | Baja | Serio | **Minimizar**: índices y pruebas de carga tempranas |
| Una ley obliga a facturar con otro formato | Negocio | Baja | Tolerable | **Monitorear** novedades legales; diseñar la facturación desacoplada (Adapter) |

> Observá: **los patrones de diseño son una herramienta de mitigación de riesgos de producto**. Un Adapter mitiga el riesgo de cambiar de proveedor de logs o de BD; las capas mitigan el riesgo de cambiar la UI o la BD.

## 5. Respuesta modelo para el parcial (escribila de memoria, aprox. 10 líneas)

> La gestión de riesgos es una actividad de soporte, transversal a todo el proceso de desarrollo, que busca **anticipar** los eventos inciertos que pueden afectar negativamente al **proyecto** (plazos y recursos), al **producto** (calidad y rendimiento) o al **negocio**. Un riesgo se caracteriza por su **probabilidad** de ocurrencia y su **impacto**; su producto da la exposición al riesgo, que permite priorizarlos. El proceso tiene cuatro etapas: **identificación** de los riesgos posibles; **análisis**, donde se estima la probabilidad y el impacto de cada uno; **planificación**, donde se definen estrategias para **evitarlos**, **minimizarlos** o un **plan de contingencia**; y **monitoreo** continuo durante todo el proyecto, porque los riesgos cambian. La ingeniería de software propone una estrategia **proactiva**, a diferencia de la reactiva, que actúa recién cuando el problema ya ocurrió. Modelos como el **espiral** de Boehm ponen el análisis de riesgos en el centro de cada iteración. Por ejemplo, el riesgo de perder a un desarrollador clave se mitiga documentando y compartiendo el conocimiento.

### Autoevaluación
1. Diferencia entre riesgo y problema.
2. Tres tipos de riesgo con un ejemplo cada uno.
3. Las 4 etapas en orden.
4. ¿Qué es la exposición al riesgo?
5. ¿Cómo ayudan los patrones de diseño a mitigar riesgos?
