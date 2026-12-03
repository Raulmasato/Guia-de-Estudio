using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // PATRÓN OBSERVER - OBSERVADOR
    // Todo el que quiera enterarse de los cambios de clima implementa esta interfaz.
    public interface IObserver
    {
        void Actualizar(Ciudad ciudad, Clima clima);
    }
}
