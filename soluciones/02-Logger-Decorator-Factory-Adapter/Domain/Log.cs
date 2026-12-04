using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Log
    {
        public string Mensaje { get; set; }

        public Severidad Severidad { get; set; }

        public DateTime Fecha { get; set; }
    }
}
