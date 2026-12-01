using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Log(string mensaje, Enum Severity)
    {
        private  Enum severity = Severity;

       

        public string message { get; set; } = mensaje;
        public Enum Severity1 { get => severity; set => severity = value; }

        public enum Severity
        {
            Baja = 1,
            Media = 2,
            Alta = 3,
        }
    }
}
