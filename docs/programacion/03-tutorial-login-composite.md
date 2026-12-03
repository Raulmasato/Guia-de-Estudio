# Programación 3 · Tutorial paso a paso: login/logout + permisos con Composite (WinForms)

> Es el ejercicio práctico de la foto del parcial, resuelto **con el nivel y el estilo de los ejemplos de clase**: pocas clases, servicios `static`, repositorio en memoria `static` y propiedades `{ get; set; }`. No hace falta más que esto.
> **Cómo usarlo:** la primera vez seguilo **escribiendo el código a mano** (no copies y pegues). Compilá en cada ✅. La segunda vez hacé la [Kata 3](katas/kata-3-login-composite.md) **sin** este tutorial.
> Solución terminada: [soluciones/03-Login-Permisos-Composite](../../soluciones/03-Login-Permisos-Composite).

**Tiempo estimado:** la primera vez, 1 h. **Meta para el parcial:** 45 min.

## Índice
- [Paso 0. Entender qué piden](#paso-0-entender-qué-piden)
- [Paso 1. Crear la solución](#paso-1-crear-la-solución)
- [Paso 2. Domain: el Composite y el Usuario](#paso-2-domain-el-composite-y-el-usuario)
- [Paso 3. DAL: los 2 usuarios en memoria](#paso-3-dal-los-2-usuarios-en-memoria)
- [Paso 4. BLL: login y logout](#paso-4-bll-login-y-logout)
- [Paso 5. UI: formulario de login](#paso-5-ui-formulario-de-login)
- [Paso 6. UI: pantalla principal con el menú](#paso-6-ui-pantalla-principal-con-el-menú)
- [Paso 7. Probar: la demo con los 2 usuarios](#paso-7-probar-la-demo-con-los-2-usuarios)
- [Paso 8. Revisión contra la grilla](#paso-8-revisión-contra-la-grilla)
- [Errores frecuentes](#errores-frecuentes)

---

## Paso 0. Entender qué piden

**⏱ 5 min, en papel.**

| El enunciado dice | Lo resolvés con |
|---|---|
| "funcionalidades simples… atómicas" | `Patente` (la **hoja** del Composite) |
| "compuesta = conjunto de simples" y "pueden contener otras compuestas" | `Familia` (el **compuesto**): tiene una lista de `Componente` |
| "su/sus perfil/es" | `Usuario` con una `List<Componente> Perfiles` |
| "login/logout" | `LoginService.Login()` y `LoginService.Logout()` en la BLL |
| "no accesibles… no deberán ser visibles" | El menú se arma **solo** con los perfiles del usuario |
| "n-layers" / "puede hacerse en memoria" | 4 proyectos: **Domain, DAL, BLL, UI**. La DAL es una lista `static` |
| "dos usuarios diferentes… evidenciar el menú" | `admin` y `vendedor`, cada uno con un menú distinto |

**Los datos que vas a cargar:**
```
admin    → perfil Administrador               vendedor → perfil Ventas
             ├── Ventas                                    ├── Alta de venta
             │   ├── Alta de venta                         └── Consultar ventas
             │   └── Consultar ventas                    + patente suelta Reportes
             ├── Compras
             │   ├── Alta de compra
             │   └── Consultar compras
             └── Gestión de usuarios
```
- El **admin** muestra una **compuesta dentro de otra compuesta** (Administrador → Ventas → Alta de venta).
- El **vendedor** tiene **dos** perfiles (una familia y una patente suelta) y **no ve** Compras ni Gestión de usuarios.

---

## Paso 1. Crear la solución

**⏱ 5 min.**

1. *Archivo → Nuevo → Proyecto* → buscá **"Framework"** → **Aplicación de Windows Forms (.NET Framework)**. Proyecto: `UI`. Solución: `LoginPermisos`. Framework: **4.8** (o 4.7.2).
2. Clic derecho en la **solución** → *Agregar → Nuevo proyecto* → **Biblioteca de clases (.NET Framework)**. Creá tres: `Domain`, `DAL` y `BLL`.
3. Borrá los `Class1.cs`.
4. **Referencias** (clic derecho en el proyecto → *Agregar → Referencia… → Proyectos*):

   | Proyecto | Tildar |
   |---|---|
   | `DAL` | Domain |
   | `BLL` | Domain, DAL |
   | `UI` | Domain, BLL (**no DAL**) |

5. Clic derecho en `UI` → **Establecer como proyecto de inicio**.

✅ **Ctrl+Shift+B** → "4 correctos".

---

## Paso 2. Domain: el Composite y el Usuario

**⏱ 10 min.** En `Domain`, clic derecho → *Agregar → Clase*. Una clase por archivo.

### `Componente.cs`: lo común a las dos (el **Componente** del patrón)
```csharp
namespace Domain
{
    // PATRÓN COMPOSITE - COMPONENTE
    public abstract class Componente
    {
        public string Nombre { get; set; }

        public abstract void Agregar(Componente componente);

        public abstract List<Componente> ObtenerHijos();
    }
}
```

### `Patente.cs`: funcionalidad simple (la **Hoja**)
```csharp
namespace Domain
{
    // PATRÓN COMPOSITE - HOJA
    public class Patente : Componente
    {
        public Patente(string nombre)
        {
            Nombre = nombre;
        }

        public override void Agregar(Componente componente)
        {
            throw new Exception("Una patente no puede contener otras funcionalidades");
        }

        public override List<Componente> ObtenerHijos()
        {
            return new List<Componente>();   // una hoja no tiene hijos
        }
    }
}
```

### `Familia.cs`: funcionalidad compuesta (el **Compuesto**)
```csharp
namespace Domain
{
    // PATRÓN COMPOSITE - COMPUESTO
    public class Familia : Componente
    {
        private List<Componente> hijos = new List<Componente>();

        public Familia(string nombre)
        {
            Nombre = nombre;
        }

        public override void Agregar(Componente componente)
        {
            hijos.Add(componente);   // puede ser una Patente o OTRA Familia
        }

        public override List<Componente> ObtenerHijos()
        {
            return hijos;
        }
    }
}
```

> **Truco:** escribí `public class Patente : Componente`, poné el cursor en `Componente`, apretá **Ctrl + .** → **"Implementar clase abstracta"**. VS te crea los `override` vacíos.

**La clave del patrón:** `Familia` guarda una lista de **`Componente`**, no de `Patente`. Por eso adentro puede ir una patente **o otra familia**, y así se arman niveles sin límite.

### `Usuario.cs`
```csharp
namespace Domain
{
    public class Usuario
    {
        public string Nombre { get; set; }

        public string Password { get; set; }

        // Su/sus perfil/es: cada uno puede ser una Familia o una Patente suelta
        public List<Componente> Perfiles { get; set; }

        public Usuario()
        {
            Perfiles = new List<Componente>();
        }
    }
}
```

Los `using` (`System`, `System.Collections.Generic`, etc.) ya los pone Visual Studio al crear la clase. Si borrás alguno, `List<>` o `Exception` se ponen en rojo.

✅ **Compilá.**

---

## Paso 3. DAL: los 2 usuarios en memoria

**⏱ 10 min.** En `DAL` → `UsuarioRepository.cs`. Mismo estilo que el `MemoyRepository` de clase: una clase `static` con una lista `static`.

```csharp
using Domain;

namespace DAL
{
    public static class UsuarioRepository
    {
        private static List<Usuario> usuarios = new List<Usuario>();

        // El constructor estático se ejecuta una sola vez: carga los datos de prueba
        static UsuarioRepository()
        {
            // Funcionalidades simples
            Patente altaVenta = new Patente("Alta de venta");
            Patente consultarVentas = new Patente("Consultar ventas");
            Patente altaCompra = new Patente("Alta de compra");
            Patente consultarCompras = new Patente("Consultar compras");
            Patente gestionUsuarios = new Patente("Gestión de usuarios");
            Patente reportes = new Patente("Reportes");

            // Funcionalidades compuestas
            Familia ventas = new Familia("Ventas");
            ventas.Agregar(altaVenta);
            ventas.Agregar(consultarVentas);

            Familia compras = new Familia("Compras");
            compras.Agregar(altaCompra);
            compras.Agregar(consultarCompras);

            // Perfil Administrador: una compuesta que contiene otras compuestas
            Familia administrador = new Familia("Administrador");
            administrador.Agregar(ventas);
            administrador.Agregar(compras);
            administrador.Agregar(gestionUsuarios);

            // Usuario 1: un perfil
            Usuario admin = new Usuario();
            admin.Nombre = "admin";
            admin.Password = "123";
            admin.Perfiles.Add(administrador);

            // Usuario 2: dos perfiles (una familia + una patente suelta)
            Usuario vendedor = new Usuario();
            vendedor.Nombre = "vendedor";
            vendedor.Password = "123";
            vendedor.Perfiles.Add(ventas);
            vendedor.Perfiles.Add(reportes);

            usuarios.Add(admin);
            usuarios.Add(vendedor);
        }

        public static Usuario BuscarPorNombre(string nombre)
        {
            foreach (Usuario item in usuarios)
            {
                if (item.Nombre == nombre)
                    return item;
            }
            return null;
        }
    }
}
```

**¿Qué es un `static` constructor?** Se ejecuta solo, **una vez**, la primera vez que alguien usa la clase. Por eso los datos ya están cargados cuando la BLL busca un usuario.

> **¿Y si fuera con base de datos?** Los métodos serían los mismos (`BuscarPorNombre`), pero por dentro harían un `SELECT` a SQL Server. La BLL no cambia. Está explicado paso a paso en [El repositorio: en memoria y en SQL Server](04-repositorio-memoria-y-sql.md).

✅ **Compilá.**

---

## Paso 4. BLL: login y logout

**⏱ 5 min.** En `BLL` → `LoginService.cs`:

```csharp
using DAL;
using Domain;

namespace BLL
{
    public static class LoginService
    {
        // El usuario que está logueado (null = nadie)
        public static Usuario UsuarioLogueado { get; private set; }

        public static void Login(string nombre, string password)
        {
            Usuario usuario = UsuarioRepository.BuscarPorNombre(nombre);

            if (usuario == null || usuario.Password != password)
                throw new Exception("Usuario o contraseña incorrectos");

            UsuarioLogueado = usuario;
        }

        public static void Logout()
        {
            UsuarioLogueado = null;
        }
    }
}
```

- `UsuarioLogueado` es `static`: hay un solo usuario logueado y lo ve cualquier formulario. Es la **sesión**.
- `private set`: solo `Login` y `Logout` lo pueden cambiar. La UI lo puede leer, pero no pisar.
- La **regla de negocio** (usuario existente y clave correcta) está acá, no en el formulario.

✅ **Compilá.**

---

## Paso 5. UI: formulario de login

**⏱ 10 min.**

1. Renombrá `Form1.cs` → `FormLogin.cs` (clic derecho → *Cambiar nombre* → **Sí** a cambiar las referencias).
2. Arrastrá los controles (Cuadro de herramientas) y cambiá las propiedades (F4):

| Control | (Name) | Propiedades |
|---|---|---|
| Label | `lblUsuario` | Text = `Usuario` |
| TextBox | `txtUsuario` | — |
| Label | `lblPassword` | Text = `Contraseña` |
| TextBox | `txtPassword` | **UseSystemPasswordChar = True** |
| Button | `btnIngresar` | Text = `Ingresar` |
| Label | `lblAyuda` | Text = `Usuarios: admin / 123  ·  vendedor / 123` |
| El form | `FormLogin` | Text = `Iniciar sesión`, **AcceptButton = btnIngresar** (Enter = Ingresar) |

3. Doble clic en **Ingresar** y completá:

```csharp
private void btnIngresar_Click(object sender, EventArgs e)
{
    try
    {
        LoginService.Login(txtUsuario.Text, txtPassword.Text);

        // Oculto el login, abro la pantalla principal y espero a que se cierre (logout)
        this.Hide();
        FormPrincipal principal = new FormPrincipal();
        principal.ShowDialog();

        // Volvió del logout: muestro el login otra vez para que entre otro usuario
        txtUsuario.Clear();
        txtPassword.Clear();
        this.Show();
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
}
```

Arriba del archivo agregá `using BLL;`.

**Así se muestran los dos usuarios:** `ShowDialog()` **frena** en esa línea hasta que se cierra la pantalla principal. Cuando el usuario cierra sesión, el código sigue: limpia los campos y vuelve a mostrar el login para que entre el otro usuario. `Program.cs` queda **como lo crea Visual Studio** (`Application.Run(new FormLogin());`).

(`FormPrincipal` todavía no existe: va a aparecer en rojo hasta el paso 6.)

---

## Paso 6. UI: pantalla principal con el menú

**⏱ 15 min.** Es lo que pide *"evidenciar la generación del menú acorde a su/sus perfil/es"*.

1. Clic derecho en `UI` → *Agregar → Formulario (Windows Forms)* → `FormPrincipal.cs`.
2. Diseño:

| Control | (Name) | Propiedades |
|---|---|---|
| **MenuStrip** | `menuPrincipal` | — |
| Ítem del menú (escribí sobre "Escriba aquí") | `sesionToolStripMenuItem` | Text = `Sesión` |
| Subítem de "Sesión" | `cerrarSesionToolStripMenuItem` | Text = `Cerrar sesión` |
| Label | `lblBienvenida` | Text = `Usuario:` |

   > En el diseñador **solo** ponés "Sesión → Cerrar sesión". Ventas, Compras, etc. **no se dibujan**: las crea el código con lo que tiene cada usuario.

3. Eventos (Propiedades → botón del **rayo ⚡**): en el form, doble clic en **Load** y en **FormClosed**. Doble clic en el subítem **Cerrar sesión**.
4. Código (agregá `using BLL;` y `using Domain;` arriba):

```csharp
private void FormPrincipal_Load(object sender, EventArgs e)
{
    lblBienvenida.Text = "Usuario: " + LoginService.UsuarioLogueado.Nombre;

    // El menú se arma SOLO con los perfiles del usuario:
    // lo que no tiene, no se crea (no es visible).
    foreach (Componente perfil in LoginService.UsuarioLogueado.Perfiles)
    {
        menuPrincipal.Items.Add(CrearItem(perfil));
    }
}

// Recorre el Composite de forma RECURSIVA:
// Familia → submenú con sus hijos / Patente → opción que se puede clickear
private ToolStripMenuItem CrearItem(Componente componente)
{
    ToolStripMenuItem item = new ToolStripMenuItem(componente.Nombre);

    if (componente is Patente)
    {
        item.Click += (s, e) => MessageBox.Show("Abriendo: " + componente.Nombre);
    }
    else
    {
        foreach (Componente hijo in componente.ObtenerHijos())
        {
            item.DropDownItems.Add(CrearItem(hijo));
        }
    }

    return item;
}

private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
{
    this.Close();
}

private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
{
    // Cierra con "Cerrar sesión" o con la X: en los dos casos es logout
    LoginService.Logout();
}
```

**Cómo funciona `CrearItem`:** se llama a sí mismo (**recursión**).
- Si le pasás una **Patente**, devuelve una opción que se puede clickear.
- Si le pasás una **Familia**, crea un submenú y llama a `CrearItem` por **cada hijo**. Si un hijo es otra familia, se repite un nivel más abajo.

Con el admin queda: `Administrador ▸ Ventas ▸ Alta de venta`. No importa cuántos niveles haya: el mismo método los resuelve todos.

`item.Click += (s, e) => ...` conecta el clic a un mensaje, sin tener que crear un método aparte. En un sistema real, ahí abrirías el formulario de esa funcionalidad.

✅ **Compilá y ejecutá (F5).**

---

## Paso 7. Probar: la demo con los 2 usuarios

Esta es **la prueba del programa**: ejecutás y hacés este recorrido delante del profesor.

| # | Acción | Resultado esperado | Qué demuestra |
|---|---|---|---|
| 1 | `admin` / `mala` | "Usuario o contraseña incorrectos" | Regla de negocio en la BLL |
| 2 | `admin` / `123` | Menú **Sesión** + **Administrador** ▸ Ventas, Compras, Gestión de usuarios | Compuesta dentro de compuesta |
| 3 | Administrador ▸ Ventas ▸ Alta de venta | "Abriendo: Alta de venta" | Funcionalidad simple |
| 4 | Sesión ▸ Cerrar sesión | Vuelve el login | Logout |
| 5 | `vendedor` / `123` | Menú **Sesión** + **Ventas** + **Reportes**. **No** aparecen Compras ni Gestión de usuarios | Otro usuario, otro menú, **dos perfiles** |

Copiá esta tabla como comentario al principio de `FormLogin.cs`. Así se ve que los casos de prueba están pensados (el encabezado del parcial los pide). Más ideas en [02-casos-de-prueba-demo.md](02-casos-de-prueba-demo.md).

---

## Paso 8. Revisión contra la grilla

| Ítem (20 c/u) | Lo cumplís con |
|---|---|
| **Patrones** | Composite: `Componente` (abstracta), `Patente` (hoja), `Familia` (compuesto), y la recursión en `CrearItem`. Comentarios `// PATRÓN COMPOSITE - …` |
| **Interfaz** | Login con la clave oculta; menú generado según el perfil; dos usuarios en la misma ejecución |
| **Capas** | Domain, DAL, BLL, UI como proyectos; la UI no referencia la DAL; la validación del login está en la BLL |
| **Persistencia** | `UsuarioRepository` en memoria (el enunciado lo permite) |
| **Claridad** | Controles con nombre (`txtUsuario`, no `textBox1`), comentarios en las clases del patrón, código formateado (Ctrl+K, Ctrl+D) |

### Si te sobra tiempo (opcional, suma pero no es obligatorio)
- En `Familia.Agregar`, no permitir agregar dos veces el mismo hijo (`if (hijos.Contains(componente)) throw new Exception(...)`).
- En `LoginService.Login`, validar que no vengan vacíos el usuario o la clave.
- Mover la sesión a un **Singleton** (clase con constructor privado e `Instancia` estática) en lugar de la propiedad `static`.

---

## Errores frecuentes

| Problema | Solución |
|---|---|
| `CS0246: no se encontró 'Usuario'` (o `LoginService`) | Falta el `using Domain;` / `using BLL;`, o la referencia al proyecto (paso 1) |
| `CS0534: 'Patente' no implementa el miembro abstracto…` | Ctrl + . → "Implementar clase abstracta" |
| `CS0060: Inconsistent accessibility` o "no se puede acceder" | La clase no es `public` (VS las crea sin modificador = `internal`). Poné `public class` |
| "No se puede iniciar un proyecto de biblioteca de clases" | Clic derecho en UI → Establecer como proyecto de inicio |
| `NullReferenceException` en `FormPrincipal_Load` | Se abrió la principal sin pasar por el login. Se abre solo desde `btnIngresar_Click` |
| El programa no termina al cerrar el login | Cerrá el login con la X cuando estás en la pantalla de login (no la principal) |
| El click de un botón no hace nada | Se desconectó el evento: Propiedades → ⚡ → Click → elegí el método |
