using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // Persistencia en memoria (el enunciado lo permite)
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
