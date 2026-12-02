# Programación 0 · Crear la solución en .NET Framework (sin equivocarte de plantilla)

> Corrección del 1er parcial: **"IMPORTANTE: Se utiliza .Net Framework, no Net ni Net Core."**
> Practicá esto hasta que te salga en **menos de 5 minutos** sin mirar.

## 1. Las plantillas correctas (Visual Studio 2019/2022)

En *Crear un proyecto*, escribí **"Framework"** en el buscador. **Todas** tienen que decir *(.NET Framework)* al final:

| Para… | Plantilla en español | En inglés |
|---|---|---|
| BE, DAL, BLL, Servicios | **Biblioteca de clases (.NET Framework)** | Class Library (.NET Framework) |
| UI de consola | **Aplicación de consola (.NET Framework)** | Console App (.NET Framework) |
| UI con formularios | **Aplicación de Windows Forms (.NET Framework)** | Windows Forms App (.NET Framework) |
| Tests | **Proyecto de prueba unitaria (.NET Framework)** | Unit Test Project (.NET Framework) |

❌ **Trampas:** "Aplicación de consola", "Biblioteca de clases" y "Aplicación de Windows Forms" **sin** "(.NET Framework)" son .NET 8/9. Son las que usaste en los dos parciales.

En la pantalla siguiente: **Framework: .NET Framework 4.7.2 o 4.8**.

> Si no aparecen las plantillas: *Visual Studio Installer → Modificar →* tildá **"Desarrollo de escritorio de .NET"** y, en *Componentes individuales*, **".NET Framework 4.8 targeting pack"**.

## 2. Cómo verificar en 10 segundos

- Clic derecho en el proyecto → **Propiedades** → *Aplicación* → **"Plataforma de destino: .NET Framework 4.8"**. ✅
- O abrí el `.csproj` (doble clic):
  - ✅ .NET Framework (estilo clásico): `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`
  - ✅ .NET Framework (estilo SDK, el de las soluciones de esta guía): `<TargetFramework>net48</TargetFramework>`
  - ❌ .NET moderno: `<TargetFramework>net8.0</TargetFramework>`, `<ImplicitUsings>`, `<Nullable>`

## 3. Armar la solución en capas (paso a paso)

1. **Crear** → *Aplicación de consola (.NET Framework)* (o WinForms). Proyecto: `UI`. Solución: `Parcial2KingEdwin`. ✅ Desmarcá *"Colocar la solución y el proyecto en el mismo directorio"*.
2. Clic derecho en la **Solución** → *Agregar → Nuevo proyecto* → *Biblioteca de clases (.NET Framework)*: `BE`. Repetí para `DAL` y `BLL` (y `Servicios` si hace falta).
3. Borrá los `Class1.cs` (un `Class1` vacío es justamente "BLL incompleta").
4. **Referencias** (clic derecho en el proyecto → *Agregar → Referencia… → Proyectos*):

   | Proyecto | Tildar |
   |---|---|
   | DAL | BE (y Servicios) |
   | BLL | BE, DAL (y Servicios) |
   | UI | BE, BLL (y Servicios). **NO DAL** |
   | Tests | BE, DAL, BLL (y Servicios) |

5. Clic derecho en `UI` → **Establecer como proyecto de inicio**.
6. Agregá el proyecto de tests: *Proyecto de prueba unitaria (.NET Framework)* → `Tests`.
7. **Ctrl+Shift+B** (compilar). Tiene que dar *"Compilación: 6 correctos"*.
8. *Prueba → Explorador de pruebas → Ejecutar todas* (Ctrl+R, A).

Si una clase de otro proyecto no se reconoce: (a) falta la referencia, (b) falta el `using BE;` o (c) la clase no es `public` (por defecto las clases son `internal` y **no se ven desde otro proyecto**: en tu 2do parcial todo era `internal`).

## 4. C# 7.3: lo que NO podés escribir en .NET Framework

.NET Framework compila con **C# 7.3**. Lo siguiente **no compila** (y es justo lo que suele sugerir la IA o lo que aprendiste en .NET moderno):

| ❌ No existe en C# 7.3 | ✅ Escribí esto | Versión en que apareció |
|---|---|---|
| `class Log(string mensaje)` (primary constructor) | constructor clásico `public Log(string mensaje) { Mensaje = mensaje; }` | C# 12 |
| `record Log(...)` | `class` con propiedades | C# 9 |
| `namespace BE;` (file-scoped) | `namespace BE { ... }` | C# 10 |
| sin `using` (global/implicit usings) | `using System; using System.Collections.Generic; using System.Linq;` arriba de cada archivo | C# 10 |
| `List<Log> logs = new();` | `List<Log> logs = new List<Log>();` | C# 9 |
| `string? nombre` (nullable de referencia) | `string nombre` | C# 8 |
| `x ??= y;` | `if (x == null) x = y;` | C# 8 |
| `var r = tipo switch { A => ..., _ => ... };` | `switch (tipo) { case A: return ...; default: ... }` | C# 8 |
| `using var cn = new SqlConnection(...);` | `using (SqlConnection cn = new SqlConnection(...)) { ... }` | C# 8 |
| `if (x is not null)` | `if (x != null)` | C# 9 |
| `public string Nombre { get; init; }` | `{ get; private set; }` | C# 9 |
| `lista[^1]`, `lista[1..3]` | `lista[lista.Count - 1]`, `GetRange(1, 2)` | C# 8 |
| `required`, `"""raw strings"""`, `$$""` | — | C# 11 |

✅ **Sí existen y podés usarlos:** `var`, LINQ, lambdas, `$"interpolación {x}"`, `nameof()`, `=>` en miembros (`public int X => 5;`), `out var`, tuplas `(int, string)`, `?.`, `??`, `is Patente p` (pattern matching simple), propiedades automáticas `{ get; private set; }`.

> En las soluciones de esta guía, cada `.csproj` tiene `<LangVersion>7.3</LangVersion>`: si alguien escribe algo de la tabla roja, **no compila**. Podés hacer lo mismo en tus prácticas (en el estilo clásico de proyecto viene así por defecto).

## 5. Atajos útiles de Visual Studio (reemplazan a la IA)

| Atajo | Qué hace |
|---|---|
| `ctor` + Tab Tab | constructor |
| `prop` + Tab Tab | propiedad automática |
| `cw` + Tab Tab | `Console.WriteLine();` |
| `testm` + Tab Tab | método de test (en proyectos MSTest) |
| Ctrl + . | arreglos rápidos: **implementar la interfaz**, agregar el `using`, generar un método |
| F12 / Ctrl + F12 | ir a la definición / a la implementación |
| Ctrl + K, Ctrl + D | formatear el documento |
| F9 / F5 / F10 / F11 | breakpoint / depurar / paso a paso / entrar al método |

**Desactivar la IA para practicar:** *Herramientas → Opciones → IntelliCode* → desactivá las finalizaciones de línea completa. Si tenés GitHub Copilot: *Herramientas → Opciones → GitHub → Copilot* → desactivar (o hacé clic en el ícono de Copilot en la esquina inferior derecha). Usá la documentación oficial (learn.microsoft.com) en su lugar.
