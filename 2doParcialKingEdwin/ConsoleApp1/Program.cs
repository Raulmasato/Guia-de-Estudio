
using ConsoleApp1.LoggerDecorados;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using static ConsoleApp1.Log;
namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logs = new LogBasico();
            Log log = new Log("Prueba",Severity.Alta);
            //Console.WriteLine(log.message);
            logs.Store(log);
            logs.GetAll();
            foreach (var item in logs.GetAll())
            {
                Console.WriteLine(item.message + Convert.ToString(item.Severity1));
            }

        }
    }
}