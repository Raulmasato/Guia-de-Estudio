
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN
{
    public interface IObservador
    {
        void Actualizar(CondicionesMeteorologicas condicion);
        
    }
}
