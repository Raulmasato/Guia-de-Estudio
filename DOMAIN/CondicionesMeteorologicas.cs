using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN
{
    public class CondicionesMeteorologicas
    {
        public string Condicion { get; private set; }
        public string Nombre { get; private set; }
        public CondicionesMeteorologicas(string nombre, string condicion)
        {
            Condicion = condicion;
            Nombre = nombre;
        }
    }
}
