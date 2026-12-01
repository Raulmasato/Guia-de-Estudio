using System.Collections.Generic;
using System.Linq;
using BE;
using DAL;

namespace BLL
{
    /// <summary>
    /// Fachada de negocio para los logs. La UI solo conoce esta clase
    /// (y los enums de BE): no sabe que existen adapters, decoradores ni DAL.
    /// </summary>
    public class LogBLL
    {
        public const int LargoMaximo = 500;
        private readonly ILogger _logger;

        // Para la UI: elige el tipo y la Factory arma todo.
        public LogBLL(TipoLogger tipo, Severidad minima, bool mostrarEnConsola)
            : this(LoggerFactory.Crear(tipo, LoggerFactory.RutaPorDefecto, minima, mostrarEnConsola)) { }

        // Para los tests: se inyecta cualquier ILogger.
        public LogBLL(ILogger logger)
        {
            _logger = logger;
        }

        public void Registrar(string mensaje, Severidad severidad)
        {
            if (string.IsNullOrWhiteSpace(mensaje))
                throw new ReglaDeNegocioException("El mensaje del log es obligatorio.");

            if (mensaje.Length > LargoMaximo)
                throw new ReglaDeNegocioException("El mensaje supera los " + LargoMaximo + " caracteres.");

            _logger.Store(new Log(mensaje.Trim(), severidad));
        }

        public List<Log> ObtenerTodos()
        {
            return _logger.GetAll();
        }

        public List<Log> ObtenerPorSeveridad(Severidad severidad)
        {
            return _logger.GetAll().Where(l => l.Severidad == severidad).ToList();
        }
    }
}
