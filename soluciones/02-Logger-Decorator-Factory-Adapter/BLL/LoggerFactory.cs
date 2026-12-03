using System;
using Domain;
using DAL;
using DAL.Externos;

namespace BLL
{
    // ============================================================
    // PATRÓN FACTORY (creacional) - "Simple Factory"
    // Centraliza el "new" de las clases concretas. Quien pide un logger
    // solo dice QUÉ quiere (TipoLogger) y recibe un ILogger, sin saber
    // si es un adapter, un decorador o qué.
    // ============================================================
    public static class LoggerFactory
    {
        // Simula "el servidor de base de datos": uno solo para toda la app.
        private static readonly MotorSqlSimulado BaseDeDatos = new MotorSqlSimulado();

        public const string RutaPorDefecto = "logs.txt";

        /// <summary>Crea solo el destino (sin decoradores).</summary>
        public static ILogger Crear(TipoLogger tipo)
        {
            return Crear(tipo, RutaPorDefecto);
        }

        public static ILogger Crear(TipoLogger tipo, string rutaArchivo)
        {
            switch (tipo)
            {
                case TipoLogger.Memoria:
                    return new LoggerMemoria();
                case TipoLogger.Archivo:
                    return new ArchivoLoggerAdapter(new ArchivoDeTexto(rutaArchivo));
                case TipoLogger.BaseDeDatos:
                    return new SqlLoggerAdapter(BaseDeDatos);
                default:
                    throw new ArgumentException("Tipo de logger no soportado: " + tipo);
            }
        }

        /// <summary>
        /// Crea el destino y lo envuelve con decoradores.
        /// El ORDEN importa: el filtro va afuera para que lo descartado ni se muestre.
        /// Resultado: Filtro( Consola( Destino ) )
        /// </summary>
        public static ILogger Crear(TipoLogger tipo, string rutaArchivo, Severidad minima, bool mostrarEnConsola)
        {
            ILogger logger = Crear(tipo, rutaArchivo);

            if (mostrarEnConsola)
                logger = new ConsolaDecorator(logger);

            if (minima > Severidad.Baja)
                logger = new FiltroSeveridadDecorator(logger, minima);

            return logger;
        }
    }
}
