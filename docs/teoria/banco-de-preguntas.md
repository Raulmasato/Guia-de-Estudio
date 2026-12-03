# Banco de preguntas de teoría (con respuesta guía)

> **Cómo usarlo:** tapá la respuesta, escribí la tuya **a mano** (el examen es en papel), cronometrá 5 minutos por pregunta y después compará. Marcá ❌ las que no supiste y repetilas en 2 días.
> El parcial pide *"redacción clara y precisa"* y cuida la **ortografía**: escribí oraciones completas, con definición + características + ejemplo.

**Estructura que siempre funciona:** 1) Definición en una oración. 2) Para qué sirve u objetivo. 3) Partes, tipos o etapas. 4) Un ejemplo concreto. 5) Una ventaja o relación con otro tema.

---

### P1. ¿Cuál es el objetivo de los patrones de diseño de creación, de estructura y de comportamiento? (25)
Ver la respuesta modelo en [03-patrones-de-diseno.md §2](03-patrones-de-diseno.md#2-las-3-categorías-respuesta-a-la-pregunta-del-parcial).

### P2. ¿Qué es la gestión de riesgos desde la perspectiva de la ingeniería de software? (25)
Ver la respuesta modelo en [02-gestion-de-riesgos.md §5](02-gestion-de-riesgos.md#5-respuesta-modelo-para-el-parcial-escribila-de-memoria-aprox-10-líneas).

### P3. ¿Qué es un proceso de software? Diferencie proceso y producto.
<details><summary>Respuesta guía</summary>

Un proceso de software es el conjunto estructurado de actividades necesarias para desarrollar un sistema de software: especificación, diseño e implementación, validación y evolución, más actividades de soporte como la gestión del proyecto, de riesgos y de configuración. El producto es el resultado: el software y toda su documentación asociada (código, modelos, manuales, casos de prueba). El proceso responde a *cómo* se construye y el producto a *qué* se entrega. Un buen proceso aumenta la probabilidad de obtener un producto de calidad: mantenible, confiable, eficiente y usable.
</details>

### P4. Compare el modelo en cascada con un modelo iterativo/ágil.
<details><summary>Respuesta guía</summary>

La cascada ejecuta las fases en secuencia (requisitos, diseño, implementación, pruebas, mantenimiento) y cada una empieza cuando termina la anterior. Es fácil de planificar y documentar, pero es rígida: los errores de requisitos aparecen tarde y el cliente ve el producto al final. Los modelos iterativos (RUP, incremental) y ágiles (Scrum, XP) construyen el sistema en iteraciones cortas que producen incrementos funcionales; permiten incorporar cambios y obtener feedback temprano, a costa de menos documentación formal y de exigir un cliente involucrado. La cascada conviene con requisitos estables; los iterativos, con requisitos cambiantes o inciertos.
</details>

### P5. ¿Qué es una arquitectura en capas? ¿Qué responsabilidad tiene cada capa?
<details><summary>Respuesta guía</summary>

Es un estilo arquitectónico que organiza el sistema en niveles lógicos, donde cada capa ofrece servicios a la superior y solo depende de la inferior. Típicamente: **UI** (presentación: captura y muestra datos), **BLL** (reglas de negocio, validaciones y casos de uso), **DAL** (persistencia: acceso a la base de datos, archivos o memoria) y **Domain** (también llamada BE o Entidades: las clases del dominio, compartidas por todas). Puede sumarse una capa de **Servicios** transversales (encriptación, logs). Se implementa con un proyecto por capa y referencias en un solo sentido; la UI nunca accede directamente a la DAL. Ventajas: mantenibilidad, reutilización, testeo independiente y trabajo en paralelo. Desventaja: más complejidad. No hay que confundir *layer* (lógico) con *tier* (físico).
</details>

### P6. Explique el patrón Decorator. Participantes y un ejemplo.
<details><summary>Respuesta guía</summary>

Patrón estructural que permite agregar responsabilidades a un objeto de forma dinámica, envolviéndolo en otros objetos que tienen su misma interfaz; es una alternativa flexible a crear subclases para cada combinación. Participantes: **Componente** (interfaz común), **ComponenteConcreto** (objeto base), **Decorador** (clase abstracta que implementa Componente y contiene una referencia a un Componente al que delega) y **DecoradoresConcretos** (agregan comportamiento antes o después de delegar). Ejemplo: un `ILogger` cuyo componente concreto guarda en un archivo, decorado con un `FiltroSeveridadDecorator` que descarta los logs de baja severidad y con un `ConsolaDecorator` que además los muestra en pantalla. Los decoradores se pueden apilar en cualquier orden y combinación.
</details>

### P7. Explique el patrón Adapter. ¿En qué se diferencia del Decorator?
<details><summary>Respuesta guía</summary>

Patrón estructural que convierte la interfaz de una clase existente (**Adaptee**) en la interfaz que espera el cliente (**Target**), para que trabajen juntas clases incompatibles. El **Adapter** implementa el Target, contiene una instancia del Adaptee y traduce las llamadas y los datos. Ejemplo: una librería de archivos que solo escribe líneas de texto, adaptada a `ILogger` para guardar objetos `Log`. Diferencia: el Adapter **cambia** la interfaz para compatibilizar; el Decorator **conserva** la misma interfaz y **agrega** comportamiento.
</details>

### P8. Explique el patrón Composite y dé un ejemplo.
<details><summary>Respuesta guía</summary>

Patrón estructural que compone objetos en estructuras de árbol para representar jerarquías parte-todo, permitiendo que el cliente trate de manera uniforme a los objetos individuales y a sus composiciones. Participantes: **Componente** (clase abstracta con las operaciones comunes), **Hoja** (elemento simple, sin hijos) y **Compuesto** (contiene una colección de Componentes y delega en ellos recursivamente). Ejemplo: permisos de un sistema, donde una *patente* es una funcionalidad simple y una *familia* (o perfil) es un conjunto de patentes y de otras familias; para saber si un usuario puede usar una opción del menú se recorre el árbol recursivamente.
</details>

### P9. Explique el patrón Observer.
<details><summary>Respuesta guía</summary>

Patrón de comportamiento que define una dependencia uno a muchos: cuando el **sujeto** cambia de estado, notifica automáticamente a todos sus **observadores** suscriptos. Participantes: **Sujeto** (interfaz con suscribir, desuscribir y notificar), **SujetoConcreto** (guarda el estado y la lista de observadores), **Observador** (interfaz con actualizar) y **ObservadorConcreto**. Logra bajo acoplamiento: el sujeto solo conoce la interfaz del observador. Ejemplo: una ciudad que, al cambiar su condición meteorológica, notifica a los usuarios suscriptos.
</details>

### P10. ¿Qué es el patrón Singleton? Ventajas y desventajas.
<details><summary>Respuesta guía</summary>

Patrón creacional que garantiza que una clase tenga una sola instancia y provee un punto de acceso global a ella. Se implementa con un constructor privado, un campo estático con la instancia y una propiedad estática de acceso. Ejemplo: la sesión del usuario logueado. Ventajas: control del acceso a un recurso único y ahorro de recursos. Desventajas: es estado global, aumenta el acoplamiento y dificulta las pruebas unitarias (hay que reiniciarlo entre tests).
</details>

### P11. Diferencie Simple Factory, Factory Method y Abstract Factory.
<details><summary>Respuesta guía</summary>

Los tres encapsulan la creación de objetos. **Simple Factory**: una clase con un método que, según un parámetro, instancia y devuelve el producto concreto (no es formalmente GoF). **Factory Method** (GoF): una clase creadora abstracta declara un método de fabricación y cada subclase decide qué producto concreto crear, así que delega la instanciación en las subclases. **Abstract Factory** (GoF): una interfaz para crear *familias* de objetos relacionados sin especificar sus clases concretas (por ejemplo, una fábrica de componentes para SQL Server y otra para Oracle).
</details>

### P12. ¿Qué es la POO? Explique sus pilares.
<details><summary>Respuesta guía</summary>Ver [05-poo-y-uml.md §1](05-poo-y-uml.md#1-los-4-pilares-de-la-poo): abstracción, encapsulamiento, herencia y polimorfismo, con un ejemplo de cada uno.</details>

### P13. Diferencie agregación y composición en UML.
<details><summary>Respuesta guía</summary>

Ambas son relaciones todo-parte. En la **agregación** (rombo vacío) la parte puede existir independientemente del todo y compartirse (una patente puede pertenecer a varias familias). En la **composición** (rombo lleno) la parte depende del todo: se crea y se destruye con él y no se comparte (un detalle de venta no existe sin su venta).
</details>

### P14. ¿Qué es un caso de prueba? ¿Y una prueba unitaria?
<details><summary>Respuesta guía</summary>

Un **caso de prueba** es un conjunto de condiciones de entrada, pasos de ejecución y **resultado esperado** que permite verificar si una funcionalidad cumple su requisito; se considera exitoso si el resultado obtenido coincide con el esperado. Deben cubrir el camino feliz y los casos de error (por ejemplo, las validaciones de negocio) y los valores límite. Una **prueba unitaria** es un caso de prueba automatizado que verifica una unidad mínima de código (un método o una clase) de forma aislada; se estructura en preparar los datos, ejecutar y verificar (Arrange, Act, Assert) y se escribe con frameworks como MSTest o NUnit. En mis prácticos los casos de prueba se ejecutan en una demo: el programa recorre casos numerados, muestra el resultado esperado y el obtenido, y así se presenta funcionando.
</details>

### P15. Requerimientos funcionales y no funcionales: defina y dé ejemplos.
<details><summary>Respuesta guía</summary>Ver [01-proceso-de-software.md §4](01-proceso-de-software.md#4-requerimientos).</details>

### P16. ¿Qué es la ingeniería de software y por qué es necesaria?
<details><summary>Respuesta guía</summary>Ver [01-proceso-de-software.md §1](01-proceso-de-software.md#1-ingeniería-de-software): definición IEEE, crisis del software, capas de Pressman.</details>

### P17. ¿Qué es HTTP y cuáles son sus verbos principales? ¿Qué es una API REST?
<details><summary>Respuesta guía</summary>Ver [04-arquitectura-en-capas.md §6](04-arquitectura-en-capas.md#6-arquitectura-de-base-y-tecnologías-web-resumen).</details>

### P18. ¿Qué es la normalización? ¿Para qué sirve una clave foránea?
<details><summary>Respuesta guía</summary>Ver [06-bases-de-datos.md §1](06-bases-de-datos.md#1-conceptos).</details>
