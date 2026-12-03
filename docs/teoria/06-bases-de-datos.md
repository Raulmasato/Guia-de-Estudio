# Teoría 6 · Bases de datos (lo necesario para la materia)

> La consigna de la foto dice: *"Persistir la información de los usuarios y su perfil en una base de datos"* (aunque aclara que *"la persistencia puede hacerse en memoria"*). Tenés que saber diseñar las tablas y escribir el repositorio con ADO.NET.

## 1. Conceptos

- **Modelo relacional**: los datos se guardan en **tablas** (relaciones) con **filas** (registros) y **columnas** (atributos).
- **Clave primaria (PK)**: identifica una fila de forma única. **Clave foránea (FK)**: referencia la PK de otra tabla y mantiene la **integridad referencial**.
- **Cardinalidad**: 1 a 1, 1 a N (FK del lado N) y **N a N** (siempre con una **tabla intermedia**).
- **Normalización**:
  - **1FN**: valores atómicos, sin grupos repetidos.
  - **2FN**: 1FN y cada atributo depende de **toda** la PK.
  - **3FN**: 2FN y sin dependencias transitivas (un atributo no clave no depende de otro atributo no clave).
- **Transacción (ACID)**: Atomicidad (todo o nada), Consistencia, Aislamiento, Durabilidad. Ejemplo: registrar una venta y descontar el stock tiene que ser **atómico**.
- **SQL**: DDL (`CREATE`, `ALTER`, `DROP`) y DML (`SELECT`, `INSERT`, `UPDATE`, `DELETE`).

## 2. Composite en una base de datos (usuarios y perfiles)

El árbol de permisos se guarda con una **tabla autorreferenciada N a N**:

```sql
CREATE TABLE Permiso (
    Id      INT IDENTITY PRIMARY KEY,
    Nombre  VARCHAR(100) NOT NULL,
    Codigo  VARCHAR(50)  NULL,        -- solo las patentes (hojas) tienen código
    EsFamilia BIT NOT NULL
);

-- Qué componentes contiene cada familia (relación padre-hijo, N a N)
CREATE TABLE Permiso_Permiso (
    IdPadre INT NOT NULL REFERENCES Permiso(Id),
    IdHijo  INT NOT NULL REFERENCES Permiso(Id),
    PRIMARY KEY (IdPadre, IdHijo)
);

CREATE TABLE Usuario (
    Id            INT IDENTITY PRIMARY KEY,
    NombreUsuario VARCHAR(50)  NOT NULL UNIQUE,
    Password      VARCHAR(100) NOT NULL      -- en un sistema real se guarda el hash, no la clave
);

-- Perfiles o patentes asignados a cada usuario (N a N)
CREATE TABLE Usuario_Permiso (
    IdUsuario INT NOT NULL REFERENCES Usuario(Id),
    IdPermiso INT NOT NULL REFERENCES Permiso(Id),
    PRIMARY KEY (IdUsuario, IdPermiso)
);
```

```mermaid
erDiagram
    USUARIO ||--o{ USUARIO_PERMISO : tiene
    PERMISO ||--o{ USUARIO_PERMISO : "asignado en"
    PERMISO ||--o{ PERMISO_PERMISO : "es padre en"
    PERMISO ||--o{ PERMISO_PERMISO : "es hijo en"
```

Para armar el árbol en C#: se leen todos los permisos, se crea un `Patente` o una `Familia` según `EsFamilia`, y se recorre `Permiso_Permiso` llamando a `padre.Agregar(hijo)`.

## 3. ADO.NET (cómo se ve un repositorio SQL)

> Explicación paso a paso, comparada con la versión en memoria: [El repositorio: en memoria y en SQL Server](../programacion/04-repositorio-memoria-y-sql.md).

En .NET Framework, `System.Data.SqlClient` ya viene incluido (Agregar referencia → System.Data).

```csharp
using System.Data.SqlClient;

public static class UsuarioRepositorySql      // mismos métodos que el UsuarioRepository de memoria
{
    private static string cadena = "Data Source=.;Initial Catalog=Login;Integrated Security=True";

    public static Usuario BuscarPorNombre(string nombre)
    {
        using (SqlConnection cn = new SqlConnection(cadena))
        using (SqlCommand cmd = new SqlCommand(
            "SELECT NombreUsuario, Password FROM Usuario WHERE NombreUsuario = @nombre", cn))
        {
            cmd.Parameters.AddWithValue("@nombre", nombre);   // parámetros: evitan inyección SQL
            cn.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (!dr.Read()) return null;
                Usuario usuario = new Usuario();
                usuario.Nombre = dr.GetString(0);
                usuario.Password = dr.GetString(1);
                return usuario;   // después se cargan sus perfiles con otra consulta a Usuario_Permiso
            }
        }
    }

    public static void Agregar(Usuario u)
    {
        using (SqlConnection cn = new SqlConnection(cadena))
        using (SqlCommand cmd = new SqlCommand(
            "INSERT INTO Usuario (NombreUsuario, Password) VALUES (@n, @p)", cn))
        {
            cmd.Parameters.AddWithValue("@n", u.Nombre);
            cmd.Parameters.AddWithValue("@p", u.Password);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
```

Puntos que suman en un examen:
- **`using`** para cerrar la conexión siempre, incluso si hay una excepción.
- **Parámetros** (`@nombre`), **nunca** concatenar strings: así se evita la **inyección SQL**.
- La cadena de conexión va en **`App.config`** (`<connectionStrings>`) y se lee con `ConfigurationManager.ConnectionStrings["Main"].ConnectionString` (hay que referenciar `System.Configuration`).
- `ExecuteReader` (SELECT), `ExecuteNonQuery` (INSERT, UPDATE, DELETE), `ExecuteScalar` (un solo valor, por ejemplo `SELECT SCOPE_IDENTITY()`).
- Como tiene **los mismos métodos** que el repositorio en memoria, pasar a SQL solo cambia la DAL: la BLL sigue llamando a `BuscarPorNombre`. Es la razón de ser de la DAL. (Con una **interfaz** `IUsuarioRepository` que implementen los dos, el cambio es todavía más limpio.)

## 4. Tablas del Tema 1 (restaurantes): ejercicio

Pasá el [diagrama de clases del restaurante](../diagramas/02-ejercicio-restaurantes.md) a tablas. Ayuda: `Sucursal`, `Categoria`, `MateriaPrima` (con `EsReventa` y `PrecioVenta` nulo), `Stock (IdSucursal, IdMateriaPrima, Cantidad)` con PK compuesta, `Plato`, `ItemReceta (IdPlato, IdMateriaPrima, Cantidad, UnidadMedida)`, `Proveedor`, `Compra`, `DetalleCompra`, `Cliente`, `Venta`, `DetalleVenta (IdVenta, IdPlato NULL, IdProducto NULL, ...)` y `Movimiento`.
