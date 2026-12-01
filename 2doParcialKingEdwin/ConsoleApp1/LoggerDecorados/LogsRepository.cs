using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.LoggerDecorados
{
    internal class LogsRepository
    {
        private static List<Log> logs = new List<Log>();
        public static void AgregarLog(Log log)
        {
            foreach (Log item in logs)
            {
                if (item is Log)
                {
                    logs.Add(item);
                }
                return;
            }
            logs.Add(log);

        }
        public static List<Log> DevolverLogs()
        {
            return logs;
        }
        public static void Write(string clase) 
        {

        }
        public static string[] ReadAll()
        {
            return string[string.Empty];
        }
        
    
    }
}
