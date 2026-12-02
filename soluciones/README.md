# Soluciones de referencia

> ⚠️ **Usalas para corregirte, no para copiar.** Primero hacé la kata correspondiente, después comparalas.

Todas son **.NET Framework 4.8 con C# 7.3** y en capas. Se verificó que compilan. La 01, la 02 y la 04 tienen un proyecto de **tests MSTest** (36 tests, todos pasan). La 03 no tiene proyecto de tests: se prueba con la demo de los 2 usuarios.

| Carpeta | Proyectos | Qué muestra |
|---|---|---|
| `01-Observer-Clima` | UI (consola), BE, DAL, BLL, Tests | El 1er parcial corregido: Observer completo, BLL con reglas, Singleton de datos en memoria |
| `02-Logger-Decorator-Factory-Adapter` | UI (consola), BE, DAL, BLL, Tests | El 2do parcial corregido: los destinos son adapters, los decoradores se apilan y la factory arma todo |
| `03-Login-Permisos-Composite` | UI (**WinForms**), Domain, Servicios, DAL, BLL | El ejercicio de la foto: menú generado recursivamente según el perfil; usuarios `admin/admin123` (1 perfil) y `vendedor/vende123` (2 perfiles) |
| `04-Restaurante-BOM` | Dominio, Tests | El código del diagrama del Tema 1 (BOM, conversión de unidades, stock por sucursal, movimientos) |

## Cómo abrirlas
Doble clic en el `.sln` → Visual Studio 2019/2022 (con *Desarrollo de escritorio de .NET*) → **F5**. Tests: *Prueba → Ejecutar todas las pruebas*.

## Sobre el formato de los `.csproj`
Están en formato **SDK** con `<TargetFramework>net48</TargetFramework>` (que es **.NET Framework 4.8**, no .NET 8) para poder compilarlas y testearlas en cualquier máquina. Cuando crees los proyectos en Visual Studio con las plantillas *"(.NET Framework)"*, el `.csproj` va a tener el formato clásico (`<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`), pero **el código `.cs` es exactamente el mismo**. Cada `.csproj` fija `<LangVersion>7.3</LangVersion>`: si usás algo que no existe en .NET Framework, no compila.

## Mapa de patrones → archivos
| Patrón | Archivo |
|---|---|
| Observer | `01-Observer-Clima/BE/Observer.cs`, `Ciudad.cs`, `Usuario.cs` |
| Singleton | `01-Observer-Clima/DAL/Repositorios.cs` (`BaseDeDatosMemoria`), `03-.../BLL/Sesion.cs` |
| Repository | `01-.../DAL/Repositorios.cs`, `03-.../DAL/Repositorios.cs`, `04-.../Dominio/Operaciones.cs` |
| Adapter | `02-.../DAL/Adaptadores.cs` (+ adaptees en `DAL/Externos/`) |
| Decorator | `02-.../BLL/Decoradores.cs` |
| Factory | `02-.../BLL/LoggerFactory.cs` |
| Composite | `03-.../Domain/Permisos.cs` + `UI/FormPrincipal.cs` (recorrido recursivo para el menú) |
| Polimorfismo con interfaz | `04-.../Dominio/Productos.cs` (`IVendible`) |
