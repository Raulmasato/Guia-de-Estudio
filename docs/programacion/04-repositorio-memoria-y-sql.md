# Programación 4 · El repositorio: en memoria y en SQL Server

> Los enunciados dicen cosas como *"Persistir la información de los usuarios y su perfil en una base de datos… la persistencia puede hacerse en memoria"* o *"Puede utilizar el modelo Repository-Sql Server o Repository-Memory"*. Este documento explica las dos formas con el ejemplo del **login** ([tutorial](03-tutorial-login-composite.md)).

## 1. ¿Qué es un repositorio?

Es la clase de la **DAL** que se encarga de **guardar y buscar** los datos. La BLL le dice *"guardá este usuario"* o *"dame el usuario admin"*, y **no sabe dónde** se guarda: en una lista, en un archivo o en SQL Server.

```
UI  ──►  BLL (LoginService)  ──►  DAL (UsuarioRepository)  ──►  ¿dónde se guarda?
                                                                 • una List<> en memoria
                                                                 • una tabla de SQL Server
```

Por eso existe la capa DAL: **si mañana cambia dónde se guardan los datos, se cambia solo el repositorio**. La BLL y la UI quedan igual.

---

## 2. Repositorio en memoria

### Cómo es

Es lo que usan los ejemplos de clase (`MemoyRepository`) y el tutorial del login:

```csharp
public static class UsuarioRepository
{
    // La "tabla": una lista static
    private static List<Usuario> usuarios = new List<Usuario>();

    // Se ejecuta UNA vez, la primera vez que se usa la clase: carga los datos de prueba
    static UsuarioRepository()
    {
        Usuario admin = new Usuario();
        admin.Nombre = "admin";
        admin.Password = "123";
        usuarios.Add(admin);
        // ...
    }

    public static void Agregar(Usuario usuario)
    {
        foreach (Usuario item in usuarios)        // control de duplicados
        {
            if (item.Nombre == usuario.Nombre)
                throw new Exception("El usuario ya existe");
        }
        usuarios.Add(usuario);
    }

    public static Usuario BuscarPorNombre(string nombre)
    {
        foreach (Usuario item in usuarios)
        {
            if (item.Nombre == nombre)
                return item;
        }
        return null;                              // no existe
    }

    public static List<Usuario> ObtenerTodos()
    {
        return usuarios;
    }
}
```

### Las 4 ideas que tenés que poder explicar

| Idea | Por qué |
|---|---|
| La lista es **`static`** | Hay **una sola** lista para todo el programa, como hay una sola base de datos. Si no fuera `static`, cada `new` tendría su propia lista vacía y los datos "se perderían" entre pantallas |
| La clase es **`static`** | No se hace `new UsuarioRepository()`: se llama directo `UsuarioRepository.BuscarPorNombre(...)` |
| El **constructor `static`** carga los datos de prueba | Se ejecuta solo, antes del primer uso. Así la demo arranca con los 2 usuarios ya cargados |
| Los datos viven **mientras el programa está abierto** | Al cerrar, se pierden. Para un parcial está bien (el enunciado lo permite): lo importante es que la persistencia **está en la DAL** y no mezclada en la BLL o en la UI |

### Para relaciones: un `Dictionary`

Cuando hay que guardar "qué cosas van con qué otra" (por ejemplo, qué usuarios están suscriptos a cada ciudad), el profesor usa un diccionario:

```csharp
// clave: la ciudad → valor: la lista de usuarios suscriptos a esa ciudad
private static Dictionary<Ciudad, List<Usuario>> suscripciones = new Dictionary<Ciudad, List<Usuario>>();

suscripciones.Add(ciudad, new List<Usuario>());   // al agregar la ciudad, arranca sin suscriptos
suscripciones[ciudad].Add(usuario);               // suscribir
suscripciones[ciudad].Remove(usuario);            // desuscribir
List<Usuario> suscriptos = suscripciones[ciudad]; // a quién notificar
```

Ver [soluciones/01-Observer-Clima/DAL/MemoryRepository.cs](../../soluciones/01-Observer-Clima/DAL/MemoryRepository.cs).

---

## 3. El mismo repositorio en SQL Server

### Paso 1: crear la base y la tabla

En SQL Server Management Studio: *Nueva consulta*.

```sql
CREATE DATABASE Login;
GO
USE Login;

CREATE TABLE Usuario (
    Id       INT IDENTITY PRIMARY KEY,      -- se numera solo
    Nombre   VARCHAR(50)  NOT NULL UNIQUE,  -- UNIQUE: no se repite (el control de duplicados lo hace la BD)
    Password VARCHAR(100) NOT NULL
);

INSERT INTO Usuario (Nombre, Password) VALUES ('admin', '123');
INSERT INTO Usuario (Nombre, Password) VALUES ('vendedor', '123');
```

**Equivalencias con la versión en memoria:**

