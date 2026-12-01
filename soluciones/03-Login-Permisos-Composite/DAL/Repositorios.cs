using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using Servicios;

namespace DAL
{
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
            return _usuarios.FirstOrDefault(u =>
                string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }

        public List<Usuario> ObtenerTodos()
        {
            return new List<Usuario>(_usuarios);
        }
    }

    /// <summary>
    /// SINGLETON con los datos de prueba ("seed"). Simula la base de datos.
    /// Para pasar a SQL Server: crear UsuarioRepositorioSql : IUsuarioRepositorio
    /// (ver docs/programacion/katas/kata-3-login-composite.md) y la BLL no cambia.
    /// </summary>
    public sealed class BaseDeDatosMemoria
    {
        private static readonly BaseDeDatosMemoria _instancia = new BaseDeDatosMemoria();

        public static BaseDeDatosMemoria Instancia
        {
            get { return _instancia; }
        }

        public IUsuarioRepositorio Usuarios { get; private set; }

        private BaseDeDatosMemoria()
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

            // --- Funcionalidades compuestas (pueden anidarse) ---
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

            // --- Usuarios ---
            Usuario admin = new Usuario(1, "admin", Encriptador.Hash("admin123"));
            admin.AsignarPermiso(perfilAdmin);

            Usuario vendedor = new Usuario(2, "vendedor", Encriptador.Hash("vende123"));
            vendedor.AsignarPermiso(perfilVendedor);

            // Usuario con DOS asignaciones: un perfil + una patente suelta
            Usuario supervisor = new Usuario(3, "supervisor", Encriptador.Hash("super123"));
            supervisor.AsignarPermiso(perfilVendedor);
            supervisor.AsignarPermiso(reportes);

            Usuarios.Agregar(admin);
            Usuarios.Agregar(vendedor);
            Usuarios.Agregar(supervisor);
        }
    }
}
