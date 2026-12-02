# Programación 3 · Tutorial paso a paso: login/logout + permisos con Composite (WinForms)

> Es el ejercicio práctico de la foto del parcial. Este tutorial lo resuelve **de punta a punta**, explicando el **por qué** de cada línea.
> **Cómo usarlo:** la primera vez seguilo **escribiendo el código a mano** (no copies y pegues: escribir es lo que hace que se fije). Compilá en cada ✅. La segunda vez hacé la [Kata 3](katas/kata-3-login-composite.md) **sin** este tutorial.
> Solución terminada para comparar: [soluciones/03-Login-Permisos-Composite](../../soluciones/03-Login-Permisos-Composite).

**Tiempo estimado (primera vez):** 2 h. **Meta para el parcial:** 90 min.

## Índice
- [Paso 0. Analizar el enunciado (en papel)](#paso-0-analizar-el-enunciado-en-papel)
- [Paso 1. Crear la solución y los proyectos](#paso-1-crear-la-solución-y-los-proyectos)
- [Paso 2. Domain: el patrón Composite](#paso-2-domain-el-patrón-composite)
- [Paso 3. Domain: Usuario y excepción de negocio](#paso-3-domain-usuario-y-excepción-de-negocio)
- [Paso 4. Servicios: encriptar contraseñas](#paso-4-servicios-encriptar-contraseñas)
- [Paso 5. DAL: repositorio y los 2 usuarios](#paso-5-dal-repositorio-y-los-2-usuarios)
- [Paso 6. BLL: sesión, login y permisos](#paso-6-bll-sesión-login-y-permisos)
- [Paso 7. UI: formulario de login](#paso-7-ui-formulario-de-login)
- [Paso 8. UI: pantalla principal con menú dinámico](#paso-8-ui-pantalla-principal-con-menú-dinámico)
- [Paso 9. UI: Program.cs (dos usuarios en la misma ejecución)](#paso-9-ui-programcs-dos-usuarios-en-la-misma-ejecución)
- [Paso 10. Probar: la demo con los 2 usuarios](#paso-10-probar-la-demo-con-los-2-usuarios)
- [Paso 11. Revisión final contra la grilla](#paso-11-revisión-final-contra-la-grilla)
- [Errores frecuentes y cómo resolverlos](#errores-frecuentes-y-cómo-resolverlos)

---

## Paso 0. Analizar el enunciado (en papel)

**⏱ 10 min.** No abras Visual Studio todavía.

### 0.1 Subrayá las frases clave y traducilas a diseño

| Frase del enunciado | Decisión de diseño |
|---|---|
| "administre el login/logout de usuarios" | `LoginBLL.Login()` y `LoginBLL.Logout()` + una **sesión única** → patrón **Singleton** (`Sesion`) |
| "funcionalidades… opciones de menú y/o botones" | Cada funcionalidad simple tiene un **código** (`"VENTA_ALTA"`) que la UI usa para saber qué abrir |
| "no accesibles… no deberán ser visibles" | El menú se **genera** con lo que el usuario tiene. Lo que no tiene **no se crea** |
| "funcionalidades simples… atómicas" | **Hoja** del Composite → `Patente` |
| "compuesta = conjunto de simples" y "también pueden contener otras compuestas" | **Compuesto** del Composite → `Familia` (recursivo) |
| "perfil… con la misma concepción que en clase" | Un **perfil** es una `Familia` (la concepción de patentes y familias) |
| "su/sus perfil/es" | Un usuario puede tener **varios** permisos asignados → `List<Componente>` |
| "persistir… en una base de datos" + "puede hacerse en memoria" | Repositorio con **interfaz** en la DAL + implementación en memoria (y el script SQL listo por si lo piden) |
| "n-layers" | Proyectos **Domain, Servicios, DAL, BLL, UI** |
| "mostrar en un winform el acceso de dos usuarios diferentes" | Se cargan **2 usuarios** y se prueba en vivo: login → principal → **cerrar sesión** → login con el **otro**. Esa demo es la prueba del programa: no hace falta un proyecto de tests |

### 0.2 Tabla de participantes de los patrones

| Patrón | Participante | Clase |
|---|---|---|
| Composite | Componente | `Componente` (abstracta) |
| Composite | Hoja | `Patente` |
| Composite | Compuesto | `Familia` |
| Composite | Cliente | `Usuario` y `FormPrincipal` (recorren el árbol) |
| Singleton | Singleton | `Sesion` y `BaseDeDatosMemoria` |
| Repository | Interfaz / implementación | `IUsuarioRepositorio` / `UsuarioRepositorioMemoria` |

### 0.3 Diagrama de clases (copialo a mano)

```mermaid
classDiagram
    class Componente {
        <<abstract>>
        +int Id
        +string Nombre
        +Hijos IList~Componente~
        +Agregar(Componente)
        +Quitar(Componente)
        +ObtenerPatentes() List~Patente~
        +Contiene(Componente) bool
    }
    class Patente {
        +string Codigo
    }
    class Familia {
        -List~Componente~ hijos
    }
    class Usuario {
        +string NombreUsuario
        +string PasswordHash
        +AsignarPermiso(Componente)
        +ObtenerPatentes() List~Patente~
        +TienePermiso(string) bool
    }
    class Sesion {
        <<singleton>>
        +Instancia$ Sesion
        +Usuario UsuarioActual
        +bool EstaLogueado
    }
    class LoginBLL {
        +Login(string, string) Usuario
        +Logout()
    }
    class IUsuarioRepositorio {
        <<interface>>
        +BuscarPorNombre(string) Usuario
    }
    Componente <|-- Patente
    Componente <|-- Familia
    Familia o-- "0..*" Componente : hijos
    Usuario o-- "0..*" Componente : permisos
    Sesion --> Usuario : actual
    LoginBLL --> IUsuarioRepositorio
    LoginBLL ..> Sesion
```

### 0.4 Los 2 usuarios y sus permisos (los vas a cargar en el paso 5)

```
USUARIO admin  → 1 perfil              USUARIO vendedor → 2 perfiles

Administrador (perfil)                 Vendedor (perfil)
├── Operaciones                        └── Ventas
│   ├── Ventas                             ├── Alta de venta
│   │   ├── Alta de venta                  └── Consultar ventas
│   │   └── Consultar ventas
│   └── Compras                        Auditor (perfil)
│       ├── Alta de compra             ├── Consultar compras
│       └── Consultar compras          └── Reportes
├── Seguridad
│   ├── Gestión de usuarios
│   └── Gestión de permisos
└── Reportes
```
Con estos 2 usuarios la demo muestra todo lo que pide el enunciado:
- **admin**: una **compuesta dentro de una compuesta dentro de otra** (Administrador → Operaciones → Ventas), es decir, "compuestas que contienen compuestas".
- **vendedor**: **dos perfiles** a la vez ("su/**sus** perfil/es") y un menú mucho más chico (no ve Seguridad ni el Alta de compra).

---

## Paso 1. Crear la solución y los proyectos

**⏱ 5 min.**

1. *Archivo → Nuevo → Proyecto*. Escribí **"Framework"** en el buscador.
2. Elegí **Aplicación de Windows Forms (.NET Framework)**.
   - Nombre del proyecto: `UI`
   - Nombre de la solución: `LoginPermisos`
   - Framework: **.NET Framework 4.8** (o 4.7.2)
3. Clic derecho en la **solución** → *Agregar → Nuevo proyecto* → **Biblioteca de clases (.NET Framework)**. Creá cuatro: `Domain`, `Servicios`, `DAL`, `BLL`.
4. **Borrá** los `Class1.cs` de cada biblioteca (clic derecho → Eliminar).
5. **Referencias:** clic derecho en el proyecto → *Agregar → Referencia… → Proyectos* y tildá:

   | Proyecto | Referencia a |
   |---|---|
   | `Servicios` | (nada) |
   | `Domain` | (nada) |
   | `DAL` | Domain, Servicios |
   | `BLL` | Domain, Servicios, DAL |
   | `UI` | Domain, BLL ← **NO DAL** |

6. Clic derecho en `UI` → **Establecer como proyecto de inicio** (queda en negrita).
7. Verificá un proyecto: clic derecho → *Propiedades* → "Plataforma de destino: **.NET Framework 4.8**".

✅ **Ctrl+Shift+B** → "Compilación: 5 correctos". Si algo falla acá, todavía no escribiste código: es un problema de plantilla o de referencias.

> **¿Por qué Servicios?** El encriptador lo necesitan la DAL (para cargar las claves de prueba) y la BLL (para comparar al loguear). Si lo pusieras en la BLL, la DAL no lo podría usar (la DAL no puede referenciar a la BLL: sería circular). Una capa **transversal** que no depende de nadie resuelve el problema.

---

## Paso 2. Domain: el patrón Composite

**⏱ 20 min.** En `Domain`: clic derecho → *Agregar → Clase* → `Permisos.cs`. Vamos a poner las tres clases del Composite en este archivo (también podés hacer un archivo por clase).

### 2.1 Componente (la clase abstracta)

Es lo **común** a las funcionalidades simples y compuestas. El cliente (el usuario, el menú) **solo conoce esta clase**.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    public abstract class Componente
    {
        protected Componente(int id, string nombre)   // protected: solo lo llaman las hijas
        {
            Id = id;
            Nombre = nombre;
        }

        public int Id { get; private set; }
        public string Nombre { get; private set; }

        public abstract IList<Componente> Hijos { get; }
        public abstract void Agregar(Componente componente);
        public abstract void Quitar(Componente componente);

        /// <summary>Todas las funcionalidades simples que hay "debajo" de este componente.</summary>
        public abstract List<Patente> ObtenerPatentes();

        /// <summary>True si este componente es (o contiene, a cualquier profundidad) al otro.</summary>
        public abstract bool Contiene(Componente otro);

        public override string ToString()
        {
            return Nombre;
        }
    }
```

**Por qué así:**
- `abstract class` y no `interface`: porque tiene **datos y código comunes** (`Id`, `Nombre`, el constructor y `ToString`).
- `Agregar` y `Quitar` están en el componente: es el Composite **transparente** (la versión de GoF). La hoja los implementa lanzando una excepción. Decilo en la documentación: "se utilizó la variante transparente".
- `ObtenerPatentes()` es **la operación del patrón**: la hoja se devuelve a sí misma y el compuesto junta las de sus hijos. Quien la llama no pregunta qué tipo de objeto es.

### 2.2 Patente (la hoja)

Seguí escribiendo **en el mismo archivo**, debajo de `Componente`:

```csharp
    public class Patente : Componente
    {
        public Patente(int id, string nombre, string codigo) : base(id, nombre)
        {
            Codigo = codigo;
        }

        public string Codigo { get; private set; }   // lo usa la UI para saber qué abrir

        public override IList<Componente> Hijos
        {
            get { return new List<Componente>().AsReadOnly(); }   // una hoja no tiene hijos
        }

        public override void Agregar(Componente componente)
        {
            throw new InvalidOperationException("Una patente (funcionalidad simple) no puede contener otros permisos.");
        }

        public override void Quitar(Componente componente)
        {
            throw new InvalidOperationException("Una patente (funcionalidad simple) no tiene hijos.");
        }

        public override List<Patente> ObtenerPatentes()
        {
            return new List<Patente> { this };   // una hoja "se devuelve a sí misma"
        }

        public override bool Contiene(Componente otro)
        {
            return ReferenceEquals(this, otro);
        }
    }
```

> **Truco de Visual Studio:** escribí `public class Patente : Componente`, poné el cursor sobre `Componente`, apretá **Ctrl + .** y elegí **"Implementar clase abstracta"**. VS crea todos los `override` vacíos y vos solo completás el contenido. No es IA: es una herramienta del editor, y en el parcial la podés usar.

### 2.3 Familia (el compuesto)

```csharp
    public class Familia : Componente
    {
        private readonly List<Componente> _hijos = new List<Componente>();

        public Familia(int id, string nombre) : base(id, nombre) { }

        public override IList<Componente> Hijos
        {
            get { return _hijos.AsReadOnly(); }   // de solo lectura: se agrega SOLO con Agregar()
        }

        public override void Agregar(Componente componente)
        {
            if (componente == null)
                throw new ArgumentNullException("componente");

            if (_hijos.Contains(componente))
                throw new InvalidOperationException(componente.Nombre + " ya pertenece a " + Nombre + ".");

            // Evita ciclos: si A contiene a B y metemos A dentro de B, la recursión sería infinita.
            if (componente.Contiene(this))
                throw new InvalidOperationException("No se puede agregar " + componente.Nombre + ": generaría un ciclo.");

            _hijos.Add(componente);
        }

        public override void Quitar(Componente componente)
        {
            _hijos.Remove(componente);
        }

        public override List<Patente> ObtenerPatentes()
        {
            // RECURSIÓN: cada hijo resuelve sus propias patentes, sea hoja o compuesto.
            List<Patente> resultado = new List<Patente>();
            foreach (Componente hijo in _hijos)
            {
                foreach (Patente p in hijo.ObtenerPatentes())
                {
                    if (!resultado.Contains(p)) resultado.Add(p);   // sin repetidos
                }
            }
            return resultado;
        }

        public override bool Contiene(Componente otro)
        {
            if (ReferenceEquals(this, otro)) return true;
            return _hijos.Any(h => h.Contiene(otro));   // busca en todo el subárbol
        }
    }
}
```

**Entendé la recursión con el árbol del paso 0.** `Administrador.ObtenerPatentes()`:
1. Le pide a `Operaciones` → que le pide a `Ventas` → que le pide a `Alta de venta` → devuelve `[Alta de venta]`…
2. Cada nivel **junta** lo de sus hijos y lo devuelve hacia arriba.
3. El resultado final son las 7 patentes. Ningún nivel sabe qué tan profundo es el árbol.

**La validación de ciclos** (suma puntos porque muestra criterio): si `Ventas` está dentro de `Administrador` y alguien hace `ventas.Agregar(administrador)`, `administrador.Contiene(ventas)` da `true` → se rechaza. Sin esa validación, `ObtenerPatentes()` entraría en un bucle infinito (StackOverflowException).

✅ **Compilá** (Ctrl+Shift+B).

---

## Paso 3. Domain: Usuario y excepción de negocio

**⏱ 10 min.** En `Domain` → *Agregar → Clase* → `Usuario.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    public class Usuario
    {
        private readonly List<Componente> _permisos = new List<Componente>();

        public Usuario(int id, string nombreUsuario, string passwordHash)
        {
            Id = id;
            NombreUsuario = nombreUsuario;
            PasswordHash = passwordHash;
        }

        public int Id { get; private set; }
        public string NombreUsuario { get; private set; }
        public string PasswordHash { get; private set; }   // NUNCA la contraseña en texto plano

        /// <summary>Perfiles (familias) y/o patentes sueltas. Puede tener varios ("su/sus perfil/es").</summary>
        public IList<Componente> Permisos
        {
            get { return _permisos.AsReadOnly(); }
        }

        public void AsignarPermiso(Componente permiso)
        {
            if (permiso == null) throw new ArgumentNullException("permiso");
            if (!_permisos.Contains(permiso)) _permisos.Add(permiso);
        }

        public void QuitarPermiso(Componente permiso)
        {
            _permisos.Remove(permiso);
        }

        /// <summary>Todas las patentes de todos sus permisos, sin repetir.</summary>
        public List<Patente> ObtenerPatentes()
        {
            return _permisos.SelectMany(p => p.ObtenerPatentes()).Distinct().ToList();
        }

        public bool TienePermiso(string codigoPatente)
        {
            return ObtenerPatentes().Any(p => p.Codigo == codigoPatente);
        }
    }

    /// <summary>La lanza la BLL cuando se viola una regla; la UI la muestra.</summary>
    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string mensaje) : base(mensaje) { }
    }
}
```

**Por qué `List<Componente>` y no `List<Familia>`:** el usuario puede tener **varios perfiles** (el `vendedor` tiene Vendedor y Auditor) o incluso una patente suelta. Gracias al Composite, el usuario **no necesita saber qué es cada cosa**: llama a `ObtenerPatentes()` sobre cada una.

**`SelectMany` en criollo:** "por cada permiso, dame su lista de patentes y juntá todas en una sola lista". `Distinct()` saca las repetidas (si dos perfiles comparten Ventas). Si no te sale LINQ en el parcial, hacelo con dos `foreach` como en `Familia`.

✅ **Compilá.**

---

## Paso 4. Servicios: encriptar contraseñas

**⏱ 5 min.** En `Servicios` → `Encriptador.cs`:

```csharp
using System.Security.Cryptography;
using System.Text;

namespace Servicios
{
    public static class Encriptador
    {
        public static string Hash(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));   // cada byte → 2 caracteres hexadecimales
                }
                return sb.ToString();              // 64 caracteres
            }
        }
    }
}
```

**Concepto (puede ser pregunta de teoría):** un **hash** es de **una sola vía**: de la clave sale el hash, pero del hash no se puede volver a la clave. Para loguear no se "desencripta": se hashea lo que escribió el usuario y se **comparan los hashes**. Si alguien roba la base de datos, no obtiene las contraseñas.

✅ **Compilá.**

---

## Paso 5. DAL: repositorio y los 2 usuarios

**⏱ 15 min.** En `DAL` → `Repositorios.cs`:

### 6.1 Interfaz e implementación en memoria

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Domain;
using Servicios;

namespace DAL
{
    // La BLL depende de ESTA interfaz. Mañana se hace UsuarioRepositorioSql y la BLL no cambia.
    public interface IUsuarioRepositorio
    {
        void Agregar(Usuario usuario);
        Usuario BuscarPorNombre(string nombreUsuario);
        List<Usuario> ObtenerTodos();
    }

    public class UsuarioRepositorioMemoria : IUsuarioRepositorio
    {
        private readonly List<Usuario> _usuarios = new List<Usuario>();

        public void Agregar(Usuario usuario)
        {
            _usuarios.Add(usuario);
        }

        public Usuario BuscarPorNombre(string nombreUsuario)
        {
            // OrdinalIgnoreCase: "Admin" y "admin" son el mismo usuario
            return _usuarios.FirstOrDefault(u =>
                string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }

        public List<Usuario> ObtenerTodos()
        {
            return new List<Usuario>(_usuarios);   // una copia, para no exponer la lista interna
        }
    }
```

### 6.2 La "base de datos en memoria" (Singleton con datos de prueba)

**Por qué un Singleton:** el `FormLogin` crea un `LoginBLL` y el `FormPrincipal` crea otro. Si cada uno hiciera `new UsuarioRepositorioMemoria()`, tendrían **listas distintas**. Con una única instancia compartida, todos ven los mismos datos, como pasaría con una base real.

```csharp
    public sealed class BaseDeDatosMemoria
    {
        private static readonly BaseDeDatosMemoria _instancia = new BaseDeDatosMemoria();

        public static BaseDeDatosMemoria Instancia
        {
            get { return _instancia; }
        }

        public IUsuarioRepositorio Usuarios { get; private set; }

        private BaseDeDatosMemoria()   // PRIVADO: nadie más puede hacer new
        {
            Usuarios = new UsuarioRepositorioMemoria();
            CargarDatosDePrueba();
        }

        private void CargarDatosDePrueba()
        {
            // --- Funcionalidades simples (hojas) ---
            Patente altaVenta = new Patente(1, "Alta de venta", "VENTA_ALTA");
            Patente consultaVenta = new Patente(2, "Consultar ventas", "VENTA_CONSULTA");
            Patente altaCompra = new Patente(3, "Alta de compra", "COMPRA_ALTA");
            Patente consultaCompra = new Patente(4, "Consultar compras", "COMPRA_CONSULTA");
            Patente gestionUsuarios = new Patente(5, "Gestión de usuarios", "ADMIN_USUARIOS");
            Patente gestionPermisos = new Patente(6, "Gestión de permisos", "ADMIN_PERMISOS");
            Patente reportes = new Patente(7, "Reportes", "REPORTES");

            // --- Funcionalidades compuestas ---
            Familia ventas = new Familia(10, "Ventas");
            ventas.Agregar(altaVenta);
            ventas.Agregar(consultaVenta);

            Familia compras = new Familia(11, "Compras");
            compras.Agregar(altaCompra);
            compras.Agregar(consultaCompra);

            Familia seguridad = new Familia(12, "Seguridad");
            seguridad.Agregar(gestionUsuarios);
            seguridad.Agregar(gestionPermisos);

            Familia operaciones = new Familia(13, "Operaciones");   // compuesta de compuestas
            operaciones.Agregar(ventas);
            operaciones.Agregar(compras);

            // --- Perfiles (también son Familias) ---
            Familia perfilAdmin = new Familia(20, "Administrador");
            perfilAdmin.Agregar(operaciones);
            perfilAdmin.Agregar(seguridad);
            perfilAdmin.Agregar(reportes);

            Familia perfilVendedor = new Familia(21, "Vendedor");
            perfilVendedor.Agregar(ventas);

            Familia perfilAuditor = new Familia(22, "Auditor");
            perfilAuditor.Agregar(consultaCompra);
            perfilAuditor.Agregar(reportes);

            // --- Los 2 usuarios de la demo (con la clave hasheada) ---
            // admin: UN perfil con compuestas anidadas
            Usuario admin = new Usuario(1, "admin", Encriptador.Hash("admin123"));
            admin.AsignarPermiso(perfilAdmin);

            // vendedor: DOS perfiles ("su/sus perfil/es")
            Usuario vendedor = new Usuario(2, "vendedor", Encriptador.Hash("vende123"));
            vendedor.AsignarPermiso(perfilVendedor);
            vendedor.AsignarPermiso(perfilAuditor);

            Usuarios.Agregar(admin);
            Usuarios.Agregar(vendedor);
        }
    }
}
```

> **Si te piden base de datos real:** el script de las tablas `Usuario`, `Permiso`, `Permiso_Permiso` y `Usuario_Permiso`, y un `UsuarioRepositorioSql` con ADO.NET, están en [teoria/06-bases-de-datos.md](../teoria/06-bases-de-datos.md#2-composite-en-una-base-de-datos-usuarios-y-perfiles). Como implementa **la misma interfaz**, solo cambiás qué clase se instancia en `BaseDeDatosMemoria` (o en el constructor de la BLL).

✅ **Compilá.**

---

## Paso 6. BLL: sesión, login y permisos

**⏱ 20 min.**

### 7.1 Sesion (Singleton)

En `BLL` → `Sesion.cs`:

```csharp
using Domain;

namespace BLL
{
    public sealed class Sesion
    {
        private static readonly Sesion _instancia = new Sesion();

        private Sesion() { }

        public static Sesion Instancia
        {
            get { return _instancia; }
        }

        public Usuario UsuarioActual { get; private set; }

        public bool EstaLogueado
        {
            get { return UsuarioActual != null; }
        }

        // internal = solo visible dentro del proyecto BLL.
        // La UI puede LEER la sesión, pero solo LoginBLL puede abrirla o cerrarla.
        internal void Iniciar(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        internal void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}
```

**Las 3 cosas que hacen que sea Singleton** (te las pueden preguntar): ① constructor **privado**, ② campo **estático** con la única instancia, ③ propiedad **estática** `Instancia` para acceder. `sealed` impide heredar (que una hija cree otra instancia).

### 7.2 LoginBLL y PermisoBLL

En `BLL` → `LoginBLL.cs`:

```csharp
using System.Collections.Generic;
using Domain;
using DAL;
using Servicios;

namespace BLL
{
    public class LoginBLL
    {
        private const string MensajeCredencialesInvalidas = "Usuario o contraseña incorrectos.";
        private readonly IUsuarioRepositorio _usuarios;

        // Lo usa la UI: toma la "base" compartida.
        public LoginBLL() : this(BaseDeDatosMemoria.Instancia.Usuarios) { }

        // Permite pasarle otro repositorio (por ejemplo, uno SQL) sin tocar la BLL.
        public LoginBLL(IUsuarioRepositorio usuarios)
        {
            _usuarios = usuarios;
        }

        public Usuario Login(string nombreUsuario, string password)
        {
            // Regla 1: campos obligatorios
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(password))
                throw new ReglaDeNegocioException("Debe ingresar usuario y contraseña.");

            // Regla 2: no puede haber dos sesiones a la vez
            if (Sesion.Instancia.EstaLogueado)
                throw new ReglaDeNegocioException("Ya hay una sesión iniciada. Cierre sesión primero.");

            Usuario usuario = _usuarios.BuscarPorNombre(nombreUsuario.Trim());

            // Regla 3: credenciales válidas (mismo mensaje en los dos casos, por seguridad)
            if (usuario == null || usuario.PasswordHash != Encriptador.Hash(password))
                throw new ReglaDeNegocioException(MensajeCredencialesInvalidas);

            Sesion.Instancia.Iniciar(usuario);
            return usuario;
        }

        public void Logout()
        {
            if (!Sesion.Instancia.EstaLogueado)
                throw new ReglaDeNegocioException("No hay ninguna sesión iniciada.");

            Sesion.Instancia.Cerrar();
        }
    }

    public class PermisoBLL
    {
        /// <summary>El árbol de permisos del usuario logueado (la UI lo recorre para armar el menú).</summary>
        public IList<Componente> ObtenerPermisosDelUsuarioActual()
        {
            if (!Sesion.Instancia.EstaLogueado)
                return new List<Componente>();
            return Sesion.Instancia.UsuarioActual.Permisos;
        }

        public bool TienePermiso(string codigoPatente)
        {
            return Sesion.Instancia.EstaLogueado && Sesion.Instancia.UsuarioActual.TienePermiso(codigoPatente);
        }
    }
}
```

**Lo que convierte esta BLL en "completa"** (en tu 1er parcial la marcaron como incompleta): tiene **reglas** (validaciones), **coordina** DAL + Servicios + Sesión y **lanza excepciones de negocio**. No es un pasamanos.

**¿Por qué el mismo mensaje si el usuario no existe o si la clave está mal?** Si dijeras "el usuario no existe", un atacante podría probar nombres hasta encontrar los que existen. Comentalo en el código: suma en "claridad y documentación".

✅ **Compilá.**

---

## Paso 7. UI: formulario de login

**⏱ 15 min.**

### 9.1 Renombrar Form1
En el Explorador de soluciones, clic derecho en `Form1.cs` → *Cambiar nombre* → `FormLogin.cs`. Cuando VS pregunte *"¿Desea cambiar también todas las referencias?"* → **Sí** (así cambia también el nombre de la clase y `Program.cs`).

### 9.2 Diseñar (arrastrar desde el Cuadro de herramientas, Ctrl+Alt+X)

Seleccionás cada control y le cambiás las propiedades en la ventana **Propiedades** (F4):

| Control | (Name) | Propiedades a cambiar |
|---|---|---|
| Label | `lblUsuario` | Text = `Usuario` |
| TextBox | `txtUsuario` | TabIndex = 0 |
| Label | `lblPassword` | Text = `Contraseña` |
| TextBox | `txtPassword` | **UseSystemPasswordChar = True** (muestra ●●●), TabIndex = 1 |
| Button | `btnIngresar` | Text = `Ingresar`, TabIndex = 2 |
| Label | `lblError` | Text = (vacío), **ForeColor = Firebrick**, AutoSize = False, ancho como el form |
| Label | `lblAyuda` | ForeColor = Gray, Text = `Prueba: admin/admin123 · vendedor/vende123` |
| **El form** | `FormLogin` | Text = `Iniciar sesión`, **AcceptButton = btnIngresar** (Enter = Ingresar), FormBorderStyle = FixedDialog, MaximizeBox = False, StartPosition = CenterScreen |

> **Siempre cambiá el (Name) antes de programar.** `textBox1` y `button1` restan puntos en "claridad del código".

### 9.3 El código
Doble clic en el botón **Ingresar** → VS crea `btnIngresar_Click` y te lleva al código. Completá `FormLogin.cs`:

```csharp
using System;
using System.Windows.Forms;
using Domain;
using BLL;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly LoginBLL _loginBLL = new LoginBLL();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                _loginBLL.Login(txtUsuario.Text, txtPassword.Text);
                DialogResult = DialogResult.OK;   // cierra el form y le avisa a Program que entró
            }
            catch (ReglaDeNegocioException ex)
            {
                lblError.Text = ex.Message;       // la regla la decide la BLL; la UI solo la muestra
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
```

**Fijate cuánto NO hace el formulario:** no valida campos vacíos, no busca usuarios y no compara claves. Todo eso está en la BLL. El form solo **toma los datos, llama y muestra**. Así se ve una UI bien separada.

✅ **Compilá.**

---

## Paso 8. UI: pantalla principal con menú dinámico

**⏱ 25 min.** Es **el corazón del ejercicio**: *"evidenciar la generación del menú acorde a su/sus perfil/es"*.

### 10.1 Crear y diseñar
Clic derecho en `UI` → *Agregar → Formulario (Windows Forms)* → `FormPrincipal.cs`.

| Control | (Name) | Propiedades |
|---|---|---|
| **MenuStrip** | `menuPrincipal` | — |
| Ítem del menú (escribí directamente sobre el MenuStrip donde dice "Escriba aquí") | `sesionToolStripMenuItem` | Text = `Sesión` |
| Subítem debajo de "Sesión" | `cerrarSesionToolStripMenuItem` | Text = `Cerrar sesión` |
| Label | `lblBienvenida` | Text = `Usuario:` |
| **El form** | `FormPrincipal` | Text = `Pantalla principal`, StartPosition = CenterScreen |

> **Importante:** en el diseñador **solo** ponés "Sesión → Cerrar sesión". Las opciones de Ventas, Compras, etc. **no se dibujan**: las crea el código según el usuario. Por eso un vendedor **nunca** tiene la opción de Seguridad, ni siquiera oculta.

**Eventos** (en Propiedades, el botón del **rayo ⚡**):
- Form → evento **Load** → doble clic → crea `FormPrincipal_Load`.
- Form → evento **FormClosed** → doble clic → crea `FormPrincipal_FormClosed`.
- Doble clic en el subítem **Cerrar sesión** → crea `cerrarSesionToolStripMenuItem_Click`.

### 10.2 El código

```csharp
using System;
using System.Windows.Forms;
using Domain;
using BLL;

namespace UI
{
    public partial class FormPrincipal : Form
    {
        private readonly PermisoBLL _permisoBLL = new PermisoBLL();
        private readonly LoginBLL _loginBLL = new LoginBLL();

        public FormPrincipal()
        {
            InitializeComponent();
        }

        /// <summary>Program lo consulta para saber si tiene que volver a mostrar el login.</summary>
        public bool CerroSesion { get; private set; }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Usuario: " + Sesion.Instancia.UsuarioActual.NombreUsuario;
            GenerarMenu();
        }

        // ---------- Generación del menú según el perfil (recorrido del Composite) ----------

        private void GenerarMenu()
        {
            // Solo se agregan los permisos que TIENE el usuario.
            foreach (Componente permiso in _permisoBLL.ObtenerPermisosDelUsuarioActual())
            {
                menuPrincipal.Items.Add(CrearItem(permiso));
            }
        }

        /// <summary>RECURSIVO: una Familia es un submenú; una Patente es una opción que se puede clickear.</summary>
        private ToolStripMenuItem CrearItem(Componente componente)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(componente.Nombre);

            Patente patente = componente as Patente;   // "as": si no es Patente, devuelve null
            if (patente != null)
            {
                // HOJA → opción final
                item.Tag = patente.Codigo;              // guardo el código para saber qué abrir
                item.Click += AbrirFuncionalidad;       // le conecto el evento por código
            }
            else
            {
                // COMPUESTO → submenú con sus hijos (que pueden ser hojas o más compuestos)
                foreach (Componente hijo in componente.Hijos)
                {
                    item.DropDownItems.Add(CrearItem(hijo));   // ← la recursión
                }
            }
            return item;
        }

        private void AbrirFuncionalidad(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;   // sender = la opción clickeada
            string codigo = (string)item.Tag;

            // Doble control: aunque la opción exista, la BLL vuelve a verificar el permiso.
            if (!_permisoBLL.TienePermiso(codigo))
            {
                MessageBox.Show("Acceso denegado.", "Permisos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // En un sistema real, acá se abre el formulario de esa funcionalidad.
            MessageBox.Show("Abriendo: " + item.Text + " (" + codigo + ")", "Funcionalidad");
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _loginBLL.Logout();
            CerroSesion = true;
            Close();
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Si cerró con la X, igual se cierra la sesión.
            if (!CerroSesion && Sesion.Instancia.EstaLogueado)
                _loginBLL.Logout();
        }
    }
}
```

**Seguí la recursión con el admin (hacelo en papel):**
```
GenerarMenu → CrearItem(Administrador)                  Familia → submenú "Administrador"
                ├ CrearItem(Operaciones)                  Familia → submenú
                │   ├ CrearItem(Ventas)                   Familia → submenú
                │   │   ├ CrearItem(Alta de venta)        Patente → opción con Tag VENTA_ALTA
                │   │   └ CrearItem(Consultar ventas)     Patente → opción
                │   └ CrearItem(Compras) …
                ├ CrearItem(Seguridad) …
                └ CrearItem(Reportes)                     Patente → opción
```
`CrearItem` no sabe qué tan profundo es el árbol: **cada llamada resuelve su nivel y delega el resto**. Si mañana agregás un nivel más, el código no cambia.

✅ **Compilá.**

---

## Paso 9. UI: Program.cs (dos usuarios en la misma ejecución)

**⏱ 5 min.** Abrí `Program.cs` y reemplazá el `Application.Run(new FormLogin());` por el ciclo:

```csharp
using System;
using System.Windows.Forms;

namespace UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ciclo: login → principal → (cerrar sesión) → login de nuevo.
            // Así se muestra el acceso de DOS usuarios distintos sin reiniciar el programa.
            while (true)
            {
                using (FormLogin login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;   // cerró el login: fin del programa
                }

                using (FormPrincipal principal = new FormPrincipal())
                {
                    principal.ShowDialog();
                    if (!principal.CerroSesion)
                        return;   // cerró la principal con la X: fin
                }
            }
        }
    }
}
```

**Por qué `ShowDialog()` y no `Show()`:** `ShowDialog` **espera** hasta que el form se cierre y devuelve un `DialogResult`. Eso permite el ciclo. `using` libera el formulario al terminar.

✅ **Compilá y ejecutá (F5).**

---

## Paso 10. Probar: la demo con los 2 usuarios

Esta es **la prueba del programa**: ejecutás y hacés este recorrido con los 2 usuarios (es lo que le mostrás al profesor). Si todo da lo esperado, está funcionando.

| # | Acción | Resultado esperado | Qué demuestra |
|---|---|---|---|
| 1 | Clic en Ingresar sin escribir nada | "Debe ingresar usuario y contraseña." | Validación en la BLL |
| 2 | `admin` / `mala` | "Usuario o contraseña incorrectos." | Login fallido |
| 3 | `admin` / `admin123` | Principal con **Sesión, Administrador** → Operaciones → Ventas/Compras, Seguridad, Reportes | Compuestas anidadas |
| 4 | Administrador → Operaciones → Ventas → Alta de venta | "Abriendo: Alta de venta (VENTA_ALTA)" | Funcionalidad accesible |
| 5 | Sesión → Cerrar sesión | Vuelve el login | Logout |
| 6 | `vendedor` / `vende123` | **Sesión, Vendedor** → Ventas y **Auditor** → Consultar compras, Reportes. **No** aparecen Seguridad ni Alta de compra | **Otro usuario, otro menú** y **dos perfiles** ✅ |
| 7 | Auditor → Reportes | "Abriendo: Reportes (REPORTES)" | Funciona el segundo perfil |

Si en el parcial te queda tiempo, sacá capturas de los pasos 3 y 6 (los dos menús lado a lado) o mostralo en vivo.

> **Ojo con el encabezado del parcial:** pide *"generar casos de prueba con las herramientas que usted desee"* (en el 1er parcial te marcaron que no había). Esta demo **es** tu herramienta: copiá la tabla de arriba como comentario en `Program.cs` o en un README, para que se vea que los casos de prueba están pensados.

---

## Paso 11. Revisión final contra la grilla

| Ítem (20 c/u) | Verificación | ✅ |
|---|---|---|
| **Patrones** | Composite con sus 3 participantes + recursión + validación de ciclos y duplicados; Singleton (Sesión y base en memoria); Repository con interfaz. Comentarios `// PATRÓN …` en cada clase | |
| **Interfaz** | Login con clave oculta, Enter para ingresar y errores visibles; menú generado; dos usuarios en la misma ejecución | |
| **Capas** | 5 proyectos .NET Framework; **UI sin referencia a DAL**; la BLL con 4 reglas; los forms sin lógica | |
| **Persistencia** | `IUsuarioRepositorio` + memoria + datos compartidos por el Singleton; script SQL disponible | |
| **Claridad** | Controles con nombre (`txtUsuario`, no `textBox1`); sin `using` grises (Ctrl+K, Ctrl+D para formatear); comentarios `///`; la demo del paso 10 recorrida completa | |

Último control antes de entregar: *Compilar → **Recompilar solución*** → 0 errores → **F5** y repetir la demo del paso 10.

---

## Errores frecuentes y cómo resolverlos

| Mensaje | Causa | Solución |
|---|---|---|
| `CS0246: The type or namespace name 'Usuario' could not be found` | Falta el `using Domain;` o la referencia al proyecto | Ctrl + . sobre la palabra en rojo → "using Domain;". Si no aparece, agregá la referencia (paso 1.5) |
| `CS0122: 'Sesion.Iniciar(Usuario)' is inaccessible due to its protection level` | Llamaste a un método `internal` desde otro proyecto (la UI) | Usá `LoginBLL.Login` y `LoginBLL.Logout`, que son públicos |
| `CS0534: 'Patente' does not implement inherited abstract member…` | Te faltó un `override` | Ctrl + . → "Implementar clase abstracta" |
| `CS0115: no suitable method found to override` | Escribiste `override` en algo que no es `virtual`/`abstract`, o el nombre o los parámetros no coinciden | Compará la firma con la de `Componente` |
| `CS0060: Inconsistent accessibility` | Una clase `public` expone algo de una clase que no es `public` | Poné `public` en las clases de Domain (por defecto son `internal`) |
| Visual Studio no deja agregar la referencia (circular) | Intentaste DAL → BLL | Las referencias van solo hacia abajo; lo que comparten DAL y BLL va en Domain o Servicios |
| "No se puede iniciar un proyecto con un tipo de resultado de biblioteca de clases" | El proyecto de inicio no es la UI | Clic derecho en UI → Establecer como proyecto de inicio |
| `StackOverflowException` al loguear | Ciclo en el árbol de permisos | Falta la validación `if (componente.Contiene(this))` en `Familia.Agregar` |
| El menú aparece duplicado al volver a loguear | Reutilizaste el mismo `FormPrincipal` | Creá uno nuevo en cada vuelta (el `using (new FormPrincipal())` del paso 9) |
| El evento Click no hace nada | Renombraste el método del evento a mano y se desconectó | En Propiedades → ⚡ → volvé a elegir el método en el evento Click |
| Al renombrar el form da errores en `Program.cs` | Dijiste "No" al renombrar las referencias | Cambiá `new Form1()` por `new FormLogin()` |

---

### Para fijarlo
1. Mañana: hacé la [Kata 3](katas/kata-3-login-composite.md) **sin este tutorial**, con las pistas cerradas.
2. Anotá en el registro de errores del README cada vez que tuviste que volver a mirar algo.
3. En 3 días: repetila cronometrada (meta: 2 h). Antes del parcial: 90 min.
