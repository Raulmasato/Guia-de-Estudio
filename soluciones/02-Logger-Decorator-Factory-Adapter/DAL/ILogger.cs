using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // Lo que tiene que saber hacer cualquier logger.
    // ADAPTER: es el "Target" (lo que el sistema espera).
    // DECORATOR: es el "Componente".
    public interface ILogger
    {
        void Store(Log log);

        List<Log> GetAll();
    }
}
