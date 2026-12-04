using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // PATRÓN COMPOSITE - COMPUESTO
    // Funcionalidad COMPUESTA: contiene patentes y/o otras familias.
    // Un perfil (Administrador, Vendedor) también es una Familia.
    public class Familia : Componente
    {
        private List<Componente> hijos = new List<Componente>();

        public Familia(string nombre)
        {
            Nombre = nombre;
        }

        public override void Agregar(Componente componente)
        {
            hijos.Add(componente);
        }

        public override List<Componente> ObtenerHijos()
        {
            return hijos;
        }
    }
}
