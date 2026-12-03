using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // PATRÓN OBSERVER - OBSERVADOR CONCRETO
    public class Usuario : IObserver
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public void Actualizar(Ciudad ciudad, Clima clima)
        {
            Console.WriteLine($"   -> Soy {Nombre} y me llegó: {ciudad.Nombre} {clima.Descripcion} {clima.Temperatura} °C");
        }
    }
}
