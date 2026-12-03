using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // PATRÓN DECORATOR - DECORADOR (abstracto)
    // ES un ILogger y además TIENE un ILogger adentro, al que le delega el trabajo.
    public abstract class LoggerDecorator : ILogger
    {
        protected ILogger logger;

        public LoggerDecorator(ILogger logger)
        {
            this.logger = logger;
        }

        public virtual void Store(Log log)
        {
            logger.Store(log);
        }

        public virtual List<Log> GetAll()
        {
            return logger.GetAll();
        }
    }
}
