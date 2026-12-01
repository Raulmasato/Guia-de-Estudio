using System;
using BE;
using BLL;

namespace UI
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // 1) Memoria, sin decoradores
            Probar("MEMORIA", new LogBLL(TipoLogger.Memoria, Severidad.Baja, false));

            // 2) Archivo (Adapter) + consola (Decorator)
            Probar("ARCHIVO + CONSOLA", new LogBLL(TipoLogger.Archivo, Severidad.Baja, true));

            // 3) Base de datos (Adapter) + consola + filtro Media (dos Decorators apilados)
            Probar("SQL + CONSOLA + FILTRO MEDIA", new LogBLL(TipoLogger.BaseDeDatos, Severidad.Media, true));

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        private static void Probar(string titulo, LogBLL logs)
        {
            Console.WriteLine("===== " + titulo + " =====");
            try
            {
                logs.Registrar("Inicio de sesión", Severidad.Baja);
                logs.Registrar("Stock bajo de harina", Severidad.Media);
                logs.Registrar("No se pudo conectar | reintentando", Severidad.Alta);
                logs.Registrar("", Severidad.Alta);   // regla de negocio
            }
            catch (ReglaDeNegocioException ex)
            {
                Console.WriteLine("Regla de negocio: " + ex.Message);
            }

            Console.WriteLine("-- Guardados:");
            foreach (Log log in logs.ObtenerTodos())
            {
                Console.WriteLine("   " + log);
            }
            Console.WriteLine();
        }
    }
}
