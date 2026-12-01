using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN
{
    public class Usuario : IObservador
    {
        public string Nombre { get; private set; }
        public Usuario(string nombre)
        {
            Nombre = nombre;
        }

        public void Actualizar(CondicionesMeteorologicas condicion)
        {
            Console.WriteLine($"Notificación para {Nombre}: Nueva noticia publicada - {condicion.Condicion}");
        }
    }
}
