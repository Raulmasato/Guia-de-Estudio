# Teoría 4 · Arquitectura en capas (n-layers) y arquitectura de base

> En el 2do parcial te corrigieron *"No aplica separación en capas"* y en el 1ro *"BLL incompleta"*. La consigna de la foto dice: *"IMPORTANTE: Utilizar una arquitectura de n-layers."* Las capas valen **20 puntos de 100**. Este tema hay que dominarlo.

## 1. Arquitectura de software

La **arquitectura** es la **estructura de alto nivel** del sistema: sus componentes principales, sus responsabilidades y cómo se relacionan. Es la primera decisión de diseño y la más cara de cambiar después.

Estilos que hay que conocer:
- **En capas (layers)**: se organiza en niveles; cada uno usa solo el de abajo.
- **Cliente-servidor**: clientes que piden servicios a un servidor (una app de escritorio contra SQL Server; un navegador contra un servidor web).
- **MVC (Modelo-Vista-Controlador)**: separa datos y lógica (Modelo), presentación (Vista) y manejo de la entrada (Controlador). Es el estilo de ASP.NET MVC.
- **Orientada a servicios / microservicios / API REST**: componentes independientes que se comunican por HTTP.

## 2. Layers vs. tiers

| | **Layer (capa lógica)** | **Tier (nivel físico)** |
|---|---|---|
| ¿Qué es? | Separación **lógica** del código por responsabilidad | Separación **física**: en qué máquina o proceso corre cada parte |
| Ejemplo | UI, BLL, DAL como **proyectos distintos** de la misma solución | PC del usuario, servidor de aplicaciones, servidor de BD |
| En el parcial | **Es lo que te piden** ("n-layers") | — |

Podés tener 4 capas corriendo en 1 solo tier (tu app de escritorio con persistencia en memoria).

## 3. Las capas típicas de la UAI

```mermaid
flowchart TB
    UI["UI (Presentación)<br/>Forms / Consola<br/>muestra y captura datos"]
    BLL["BLL (Lógica de negocio)<br/>reglas, validaciones, casos de uso, patrones"]
    DAL["DAL (Acceso a datos)<br/>repositorios: memoria, SQL, archivo"]
    DOM["Domain (Entidades de negocio)<br/>clases del dominio: Usuario, Log, Plato"]
    SRV["Servicios (transversal)<br/>encriptación, logs, sesión, traducciones"]
    UI --> BLL
    BLL --> DAL
    UI --> DOM
    BLL --> DOM
    DAL --> DOM
    UI -.-> SRV
    BLL -.-> SRV
    DAL -.-> SRV
```

| Capa | Responsabilidad | Qué **sí** va | Qué **no** va |
|---|---|---|---|
| **UI** | Interactuar con el usuario | Forms, controles, `MessageBox`, `Console.WriteLine`, `try/catch` que muestra errores | Reglas de negocio, SQL, `new Repositorio()` |
| **BLL** | Reglas del negocio | Servicios (`ClimaService`, `LoginService`): validaciones, cálculos, aplicar patrones, `throw new Exception(...)` | Controles visuales, SQL |
| **DAL** | Persistir y recuperar | Repositorios: en memoria (`List` static) o con SQL Server (ADO.NET) | Validaciones de negocio, UI |
| **Domain** | Representar el dominio | Clases con propiedades y comportamiento propio (`Plato.PrecioCostoTotal()`) | Acceso a datos, consola |
| **Servicios** | Funciones transversales | Encriptador, logger genérico, manejo de idioma | Lógica de un dominio en particular |

> **Nombres:** la capa de entidades también se llama **BE** (*Business Entities*), Entidades o Model según la cátedra o el libro. En esta guía se usa **Domain**.

### Reglas de oro

