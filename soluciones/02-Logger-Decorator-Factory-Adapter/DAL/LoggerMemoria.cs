using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // Guarda los logs en una lista (persistencia en memoria).
    public class LoggerMemoria : ILogger
    {
        private List<Log> logs = new List<Log>();

        public void Store(Log log)
        {
            logs.Add(log);
        }

        public List<Log> GetAll()
        {
            return logs;
        }
    }
}