| En memoria | En SQL |
|---|---|
| `List<Usuario> usuarios` | la tabla `Usuario` |
| un objeto `Usuario` de la lista | una **fila** |
| una propiedad (`Nombre`) | una **columna** |
| el constructor `static` con los datos de prueba | los `INSERT` del script |
| el `foreach` que controla duplicados | `UNIQUE` (la BD rechaza el repetido) |
| `usuarios.Add(...)` | `INSERT` |
| el `foreach` que busca | `SELECT ... WHERE` |
| `usuarios.Remove(...)` | `DELETE` |

### Paso 2: la cadena de conexión

Dice **a qué servidor y a qué base** conectarse. En el `App.config` del proyecto **UI** (el que se ejecuta):

```xml
<configuration>
  <connectionStrings>
    <add name="Login"
         connectionString="Data Source=.;Initial Catalog=Login;Integrated Security=True" />
  </connectionStrings>
</configuration>
```

- `Data Source=.` → el SQL Server de tu propia PC (si tenés SQL Express: `.\SQLEXPRESS`).
- `Initial Catalog=Login` → el nombre de la base.
- `Integrated Security=True` → entra con tu usuario de Windows (sin clave).

Para leerla desde la DAL: *Agregar → Referencia… → Ensamblados →* tildá **System.Configuration**.

### Paso 3: el repositorio con ADO.NET

Se usan 4 objetos de `System.Data.SqlClient` (ya viene en .NET Framework):

| Objeto | Para qué |
|---|---|
| `SqlConnection` | La conexión a la base (se abre con `Open()`) |
| `SqlCommand` | La consulta SQL que se ejecuta |
| `cmd.Parameters.AddWithValue("@x", valor)` | Pasar valores a la consulta **sin concatenar** (evita la inyección SQL) |
| `SqlDataReader` | Recorrer las filas que devuelve un `SELECT` |

```csharp
using Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace DAL
{
    public static class UsuarioRepository
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["Login"].ConnectionString;

        public static void Agregar(Usuario usuario)
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(
                    "INSERT INTO Usuario (Nombre, Password) VALUES (@nombre, @password)", conexion);
                comando.Parameters.AddWithValue("@nombre", usuario.Nombre);
                comando.Parameters.AddWithValue("@password", usuario.Password);

                conexion.Open();
                comando.ExecuteNonQuery();      // para INSERT, UPDATE y DELETE
            }
        }

        public static Usuario BuscarPorNombre(string nombre)
        {
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(
                    "SELECT Nombre, Password FROM Usuario WHERE Nombre = @nombre", conexion);
                comando.Parameters.AddWithValue("@nombre", nombre);

                conexion.Open();
                SqlDataReader lector = comando.ExecuteReader();   // para SELECT

                if (lector.Read())              // ¿hay una fila?
                {
                    Usuario usuario = new Usuario();
                    usuario.Nombre = lector["Nombre"].ToString();
                    usuario.Password = lector["Password"].ToString();
                    return usuario;
                }
                return null;                    // no existe
            }
        }

        public static List<Usuario> ObtenerTodos()
        {
            List<Usuario> usuarios = new List<Usuario>();

            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand("SELECT Nombre, Password FROM Usuario", conexion);
                conexion.Open();
                SqlDataReader lector = comando.ExecuteReader();

                while (lector.Read())           // una vuelta por cada fila
                {
                    Usuario usuario = new Usuario();
                    usuario.Nombre = lector["Nombre"].ToString();
                    usuario.Password = lector["Password"].ToString();
                    usuarios.Add(usuario);
                }
            }
            return usuarios;
        }
    }
}
```

**Lo importante:** los métodos se llaman **igual** y reciben y devuelven **lo mismo** que en la versión en memoria. Por eso `LoginService` (BLL) **no cambia ni una línea**: sigue llamando a `UsuarioRepository.BuscarPorNombre(nombre)`.

**Qué hace cada cosa:**
- `using (SqlConnection ...)` cierra la conexión sola al terminar, aunque haya un error.
- `@nombre` es un **parámetro**. Nunca armes la consulta concatenando (`"... WHERE Nombre = '" + nombre + "'"`): si alguien escribe `' OR 1=1 --` en el usuario, entra sin clave (**inyección SQL**).
- `ExecuteNonQuery()` es para lo que **modifica** (INSERT, UPDATE, DELETE). `ExecuteReader()` es para lo que **lee** (SELECT).
- `lector.Read()` avanza a la próxima fila y devuelve `false` cuando no hay más.

### Paso 4 (si te lo piden): los perfiles del Composite en SQL

Los permisos son un **árbol** (familias dentro de familias), así que se guardan con una tabla de permisos y una tabla que dice **quién está dentro de quién**:

```sql
CREATE TABLE Permiso (
    Id        INT IDENTITY PRIMARY KEY,
    Nombre    VARCHAR(100) NOT NULL,
    EsFamilia BIT NOT NULL              -- 1 = Familia (compuesta), 0 = Patente (simple)
);

CREATE TABLE Permiso_Hijo (             -- qué contiene cada familia
    IdPadre INT REFERENCES Permiso(Id),
    IdHijo  INT REFERENCES Permiso(Id)
);

CREATE TABLE Usuario_Permiso (          -- qué perfiles tiene cada usuario
    IdUsuario INT REFERENCES Usuario(Id),
    IdPermiso INT REFERENCES Permiso(Id)
);
```

