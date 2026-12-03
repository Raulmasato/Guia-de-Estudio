using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // PATRÓN COMPOSITE - COMPONENTE
    // Lo común a las funcionalidades simples (Patente) y compuestas (Familia).
    public abstract class Componente
    {
        public string Nombre { get; set; }

        public abstract void Agregar(Componente componente);

        public abstract List<Componente> ObtenerHijos();
    }
}
