using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // PATRÓN DECORATOR - DECORADOR CONCRETO
    // Agrega: solo deja pasar los logs de severidad Media o Alta.
    public class FiltroSeveridadDecorator : LoggerDecorator
    {
        public FiltroSeveridadDecorator(ILogger logger) : base(logger)
        {
        }

        public override void Store(Log log)
        {
            if (log.Severidad >= Severidad.Media)
                base.Store(log);
        }
    }
}
