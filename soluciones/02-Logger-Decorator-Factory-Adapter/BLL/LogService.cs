using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class LogService
    {
        private static ILogger logger;

        // Arma el logger: la Factory crea el destino y después se le ponen los decoradores pedidos
        public static void Configurar(TipoLogger tipo, bool mostrarEnConsola, bool soloImportantes)
        {
            logger = LoggerFactory.Crear(tipo);

            if (mostrarEnConsola)
                logger = new ConsolaDecorator(logger);

            if (soloImportantes)
                logger = new FiltroSeveridadDecorator(logger);
        }

        public static void Registrar(string mensaje, Severidad severidad)
        {
            // Regla de negocio
            if (string.IsNullOrEmpty(mensaje))
                throw new Exception("El mensaje es obligatorio");

            Log log = new Log();
            log.Mensaje = mensaje;
            log.Severidad = severidad;
            log.Fecha = DateTime.Now;

            logger.Store(log);
        }

        public static List<Log> ObtenerTodos()
        {
            return logger.GetAll();
        }
    }
}
