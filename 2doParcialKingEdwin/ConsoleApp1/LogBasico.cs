using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.LoggerDecorados;
using System.Reflection;

namespace ConsoleApp1
{
    internal class LogBasico : ILogger
    {
        
       

        public List<Log> GetAll()
        {
           return LogsRepository.DevolverLogs();
        }

        public void Store(Log log)
        {
           LogsRepository.AgregarLog(log);
        }
    }
}
