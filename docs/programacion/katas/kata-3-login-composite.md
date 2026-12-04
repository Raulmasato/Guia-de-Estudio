# Kata 3 · Login/logout con permisos Composite (WinForms)

**Es el ejercicio de la foto del parcial.** Grilla: 20 patrones · 20 UI · 20 capas · 20 persistencia · 20 claridad.
**Tiempo objetivo:** 1.ª vez sin límite → 2.ª vez 60 min → 3.ª vez 45 min.
**¿Primera vez?** Hacé antes el [tutorial paso a paso](../03-tutorial-login-composite.md) y después volvé acá para hacerlo sin ayuda.

## Enunciado (del parcial)

> Desarrolle un programa que administre el login/logout de usuarios y la accesibilidad a las distintas funcionalidades que un software posee. Las funcionalidades estarán representadas por opciones de menú y/o botones de acceso. Las funcionalidades no accesibles por un usuario no deberán ser visibles. Contemple la posibilidad de que existan funcionalidades compuestas. Una funcionalidad compuesta se define como un conjunto de funcionalidades simples. Las funcionalidades simples son funcionalidades atómicas que representan una función del software. Las funcionalidades compuestas también pueden contener otras funcionalidades compuestas. Persistir la información de los usuarios y su perfil en una base de datos. Considerar al perfil del usuario con la misma concepción que se está utilizando en clase para realizar el TP.
>
> IMPORTANTE: Utilizar una arquitectura de n-layers. La persistencia puede hacerse en memoria. Se debe mostrar en un WinForm el acceso de dos usuarios diferentes a una pantalla principal y evidenciar la generación del menú acorde a su/sus perfil/es.

## Hitos

- [ ] **H1**: solución WinForms (.NET Framework) + Domain, DAL y BLL. Referencias: UI → Domain, BLL · BLL → Domain, DAL · DAL → Domain.
- [ ] **H2**: Domain: `Componente` (abstract, con `Nombre`, `Agregar` y `ObtenerHijos`), `Patente`, `Familia` y `Usuario` (con `List<Componente> Perfiles`).
- [ ] **H3**: DAL: `UsuarioRepository` static con **2 usuarios**: uno con una familia que contiene otras familias, y otro con dos perfiles.
- [ ] **H4**: BLL: `LoginService` static con `Login`, `Logout` y `UsuarioLogueado`.
- [ ] **H5**: `FormLogin`: si el login es correcto, se oculta, abre la principal con `ShowDialog()` y se vuelve a mostrar al cerrar sesión.
- [ ] **H6**: `FormPrincipal`: un `MenuStrip` con solo "Sesión → Cerrar sesión" en el diseñador y un método **recursivo** que agrega el resto.

## Pistas (abrí de a una)

<details><summary>Pista 1: ¿qué tipo tiene la lista de hijos de Familia?</summary>

`List<Componente>`, no `List<Patente>`. Así una familia puede contener patentes **y** otras familias.
</details>

<details><summary>Pista 2: el método recursivo del menú</summary>

```csharp
private ToolStripMenuItem CrearItem(Componente c)
{
    ToolStripMenuItem item = new ToolStripMenuItem(c.Nombre);
    if (c is Patente)
        item.Click += (s, e) => MessageBox.Show("Abriendo: " + c.Nombre);
    else
        foreach (Componente hijo in c.ObtenerHijos())
            item.DropDownItems.Add(CrearItem(hijo));
    return item;
}
```
</details>

<details><summary>Pista 3: ¿cómo muestro los dos usuarios sin reiniciar el programa?</summary>

En el click de Ingresar: `this.Hide();` → `new FormPrincipal().ShowDialog();` → `this.Show();`. `ShowDialog` espera a que se cierre la principal; al cerrarla se hace el logout en el evento `FormClosed`.
</details>

## Autocorrección

| Criterio | ✅/❌ |
|---|---|
| Todos los proyectos son .NET Framework | |
| La UI no referencia DAL | |
| `Familia` guarda `List<Componente>` y hay una familia dentro de otra en los datos | |
| Un usuario tiene **dos** perfiles | |
| El menú del vendedor **no tiene** las opciones que no le corresponden (ni ocultas) | |
| La validación de usuario y contraseña está en la BLL, no en el form | |
| La demo funciona: admin entra, ve todo y cierra sesión; vendedor entra y ve menos | |

Usuarios de la solución: `admin/123` y `vendedor/123`.
Solución: [soluciones/03-Login-Permisos-Composite](../../../soluciones/03-Login-Permisos-Composite).
