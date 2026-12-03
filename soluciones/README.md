# Soluciones de referencia

> ⚠️ **Usalas para corregirte, no para copiar.** Primero hacé la kata correspondiente, después comparalas.

Todas son **.NET Framework 4.8 con C# 7.3**, en 4 capas (**Domain**, DAL, BLL, UI) y con el **estilo de los ejemplos de clase**:
- Domain: clases con `{ get; set; }`.
- BLL: servicios `static` (`XxxService`).
- DAL: repositorios `static` en memoria ([explicación](../docs/programacion/04-repositorio-memoria-y-sql.md)).
- UI: una demo de **casos de prueba** numerados para mostrar funcionando delante de los profesores ([cómo](../docs/programacion/02-casos-de-prueba-demo.md)).

Se verificó que todas compilan y que cada demo da el resultado esperado.

| Carpeta | Patrones | Qué muestra |
|---|---|---|
| `01-Observer-Clima` | Observer | El 1er parcial corregido, como lo resolvió el profesor: `ClimaService` es el sujeto, `MemoryRepository` guarda las suscripciones en un diccionario. Demo de 8 casos |
| `02-Logger-Decorator-Factory-Adapter` | Decorator, Factory, Adapter | El 2do parcial corregido: el archivo es un adapter (no un decorador), los decoradores se apilan y la factory crea el destino. Demo de 4 casos |
| `03-Login-Permisos-Composite` | Composite | El ejercicio de la foto en WinForms: menú generado recursivamente según el perfil; usuarios `admin/123` (1 perfil) y `vendedor/123` (2 perfiles) |
| `04-Restaurante-BOM` | — (dominio del Tema 1) | El código del diagrama del restaurante: BOM, conversión de unidades, stock por sucursal y movimientos. Demo de 6 casos |

## Cómo abrirlas
Doble clic en el `.sln` → Visual Studio 2019/2022 (con *Desarrollo de escritorio de .NET*) → **F5**. La UI ya está como proyecto de inicio.

## Sobre el formato de los `.csproj`
Están en formato **SDK** con `<TargetFramework>net48</TargetFramework>` (que es **.NET Framework 4.8**, no .NET 8) para poder compilarlas en cualquier máquina. Cuando crees los proyectos en Visual Studio con las plantillas *"(.NET Framework)"*, el `.csproj` va a tener el formato clásico (`<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`), pero **el código `.cs` es el mismo**.

## Mapa de patrones → archivos
| Patrón | Archivos |
|---|---|
| Observer | `01-.../Domain/IObserver.cs`, `Domain/Usuario.cs` (observador), `BLL/ClimaService.cs` (sujeto) |
| Adapter | `02-.../DAL/ArchivoDeTexto.cs` (adaptado), `DAL/ArchivoLoggerAdapter.cs` (adaptador) |
| Decorator | `02-.../BLL/LoggerDecorator.cs`, `ConsolaDecorator.cs`, `FiltroSeveridadDecorator.cs` |
| Factory | `02-.../BLL/LoggerFactory.cs` |
| Composite | `03-.../Domain/Componente.cs`, `Patente.cs`, `Familia.cs` + `UI/FormPrincipal.cs` (recursión para el menú) |
| Repositorio en memoria | `01-.../DAL/MemoryRepository.cs`, `03-.../DAL/UsuarioRepository.cs`, `04-.../DAL/MovimientoRepository.cs` |
