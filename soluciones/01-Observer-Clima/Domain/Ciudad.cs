using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Ciudad
    {
        public string Nombre { get; set; }

        // El último clima informado (el "estado" del sujeto)
        public Clima ClimaActual { get; set; }
    }
}
