using System;
using System.IO;
using Domain;
using BLL;

namespace UI
{
    // DEMO para mostrar en el examen: cada CASO es un caso de prueba
    // con lo que se espera y lo que realmente pasa.
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Arranca con el archivo vacío para que el resultado sea siempre el mismo.
            if (File.Exists(LoggerFactory.RutaPorDefecto)) File.Delete(LoggerFactory.RutaPorDefecto);

            LogBLL memoria = new LogBLL(TipoLogger.Memoria, Severidad.Baja, false);
            LogBLL archivo = new LogBLL(TipoLogger.Archivo, Severidad.Baja, true);
            LogBLL sql = new LogBLL(TipoLogger.BaseDeDatos, Severidad.Media, true);

            Caso("1. Factory: logger en MEMORIA sin decoradores, se guardan 3 logs",
                 "se guardan los 3 y no se muestra nada al guardar", () =>
            {
                Registrar3(memoria);
                Mostrar(memoria);
            });

            Caso("2. Mensaje vacío", "error de regla de negocio", () =>
                memoria.Registrar("   ", Severidad.Alta));

            Caso("3. Mensaje de más de 500 caracteres", "error de regla de negocio", () =>
                memoria.Registrar(new string('x', 501), Severidad.Alta));

            Caso("4. ARCHIVO (Adapter) + decorador de CONSOLA",
                 "cada log se muestra al guardarlo (Decorator) y después se leen 3 desde el archivo (Adapter)", () =>
            {
                Registrar3(archivo);
                Console.WriteLine("   Líneas en " + LoggerFactory.RutaPorDefecto + ": "
                                  + File.ReadAllLines(LoggerFactory.RutaPorDefecto).Length);
                Mostrar(archivo);
            });

            Caso("5. BASE DE DATOS (Adapter) + CONSOLA + FILTRO severidad Media (2 decoradores apilados)",
                 "el log de severidad Baja se descarta: se muestran y guardan solo 2", () =>
            {
                Registrar3(sql);
                Mostrar(sql);
            });

            Caso("6. Consultar solo los logs de severidad Alta (en memoria)", "1 log", () =>
                Console.WriteLine("   Cantidad: " + memoria.ObtenerPorSeveridad(Severidad.Alta).Count));

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        private static void Registrar3(LogBLL logs)
        {
            logs.Registrar("Inicio de sesión", Severidad.Baja);
            logs.Registrar("Stock bajo de harina", Severidad.Media);
            logs.Registrar("No se pudo conectar | reintentando", Severidad.Alta);
        }

        private static void Mostrar(LogBLL logs)
        {
            Console.WriteLine("   Guardados (" + logs.ObtenerTodos().Count + "):");
            foreach (Log log in logs.ObtenerTodos())
            {
                Console.WriteLine("     " + log);
            }
        }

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
    }
}
