using System;
using BE;
using BLL;

namespace UI
{
    // La UI referencia BLL y BE. NUNCA DAL.
    internal class Program
    {
        private static void Main(string[] args)
        {
            CiudadBLL ciudades = new CiudadBLL();
            UsuarioBLL usuarios = new UsuarioBLL();

            try
            {
                ciudades.Registrar("Buenos Aires");
                ciudades.Registrar("New York");
                usuarios.Registrar("Juan");
                usuarios.Registrar("Maria");

                usuarios.Suscribir("Juan", "New York");
                usuarios.Suscribir("Juan", "Buenos Aires");
                usuarios.Suscribir("Maria", "Buenos Aires");

                ciudades.ReportarClima("New York", "Nublado", 8);
                ciudades.ReportarClima("Buenos Aires", "Soleado", 27);

                usuarios.Desuscribir("Juan", "Buenos Aires");
                ciudades.ReportarClima("Buenos Aires", "Tormenta", 19);

                Mostrar(usuarios, "Juan");    // NY nublado + BA soleado
                Mostrar(usuarios, "Maria");   // BA soleado + BA tormenta

                usuarios.Suscribir("Maria", "Buenos Aires");   // regla de negocio: ya suscripta
            }
            catch (ReglaDeNegocioException ex)
            {
                Console.WriteLine("Regla de negocio: " + ex.Message);
            }

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        private static void Mostrar(UsuarioBLL usuarios, string nombre)
        {
            Console.WriteLine("Notificaciones de " + nombre + ":");
            foreach (CondicionMeteorologica c in usuarios.ObtenerNotificaciones(nombre))
            {
                Console.WriteLine("  - " + c);
            }
        }
    }
}
