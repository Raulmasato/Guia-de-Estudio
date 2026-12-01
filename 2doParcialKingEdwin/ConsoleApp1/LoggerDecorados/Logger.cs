using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp1.Log;

namespace ConsoleApp1.LoggerDecorados
{
    internal class Logger : LoggerDecorator
    {
        
        public Logger(TipoArchivo Archivo, string path, ILogger logger) : base(logger)
        {
            

        }
        
        public override List<Log> GetAll()
        {
            Console.WriteLine("Obteniendo Logger");
            return base.GetAll();
        }

        public override void Store(Log log)
        {
            Console.WriteLine("Guardando Logger");
            base.Store(log);
        }
        public void Write(string clase)
        {
            LogsRepository.Write(clase);  
        }
        public string[] ReadAll()
        {
           return LogsRepository.ReadAll();
        }
    

        public enum TipoArchivo
        {

            SQL = 1,
            FILE = 2,


        }
    }
}

