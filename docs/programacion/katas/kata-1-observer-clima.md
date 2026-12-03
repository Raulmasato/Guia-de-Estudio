# Kata 1 · Rehacer el 1er parcial: Observer del clima en capas

**Objetivo:** que te den los 100 puntos en lo que te corrigieron: **.NET Framework, BLL completa, patrón completo y casos de prueba.**
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 90 min → 3.ª vez 60 min.
**Reglas:** sin IA, sin mirar la solución. Sí podés mirar las [fichas de patrones](../../teoria/03-patrones-de-diseno.md) **solo en la 1.ª vuelta**.

## Enunciado

Un servicio meteorológico publica el clima de distintas **ciudades**. Los **usuarios** se suscriben a las ciudades que les interesan y, cada vez que se reporta un clima nuevo de una ciudad (descripción y temperatura), todos sus suscriptos reciben la notificación.

- Registrar ciudades y usuarios (nombre obligatorio y sin duplicados).
- Suscribir y desuscribir un usuario a una ciudad (no se puede suscribir dos veces ni desuscribir si no estaba).
- Reportar el clima de una ciudad (temperatura entre -90 y 60 °C). La ciudad recuerda su clima actual.
- Consultar las notificaciones recibidas por un usuario.
- Aplicar el patrón **Observer**. Arquitectura en **capas**. Persistencia **en memoria**. **Casos de prueba**.

## Hitos (marcá cada uno)

- [ ] **H1 (5 min)**: solución con UI (Consola .NET Framework), Domain, DAL y BLL; referencias correctas; compila.
- [ ] **H2**: en Domain: `IObservador`, `Ciudad`, `Usuario : IObservador` y la clase con los datos del clima. (Una interfaz `ISujeto` es opcional: el profesor hace que el sujeto sea un servicio de la BLL.)
- [ ] **H3**: en `Program`, un primer caso rápido sin BLL: una ciudad, dos usuarios suscriptos, `CambiarCondicion` → los dos reciben la notificación. Probá el patrón **antes** de hacer la BLL (después lo borrás).
- [ ] **H4**: en DAL: `IRepositorio<T>` + implementación en memoria (sin reflection) + Singleton con los datos.
- [ ] **H5**: `CiudadBLL` y `UsuarioBLL` con **todas** las validaciones del enunciado.
- [ ] **H6**: `Program` armado como **casos de prueba** numerados ([cómo](../02-casos-de-prueba-demo.md)): 2 ciudades, 2 usuarios, suscripción múltiple, desuscripción, el estado guardado en la ciudad y **un caso por cada validación**.

## Pistas (abrí de a una, solo si te trabás más de 10 minutos)

<details><summary>Pista 1: ¿qué tiene que tener la interfaz del sujeto?</summary>

Tres métodos: `Suscribir(IObservador)`, `Desuscribir(IObservador)` y `Notificar()`. `Notificar` no recibe parámetros: usa el **estado** que tiene la ciudad.
</details>

<details><summary>Pista 2: ¿dónde se escribe en pantalla?</summary>

En ningún lugar de Domain. `Usuario.Actualizar(c)` agrega `c` a una `List<CondicionMeteorologica>`. La UI la recorre y la imprime.
</details>

<details><summary>Pista 3: las dos BLL no ven las mismas ciudades</summary>

Si cada BLL hace `new RepositorioMemoria<Ciudad>()`, cada una tiene su propia lista. Hacé un Singleton `BaseDeDatosMemoria` en la DAL con una propiedad `Ciudades` y otra `Usuarios`, y que el constructor por defecto de la BLL use `BaseDeDatosMemoria.Instancia.Ciudades`. `UsuarioBLL` recibe una `CiudadBLL` para buscar ciudades.
</details>

<details><summary>Pista 4: ¿cómo busco por nombre en un repositorio genérico sin reflection?</summary>

`public interface IEntidadConNombre { string Nombre { get; } }` y `class RepositorioMemoria<T> : IRepositorio<T> where T : IEntidadConNombre`. Así `e.Nombre` compila.
</details>

## Autocorrección (cada ❌ te costaría puntos)

| Criterio | ✅/❌ |
|---|---|
| Todos los `.csproj` son .NET Framework | |
| La UI **no** tiene `using DAL;` ni referencia a DAL | |
| Existe `IObservador` y hay un sujeto (la ciudad o un servicio de la BLL) que recorre a sus suscriptos y les llama `Actualizar` | |
| `Ciudad` tiene `CondicionActual` y `CambiarCondicion` llama a `Notificar` | |
| Las suscripciones pasan por la BLL y se guardan en la DAL | |
| Cada validación del enunciado lanza `ReglaDeNegocioException` desde la BLL | |
| La demo tiene casos del patrón **y** de cada regla de la BLL, y cada uno da lo que dice "Esperado" | |
| No hay `Class1.cs`, ni `using` sin usar, ni comentarios de otro ejercicio | |

Comparalo con la solución: [soluciones/01-Observer-Clima](../../../soluciones/01-Observer-Clima). **No copies:** anotá las diferencias y volvé a hacerlo en 2 días.
