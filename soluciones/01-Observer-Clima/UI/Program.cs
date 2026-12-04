using BLL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    // DEMO para mostrar en el examen: cada CASO dice qué se espera y después se ve qué pasa.
    internal class Program
    {
        static void Main(string[] args)
        {
            // Datos de prueba
            Usuario juan = new Usuario();
            juan.Id = 1;
            juan.Nombre = "Juan";

            Usuario maria = new Usuario();
            maria.Id = 2;
            maria.Nombre = "Maria";

            Ciudad buenosAires = new Ciudad();
            buenosAires.Nombre = "Buenos Aires";

            Ciudad mendoza = new Ciudad();
            mendoza.Nombre = "Mendoza";

            Console.WriteLine("CASO 1: agregar 2 ciudades (esperado: se listan las 2)");
            ClimaService.AgregarCiudad(buenosAires);
            ClimaService.AgregarCiudad(mendoza);
            foreach (Ciudad ciudad in ClimaService.ObtenerCiudades())
            {
                Console.WriteLine("   " + ciudad.Nombre);
            }

            Console.WriteLine("CASO 2: agregar una ciudad repetida (esperado: error)");
            try
            {
                Ciudad repetida = new Ciudad();
                repetida.Nombre = "Mendoza";
                ClimaService.AgregarCiudad(repetida);
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }

            Console.WriteLine("CASO 3: Juan se suscribe a las 2 ciudades y Maria solo a Mendoza.");
            Console.WriteLine("        Cambia el clima de Buenos Aires (esperado: avisa solo a Juan)");
            SuscripcionService.Suscribir(juan, buenosAires);
            SuscripcionService.Suscribir(juan, mendoza);
            SuscripcionService.Suscribir(maria, mendoza);
            ClimaService.ActualizarClima(buenosAires, new Clima("Soleado", 27));

            Console.WriteLine("CASO 4: cambia el clima de Mendoza (esperado: avisa a Juan y a Maria)");
            ClimaService.ActualizarClima(mendoza, new Clima("Nublado", 15));

            Console.WriteLine("CASO 5: Juan se desuscribe de Mendoza y cambia el clima (esperado: avisa solo a Maria)");
            SuscripcionService.Desuscribir(juan, mendoza);
            ClimaService.ActualizarClima(mendoza, new Clima("Lluvia", 12));

            Console.WriteLine("CASO 6: Maria se suscribe otra vez a Mendoza (esperado: error)");
            try
            {
                SuscripcionService.Suscribir(maria, mendoza);
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }

            Console.WriteLine("CASO 7: informar 99 °C (esperado: error)");
            try
            {
                ClimaService.ActualizarClima(mendoza, new Clima("Calor", 99));
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }

            Console.WriteLine("CASO 8: la ciudad guarda su último clima (esperado: Mendoza Lluvia 12 °C)");
            Console.WriteLine("   " + mendoza.Nombre + " " + mendoza.ClimaActual.Descripcion + " " + mendoza.ClimaActual.Temperatura + " °C");

            Console.ReadKey();
        }
    }
}
