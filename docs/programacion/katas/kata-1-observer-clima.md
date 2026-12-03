# Kata 1 · Rehacer el 1er parcial: Observer del clima en capas

**Objetivo:** que te den los 100 puntos en lo que te corrigieron: **.NET Framework, BLL completa, patrón completo y casos de prueba.**
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 60 min → 3.ª vez 45 min.
**Reglas:** sin IA, sin mirar la solución. Sí podés mirar las [fichas de patrones](../../teoria/03-patrones-de-diseno.md) **solo en la 1.ª vuelta**.

## Enunciado

Un servicio meteorológico publica el clima de distintas **ciudades**. Los **usuarios** se suscriben a las ciudades que les interesan y, cada vez que cambia el clima de una ciudad (descripción y temperatura), todos sus suscriptos reciben la notificación.

- Agregar ciudades (sin repetir).
- Suscribir y desuscribir un usuario a una ciudad (no se puede suscribir dos veces).
- Actualizar el clima de una ciudad (temperatura entre -90 y 60 °C) y notificar a sus suscriptos.
- Aplicar el patrón **Observer**. Arquitectura en **capas**. Persistencia **en memoria**. **Casos de prueba**.

## Hitos (marcá cada uno)

- [ ] **H1 (5 min)**: solución con UI (Consola .NET Framework), Domain, DAL y BLL; referencias correctas; compila.
- [ ] **H2**: Domain: `IObserver` (con `Actualizar(Ciudad, Clima)`), `Ciudad`, `Clima` y `Usuario : IObserver`. El usuario muestra la notificación por consola.
- [ ] **H3**: DAL: `MemoryRepository` static con la lista de ciudades y un `Dictionary<Ciudad, List<Usuario>>` para las suscripciones. Controla los duplicados.
- [ ] **H4**: BLL: `ClimaService` static (el **sujeto**: `ActualizarClima` valida la temperatura y llama a `Notificar`) y `SuscripcionService` static (`Suscribir` y `Desuscribir`).
- [ ] **H5**: `Program` armado como **casos de prueba** numerados ([cómo](../02-casos-de-prueba-demo.md)): 2 ciudades, 2 usuarios, suscripción a varias ciudades, desuscripción y **un caso por cada error** (ciudad repetida, suscripción repetida, temperatura fuera de rango).

## Pistas (abrí de a una, solo si te trabás más de 10 minutos)

<details><summary>Pista 1: ¿quién es el sujeto?</summary>

El servicio de la BLL que cambia el clima: `ClimaService.ActualizarClima(ciudad, clima)`. Guarda el clima en la ciudad y después recorre los suscriptos de esa ciudad (los pide a la DAL) llamando a `Actualizar` de cada uno. Es como lo resolvió el profesor.
</details>

<details><summary>Pista 2: ¿cómo guardo quién está suscripto a qué ciudad?</summary>

Con un diccionario: `Dictionary<Ciudad, List<Usuario>>`. Al agregar una ciudad, `suscripciones.Add(ciudad, new List<Usuario>())`. Para suscribir: `suscripciones[ciudad].Add(usuario)`. Ver [el repositorio en memoria](../04-repositorio-memoria-y-sql.md#para-relaciones-un-dictionary).
</details>

<details><summary>Pista 3: ¿cómo evito la suscripción repetida?</summary>

Antes del `Add`, un `foreach` sobre `suscripciones[ciudad]`: si algún usuario tiene el mismo `Id`, `throw new Exception("... ya está suscripto")`.
</details>

## Autocorrección (cada ❌ te costaría puntos)

| Criterio | ✅/❌ |
|---|---|
| Todos los `.csproj` son .NET Framework | |
| La UI **no** tiene `using DAL;` ni referencia a DAL | |
| Existe `IObserver` y `Usuario` la implementa | |
| Hay un sujeto (`ClimaService`) que recorre a los suscriptos y les llama `Actualizar` | |
| Las suscripciones pasan por la BLL y se guardan en la DAL | |
| No se puede suscribir dos veces ni agregar una ciudad repetida | |
| La demo tiene un caso por cada punto y por cada error, y cada uno da lo que dice "esperado" | |
| No hay `Class1.cs` ni comentarios de otro ejercicio (como "Crear revistas") | |

Comparalo con la solución: [soluciones/01-Observer-Clima](../../../soluciones/01-Observer-Clima). **No copies:** anotá las diferencias y volvé a hacerlo en 2 días.
