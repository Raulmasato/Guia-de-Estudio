# Soluciones de referencia

> ⚠️ **Usalas para corregirte, no para copiar.** Primero hacé la kata correspondiente, después comparalas.

Todas son **.NET Framework 4.8 con C# 7.3** y en capas (**Domain**, DAL, BLL, UI). Se verificó que compilan. No tienen proyecto de tests: cada una se prueba **ejecutándola**, porque su UI es una **demo de casos de prueba** numerados (cada caso muestra lo esperado y lo que pasó), pensada para mostrarla funcionando delante de los profesores. Ver [docs/programacion/02-casos-de-prueba-demo.md](../docs/programacion/02-casos-de-prueba-demo.md).

| Carpeta | Proyectos | Qué muestra |
|---|---|---|
| `01-Observer-Clima` | UI (consola), Domain, DAL, BLL | El 1er parcial corregido: Observer completo, BLL con reglas, Singleton de datos en memoria. Demo de 9 casos |
| `02-Logger-Decorator-Factory-Adapter` | UI (consola), Domain, DAL, BLL | El 2do parcial corregido: los destinos son adapters, los decoradores se apilan y la factory arma todo. Demo de 6 casos |
| `03-Login-Permisos-Composite` | UI (**WinForms**), Domain, DAL, BLL | El ejercicio de la foto, **con el estilo de los ejemplos de clase** (servicios y repositorio `static`): menú generado recursivamente según el perfil; usuarios `admin/123` (1 perfil) y `vendedor/123` (2 perfiles) |
| `04-Restaurante-BOM` | UI (consola), Domain | El código del diagrama del Tema 1 (BOM, conversión de unidades, stock por sucursal, movimientos). Demo de 9 casos |

## Cómo abrirlas
Doble clic en el `.sln` → Visual Studio 2019/2022 (con *Desarrollo de escritorio de .NET*) → **F5**. La UI ya está como proyecto de inicio.

## Sobre el formato de los `.csproj`
Están en formato **SDK** con `<TargetFramework>net48</TargetFramework>` (que es **.NET Framework 4.8**, no .NET 8) para poder compilarlas en cualquier máquina. Cuando crees los proyectos en Visual Studio con las plantillas *"(.NET Framework)"*, el `.csproj` va a tener el formato clásico (`<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`), pero **el código `.cs` es exactamente el mismo**. Cada `.csproj` fija `<LangVersion>7.3</LangVersion>`: si usás algo que no existe en .NET Framework, no compila.

## Mapa de patrones → archivos
| Patrón | Archivo |
|---|---|
| Observer | `01-Observer-Clima/Domain/Observer.cs`, `Ciudad.cs`, `Usuario.cs` |
| Singleton | `01-Observer-Clima/DAL/Repositorios.cs` (`BaseDeDatosMemoria`) |
| Repository | `01-.../DAL/Repositorios.cs`, `03-.../DAL/UsuarioRepository.cs`, `04-.../Domain/Operaciones.cs` |
| Adapter | `02-.../DAL/Adaptadores.cs` (+ adaptees en `DAL/Externos/`) |
| Decorator | `02-.../BLL/Decoradores.cs` |
| Factory | `02-.../BLL/LoggerFactory.cs` |
| Composite | `03-.../Domain/Componente.cs`, `Patente.cs`, `Familia.cs` + `UI/FormPrincipal.cs` (recorrido recursivo para el menú) |
| Polimorfismo con interfaz | `04-.../Domain/Productos.cs` (`IVendible`) |
