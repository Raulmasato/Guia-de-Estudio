using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Clima
    {
        public string Descripcion { get; set; }

        public int Temperatura { get; set; }

        public DateTime Fecha { get; set; }

        public Clima(string descripcion, int temperatura)
        {
            Descripcion = descripcion;
            Temperatura = temperatura;
            Fecha = DateTime.Now;
        }
    }
}
