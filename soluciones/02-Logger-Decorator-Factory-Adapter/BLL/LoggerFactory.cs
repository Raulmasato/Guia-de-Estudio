using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // PATRÓN FACTORY
    // Según el tipo pedido, crea el logger que corresponde.
    // Nadie más hace "new" de los loggers concretos.
    public static class LoggerFactory
    {
        public static ILogger Crear(TipoLogger tipo)
        {
            switch (tipo)
            {
                case TipoLogger.Memoria:
                    return new LoggerMemoria();
                case TipoLogger.Archivo:
                    return new ArchivoLoggerAdapter(new ArchivoDeTexto("logs.txt"));
                default:
                    throw new Exception("Tipo de logger no soportado");
            }
        }
    }
}
