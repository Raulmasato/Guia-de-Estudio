# Kata 3 · Login/logout con permisos Composite (WinForms)

**Es el ejercicio de la foto del parcial.** Grilla: 20 patrones · 20 UI · 20 capas · 20 persistencia · 20 claridad.
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 2 h → 3.ª vez 90 min.
**¿Primera vez?** Hacé antes el [tutorial paso a paso](../03-tutorial-login-composite.md) y después volvé acá para hacerlo sin ayuda.

## Enunciado (del parcial)

> Desarrolle un programa que administre el login/logout de usuarios y la accesibilidad a las distintas funcionalidades que un software posee. Las funcionalidades estarán representadas por opciones de menú y/o botones de acceso. Las funcionalidades no accesibles por un usuario no deberán ser visibles. Contemple la posibilidad de que existan funcionalidades compuestas. Una funcionalidad compuesta se define como un conjunto de funcionalidades simples. Las funcionalidades simples son funcionalidades atómicas que representan una función del software. Las funcionalidades compuestas también pueden contener otras funcionalidades compuestas. Persistir la información de los usuarios y su perfil en una base de datos. Considerar al perfil del usuario con la misma concepción que se está utilizando en clase para realizar el TP.
>
> IMPORTANTE: Utilizar una arquitectura de n-layers. La persistencia puede hacerse en memoria. Se debe mostrar en un WinForm el acceso de dos usuarios diferentes a una pantalla principal y evidenciar la generación del menú acorde a su/sus perfil/es.

## Análisis: subrayá estas frases

| Frase | Qué significa en el diseño |
|---|---|
| "funcionalidades simples… atómicas" | **Hoja** del Composite → `Patente` |
| "compuesta = conjunto de simples… y de otras compuestas" | **Compuesto** → `Familia` (recursivo) |
| "no accesibles… no deberán ser visibles" | El menú se **genera** con lo que el usuario tiene (no se crea todo y se oculta) |
| "su/sus perfil/es" | Un usuario puede tener **varios** perfiles → `List<Componente>` en `Usuario` |
| "login/logout" | Caso de uso en la BLL + sesión (**Singleton**) |
| "n-layers" | BE, DAL, BLL, UI (+ Servicios para encriptar) |
| "persistir… en una base de datos" / "puede ser en memoria" | Repositorio con interfaz + datos de prueba en memoria; tener el [script SQL](../../teoria/06-bases-de-datos.md#2-composite-en-una-base-de-datos-usuarios-y-perfiles) |
| "dos usuarios diferentes" | La UI tiene que permitir loguear a uno, cerrar sesión y loguear a otro |

## Hitos

- [ ] **H1**: solución WinForms (.NET Framework) + BE, Servicios, DAL, BLL y Tests.
- [ ] **H2**: BE: `Componente` (abstract), `Patente`, `Familia`, `Usuario`. Tests del Composite (anidado, duplicado, ciclo).
- [ ] **H3**: Servicios: `Encriptador.Hash(string)` con SHA-256.
- [ ] **H4**: DAL: `IUsuarioRepositorio` + memoria + Singleton con datos de prueba: **al menos 2 usuarios con perfiles distintos** y una familia que contenga otra familia.
- [ ] **H5**: BLL: `Sesion` (Singleton), `LoginBLL` (Login con validaciones, Logout) y `PermisoBLL`. Tests.
- [ ] **H6**: `FormLogin` (con `UseSystemPasswordChar`, `AcceptButton` y un label de error).
- [ ] **H7**: `FormPrincipal` con un `MenuStrip` que tiene solo "Sesión → Cerrar sesión" y un método **recursivo** que agrega el resto según los permisos.
- [ ] **H8**: `Program` con un ciclo login → principal → cerrar sesión → login.

## Pistas

<details><summary>Pista 1: el método recursivo del menú</summary>

```csharp
private ToolStripMenuItem CrearItem(Componente c)
{
    ToolStripMenuItem item = new ToolStripMenuItem(c.Nombre);
    Patente p = c as Patente;
    if (p != null) { item.Tag = p.Codigo; item.Click += AbrirFuncionalidad; }
    else foreach (Componente hijo in c.Hijos) item.DropDownItems.Add(CrearItem(hijo));
    return item;
}
```
Y en el `Load`: `foreach (Componente c in permisos) menuPrincipal.Items.Add(CrearItem(c));`
</details>

<details><summary>Pista 2: evitar ciclos en Familia.Agregar</summary>

Agregá un método `bool Contiene(Componente otro)`: la patente devuelve `this == otro`; la familia devuelve `this == otro || algún hijo.Contiene(otro)`. Antes de agregar: `if (componente.Contiene(this)) throw ...`.
</details>

<details><summary>Pista 3: mostrar dos usuarios en la misma ejecución</summary>

En `Program.Main`: `while (true) { login.ShowDialog(); si no es OK, salir; principal.ShowDialog(); si no cerró sesión, salir; }`. `FormPrincipal` expone `public bool CerroSesion { get; private set; }`.
</details>

<details><summary>Pista 4: ¿por qué el mismo mensaje si el usuario no existe y si la clave está mal?</summary>

Seguridad: si dijeras "el usuario no existe", un atacante podría averiguar qué usuarios hay. Suma en "claridad" y muestra criterio de ingeniería.
</details>

## Autocorrección

| Criterio | ✅/❌ |
|---|---|
| El menú del vendedor **no tiene** las opciones de administración (ni ocultas) | |
| Una familia contiene a otra familia en los datos de prueba | |
| Un usuario tiene **dos** asignaciones (perfil + patente o dos perfiles) | |
| Las claves se guardan con hash | |
| La UI no referencia DAL; los forms no tienen lógica (solo llaman a la BLL) | |
| `Sesion` es Singleton (constructor privado) | |
| Tests: Composite (≥4) + Login (≥4) en verde | |
| Se puede demostrar: admin entra, ve todo, cierra sesión; vendedor entra y ve solo Ventas | |

Usuarios de la solución: `admin/admin123`, `vendedor/vende123`, `supervisor/super123`.
Solución: [soluciones/03-Login-Permisos-Composite](../../../soluciones/03-Login-Permisos-Composite).
