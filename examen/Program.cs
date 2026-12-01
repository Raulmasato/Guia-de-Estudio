
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN;
using BLL;
namespace Patrones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("EXAMEN");
            Observer();
        }

        public static void Observer()
        {   

            // Crear revistas
            Ciudad NewYork = new Ciudad("New York");
            Ciudad BuenosAires = new Ciudad("Buenos Aires");
            // Crear suscriptores
            Usuario suscriptor1 = new Usuario("Juan");
            Usuario suscriptor2 = new Usuario("Maria");
            // Suscribir usuarios a revistas
            NewYork.Suscribir(suscriptor1);
            BuenosAires.Suscribir(suscriptor2);
            BuenosAires.Suscribir(suscriptor1); 
            NewYork.ActualizarCondicion("Nubes", "Nubleado");
            BuenosAires.ActualizarCondicion("Sol","Soleado");
        }
    }
}