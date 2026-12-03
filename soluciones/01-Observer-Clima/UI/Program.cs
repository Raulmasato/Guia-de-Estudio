using System;
using Domain;
using BLL;

namespace UI
{
    // La UI referencia BLL y Domain. NUNCA DAL.
    // Este Program es la DEMO para mostrar en el examen: cada CASO es un caso de prueba,
    // con lo que se espera y lo que realmente pasa.
    internal class Program
    {
        private static readonly CiudadBLL Ciudades = new CiudadBLL();
        private static readonly UsuarioBLL Usuarios = new UsuarioBLL();

        private static void Main(string[] args)
        {
            Caso("1. Registrar 2 ciudades y 2 usuarios", "se registran sin error", () =>
            {
                Ciudades.Registrar("Buenos Aires");
                Ciudades.Registrar("New York");
                Usuarios.Registrar("Juan");
                Usuarios.Registrar("Maria");
                Console.WriteLine("   Ciudades registradas: " + Ciudades.ObtenerTodas().Count);
            });

            Caso("2. Registrar una ciudad repetida", "error de regla de negocio", () =>
                Ciudades.Registrar("buenos aires"));

            Caso("3. Suscripciones: Juan → NY y BA; Maria → BA. Llega clima de NY",
                 "Juan recibe 1 notificación, Maria 0", () =>
            {
                Usuarios.Suscribir("Juan", "New York");
                Usuarios.Suscribir("Juan", "Buenos Aires");
                Usuarios.Suscribir("Maria", "Buenos Aires");
                Ciudades.ReportarClima("New York", "Nublado", 8);
                MostrarCantidades();
            });

            Caso("4. Llega clima de Buenos Aires", "Juan 2 notificaciones, Maria 1", () =>
            {
                Ciudades.ReportarClima("Buenos Aires", "Soleado", 27);
                MostrarCantidades();
            });

            Caso("5. Juan se desuscribe de BA y llega otro clima de BA",
                 "Juan sigue con 2, Maria pasa a 2", () =>
            {
                Usuarios.Desuscribir("Juan", "Buenos Aires");
                Ciudades.ReportarClima("Buenos Aires", "Tormenta", 19);
                MostrarCantidades();
            });

            Caso("6. El sujeto guarda su estado", "el clima actual de BA es Tormenta", () =>
                Console.WriteLine("   Clima actual de BA: " + Ciudades.Obtener("Buenos Aires").CondicionActual));

            Caso("7. Suscribir a Maria otra vez a BA", "error: ya está suscripta", () =>
                Usuarios.Suscribir("Maria", "Buenos Aires"));

            Caso("8. Reportar 99 °C", "error: temperatura fuera de rango", () =>
                Ciudades.ReportarClima("New York", "Calor", 99));

            Caso("9. Detalle de notificaciones", "Juan: NY Nublado + BA Soleado | Maria: BA Soleado + BA Tormenta", () =>
            {
                MostrarNotificaciones("Juan");
                MostrarNotificaciones("Maria");
            });

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        /// <summary>Ejecuta un caso de prueba: muestra lo esperado y lo que pasó (incluidos los errores de negocio).</summary>
        private static void Caso(string titulo, string esperado, Action accion)
        {
            Console.WriteLine();
            Console.WriteLine("CASO " + titulo);
            Console.WriteLine("   Esperado: " + esperado);
            try
            {
                accion();
                Console.WriteLine("   Resultado: OK");
            }
            catch (ReglaDeNegocioException ex)
            {
                Console.WriteLine("   Resultado: regla de negocio → " + ex.Message);
            }
        }

        private static void MostrarCantidades()
        {
            Console.WriteLine("   Juan: " + Usuarios.ObtenerNotificaciones("Juan").Count
                              + " | Maria: " + Usuarios.ObtenerNotificaciones("Maria").Count);
        }

        private static void MostrarNotificaciones(string nombre)
        {
            Console.WriteLine("   " + nombre + ":");
            foreach (CondicionMeteorologica c in Usuarios.ObtenerNotificaciones(nombre))
            {
                Console.WriteLine("     - " + c);
            }
        }
    }
}
