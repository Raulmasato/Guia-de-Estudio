using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // PATRÓN COMPOSITE - HOJA
    // Funcionalidad SIMPLE (atómica): una opción de menú. No tiene hijos.
    public class Patente : Componente
    {
        public Patente(string nombre)
        {
            Nombre = nombre;
        }

        public override void Agregar(Componente componente)
        {
            throw new Exception("Una patente no puede contener otras funcionalidades");
        }

        public override List<Componente> ObtenerHijos()
        {
            return new List<Componente>();
        }
    }
}
