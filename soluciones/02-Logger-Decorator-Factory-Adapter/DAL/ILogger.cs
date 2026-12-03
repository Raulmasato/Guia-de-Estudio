using System.Collections.Generic;
using Domain;

namespace DAL
{
    /// <summary>
    /// "Target" del Adapter y "Componente" del Decorator.
    /// Todo lo que guarde logs (destinos y decoradores) implementa esta interfaz.
    /// </summary>
    public interface ILogger
    {
        void Store(Log log);
        List<Log> GetAll();
    }

    /// <summary>Componente concreto más simple: guarda en una lista.</summary>
    public class LoggerMemoria : ILogger
    {
        private readonly List<Log> _logs = new List<Log>();

        public void Store(Log log)
        {
            _logs.Add(log);
        }

        public List<Log> GetAll()
        {
            return new List<Log>(_logs);
        }
    }
}
