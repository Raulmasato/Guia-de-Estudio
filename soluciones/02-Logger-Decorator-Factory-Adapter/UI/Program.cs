using BLL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace UI
{
    // DEMO para mostrar en el examen: cada CASO dice qué se espera y después se ve qué pasa.
    internal class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("logs.txt")) File.Delete("logs.txt");   // arranca siempre igual

            Console.WriteLine("CASO 1: Factory crea un logger en MEMORIA, sin decoradores");
            Console.WriteLine("        (esperado: guarda los 3 logs y no muestra nada al guardar)");
            LogService.Configurar(TipoLogger.Memoria, false, false);
            Registrar3Logs();
            Mostrar();

            Console.WriteLine("CASO 2: mensaje vacío (esperado: error)");
            try
            {
                LogService.Registrar("", Severidad.Alta);
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }

            Console.WriteLine("CASO 3: logger de ARCHIVO (Adapter) + decorador de CONSOLA");
            Console.WriteLine("        (esperado: muestra cada log al guardarlo y después lee 3 del archivo)");
            LogService.Configurar(TipoLogger.Archivo, true, false);
            Registrar3Logs();
            Mostrar();

            Console.WriteLine("CASO 4: MEMORIA + CONSOLA + FILTRO (2 decoradores apilados)");
            Console.WriteLine("        (esperado: el log de severidad Baja no se muestra ni se guarda)");
            LogService.Configurar(TipoLogger.Memoria, true, true);
            Registrar3Logs();
            Mostrar();

            Console.ReadKey();
        }

        private static void Registrar3Logs()
        {
            LogService.Registrar("Inicio de sesión", Severidad.Baja);
            LogService.Registrar("Stock bajo de harina", Severidad.Media);
            LogService.Registrar("No se pudo conectar", Severidad.Alta);
        }

        private static void Mostrar()
        {
            Console.WriteLine("   Guardados: " + LogService.ObtenerTodos().Count);
            foreach (Log log in LogService.ObtenerTodos())
            {
                Console.WriteLine("     " + log.Fecha + " " + log.Severidad + ": " + log.Mensaje);
            }
        }
    }
}