1. **Una capa = un proyecto** (Biblioteca de clases .NET Framework). En algún ejemplo de clase las capas son carpetas de un mismo proyecto, pero cuando el enunciado pide capas, usá **proyectos**: es lo que te pidieron corregir en el 2do parcial.
2. **Dependencias en un solo sentido, hacia abajo.** Nunca circulares (Visual Studio ni siquiera te deja).
3. **La UI no referencia la DAL.** Si en un Form escribís `UsuarioRepository.BuscarPorNombre(...)`, rompiste las capas: tiene que pasar por un servicio de la BLL.
4. Los **errores de negocio** se lanzan en la BLL (`throw new Exception(...)`) y se **muestran** en la UI (`catch` → `MessageBox.Show` o `Console.WriteLine`).
5. Cada capa **solo hace su trabajo**: alta cohesión, bajo acoplamiento.

### ¿Cómo sabe el profesor que "no aplicaste capas"?

- Hay un solo proyecto, o los proyectos existen pero están vacíos (`Class1.cs`).
- La UI crea entidades y las manipula sin pasar por la BLL.
- La BLL es un "pasamanos": `public void Agregar(X x) { repo.Agregar(x); }` sin ninguna validación.
- La UI referencia la DAL.

## 4. Flujo de un caso de uso (ejemplo: login)

```mermaid
sequenceDiagram
    actor U as Usuario
    participant F as FormLogin (UI)
    participant L as LoginService (BLL)
    participant R as UsuarioRepository (DAL)
    U->>F: escribe usuario y clave, click Ingresar
    F->>L: Login(usuario, clave)
    L->>R: BuscarPorNombre(usuario)
    R-->>L: Usuario (o null)
    L->>L: compara la clave
    alt usuario y clave correctos
        L->>L: UsuarioLogueado = usuario
        L-->>F: (vuelve sin error)
        F->>F: se oculta y abre FormPrincipal
    else incorrectos
        L-->>F: throw Exception("Usuario o contraseña incorrectos")
        F->>F: MessageBox.Show(ex.Message)
    end
```

## 5. Ventajas y desventajas de las capas

**Ventajas:** mantenibilidad (cambiás la BD sin tocar la UI), reutilización (la misma BLL sirve para WinForms y para la web), trabajo en paralelo, testeo de la BLL sin interfaz gráfica, seguridad (la UI no accede directo a los datos).
**Desventajas:** más proyectos y código, algo de overhead de rendimiento, riesgo de "capas pasamanos" sin valor.

## 6. "Arquitectura de base" y tecnologías web (resumen)

- **Aplicación de escritorio**: WinForms (.NET Framework) + capas + BD local o remota.
- **Aplicación web**: el **cliente** (navegador: HTML, CSS, JavaScript) envía **requests HTTP** al **servidor** (ASP.NET MVC / Web API), que aplica la lógica (BLL), accede a datos (DAL → SQL Server) y responde con HTML o **JSON**.
- **HTTP**: protocolo request/response, *sin estado* (por eso existen las cookies y las sesiones). Verbos: **GET** (leer), **POST** (crear), **PUT** (reemplazar), **PATCH** (modificar), **DELETE** (borrar). Códigos: 200 OK, 201 Created, 400 Bad Request, 401 No autenticado, 403 Prohibido, 404 No encontrado, 500 Error del servidor.
- **REST**: estilo de API donde los recursos se identifican por URL (`/api/platos/5`) y se operan con los verbos HTTP.
- En una web en capas, el **Controller** de MVC cumple el rol de la UI: llama a la BLL y devuelve una vista o JSON.

### Análisis y diseño de una aplicación web (pasos)
1. Relevar requisitos (RF y RNF) → casos de uso o historias de usuario.
2. **Modelo de dominio**: diagrama de clases (ver [diagramas](../diagramas/01-metodo-diagrama-de-clases.md)).
3. Elegir la arquitectura (capas + cliente-servidor + MVC).
4. Diseñar la **base de datos** (DER → tablas).
5. Diseñar las **pantallas** (wireframes) y la navegación.
6. Identificar dónde aplican **patrones**.
7. Planificar las **pruebas**.
