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
    // Agrega: muestra el log por consola, y después lo guarda igual que antes.
    public class ConsolaDecorator : LoggerDecorator
    {
        public ConsolaDecorator(ILogger logger) : base(logger)
        {
        }

        public override void Store(Log log)
        {
            Console.WriteLine("   [CONSOLA] " + log.Severidad + ": " + log.Mensaje);
            base.Store(log);
        }
    }
}