Para leerlo se usa la **misma recursión** que en el menú:

```csharp
// Arma un Componente a partir de su Id: si es familia, busca sus hijos y repite con cada uno
private static Componente CargarPermiso(int idPermiso, SqlConnection conexion)
{
    SqlCommand comando = new SqlCommand("SELECT Nombre, EsFamilia FROM Permiso WHERE Id = @id", conexion);
    comando.Parameters.AddWithValue("@id", idPermiso);

    string nombre;
    bool esFamilia;
    using (SqlDataReader lector = comando.ExecuteReader())
    {
        lector.Read();
        nombre = lector["Nombre"].ToString();
        esFamilia = (bool)lector["EsFamilia"];
    }

    if (!esFamilia)
        return new Patente(nombre);

    Familia familia = new Familia(nombre);
    foreach (int idHijo in ObtenerIdsHijos(idPermiso, conexion))   // SELECT IdHijo FROM Permiso_Hijo WHERE IdPadre = @id
    {
        familia.Agregar(CargarPermiso(idHijo, conexion));          // recursión
    }
    return familia;
}
```

Y en `BuscarPorNombre`, después de leer el usuario, se buscan sus Id en `Usuario_Permiso` y se llama a `CargarPermiso` por cada uno para llenar `usuario.Perfiles`.

> En el parcial de la foto **alcanza con memoria** ("la persistencia puede hacerse en memoria"). Si te sobra tiempo o te lo piden, mostrá el script SQL y explicá estas tablas: suma puntos en "persistencia" aunque no lo conectes.

---

## 4. Si piden poder elegir: memoria **o** SQL (DAO + Factory)

El ejercicio de motivación de clase pide *"un modelo de Repositorio (Patrón DAO + Factory)… Repository-Sql Server o Repository-Memory"*. Es decir, que el sistema pueda usar **cualquiera de los dos**. Se arma así:

**1) Una interfaz con los métodos del repositorio** (lo que tienen en común):
```csharp
public interface IUsuarioRepository
{
    void Agregar(Usuario usuario);
    Usuario BuscarPorNombre(string nombre);
}
```

**2) Dos clases que la implementan** (sin `static`, porque una clase static no puede implementar una interfaz):
```csharp
public class UsuarioRepositoryMemoria : IUsuarioRepository
{
    private static List<Usuario> usuarios = new List<Usuario>();   // la lista sigue siendo static
    public void Agregar(Usuario usuario) { usuarios.Add(usuario); }
    public Usuario BuscarPorNombre(string nombre) { /* foreach como antes */ }
}

public class UsuarioRepositorySql : IUsuarioRepository
{
    public void Agregar(Usuario usuario) { /* INSERT como antes */ }
    public Usuario BuscarPorNombre(string nombre) { /* SELECT como antes */ }
}
```

**3) Una Factory que decide cuál crear:**
```csharp
public enum TipoRepositorio { Memoria, Sql }

public static class RepositoryFactory
{
    public static IUsuarioRepository CrearUsuarioRepository(TipoRepositorio tipo)
    {
        if (tipo == TipoRepositorio.Sql)
            return new UsuarioRepositorySql();
        return new UsuarioRepositoryMemoria();
    }
}
```

**4) La BLL pide el repositorio a la Factory y usa la interfaz:**
```csharp
public static class LoginService
{
    private static IUsuarioRepository repositorio = RepositoryFactory.CrearUsuarioRepository(TipoRepositorio.Memoria);

    public static void Login(string nombre, string password)
    {
        Usuario usuario = repositorio.BuscarPorNombre(nombre);   // no sabe si es memoria o SQL
        // ...
    }
}
```

Para pasar a SQL se cambia **una sola palabra** (`TipoRepositorio.Sql`). Es lo mismo que hace la `LoggerFactory` del [Logger](../../soluciones/02-Logger-Decorator-Factory-Adapter/BLL/LoggerFactory.cs), que elige entre memoria y archivo.

---

## 5. Qué decir en el examen (en 30 segundos)

> "La persistencia está en la capa DAL, en un repositorio. Lo hice en memoria con una lista `static`, que es una sola para todo el programa, y un constructor `static` que carga los datos de prueba. Los datos duran mientras el programa está abierto. Si fuera SQL Server, el repositorio tendría los mismos métodos, pero por dentro usaría `SqlConnection` y `SqlCommand` con parámetros: INSERT para agregar y SELECT para buscar. Como los métodos son los mismos, la BLL no cambia."

### Autoevaluación
1. ¿Por qué la lista del repositorio en memoria es `static`?
2. ¿Qué pasa con los datos cuando cerrás el programa en cada versión?
3. ¿Para qué sirven los parámetros `@nombre`? ¿Qué ataque evitan?
4. ¿Cuándo se usa `ExecuteNonQuery` y cuándo `ExecuteReader`?
5. ¿Qué tendrías que cambiar en la BLL para pasar de memoria a SQL? (Respuesta: nada.)
