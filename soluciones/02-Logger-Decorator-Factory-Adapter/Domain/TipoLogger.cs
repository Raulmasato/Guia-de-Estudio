using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Dónde se guardan los logs. Lo usa la Factory para saber qué crear.
    public enum TipoLogger
    {
        Memoria,
        Archivo
    }
}
