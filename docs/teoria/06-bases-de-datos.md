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
    PasswordHash  CHAR(64)     NOT NULL      -- SHA-256 en hexadecimal; NUNCA la clave en texto plano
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

En .NET Framework, `System.Data.SqlClient` ya viene incluido (Agregar referencia → System.Data).

```csharp
using System.Data.SqlClient;

public class UsuarioRepositorioSql : IUsuarioRepositorio      // misma interfaz que el de memoria
{
    private readonly string _cadena;
    public UsuarioRepositorioSql(string cadenaConexion) { _cadena = cadenaConexion; }

    public Usuario BuscarPorNombre(string nombreUsuario)
    {
        using (SqlConnection cn = new SqlConnection(_cadena))
        using (SqlCommand cmd = new SqlCommand(
            "SELECT Id, NombreUsuario, PasswordHash FROM Usuario WHERE NombreUsuario = @nombre", cn))
        {
            cmd.Parameters.AddWithValue("@nombre", nombreUsuario);   // parámetros: evitan inyección SQL
            cn.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                if (!dr.Read()) return null;
                return new Usuario(dr.GetInt32(0), dr.GetString(1), dr.GetString(2));
            }
        }
    }

    public void Agregar(Usuario u)
    {
        using (SqlConnection cn = new SqlConnection(_cadena))
        using (SqlCommand cmd = new SqlCommand(
            "INSERT INTO Usuario (NombreUsuario, PasswordHash) VALUES (@n, @h)", cn))
        {
            cmd.Parameters.AddWithValue("@n", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@h", u.PasswordHash);
            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public List<Usuario> ObtenerTodos() { /* SELECT + while (dr.Read()) */ throw new NotImplementedException(); }
}
```

Puntos que suman en un examen:
- **`using`** para cerrar la conexión siempre, incluso si hay una excepción.
- **Parámetros** (`@nombre`), **nunca** concatenar strings: así se evita la **inyección SQL**.
- La cadena de conexión va en **`App.config`** (`<connectionStrings>`) y se lee con `ConfigurationManager.ConnectionStrings["Main"].ConnectionString` (hay que referenciar `System.Configuration`).
- `ExecuteReader` (SELECT), `ExecuteNonQuery` (INSERT, UPDATE, DELETE), `ExecuteScalar` (un solo valor, por ejemplo `SELECT SCOPE_IDENTITY()`).
- Como implementa **la misma interfaz**, cambiar de memoria a SQL **no toca la BLL**. Es la razón de ser de la DAL.

## 4. Tablas del Tema 1 (restaurantes): ejercicio

Pasá el [diagrama de clases del restaurante](../diagramas/02-ejercicio-restaurantes.md) a tablas. Ayuda: `Sucursal`, `Categoria`, `MateriaPrima` (con `EsReventa` y `PrecioVenta` nulo), `Stock (IdSucursal, IdMateriaPrima, Cantidad)` con PK compuesta, `Plato`, `ItemReceta (IdPlato, IdMateriaPrima, Cantidad, UnidadMedida)`, `Proveedor`, `Compra`, `DetalleCompra`, `Cliente`, `Venta`, `DetalleVenta (IdVenta, IdPlato NULL, IdProducto NULL, ...)` y `Movimiento`.
