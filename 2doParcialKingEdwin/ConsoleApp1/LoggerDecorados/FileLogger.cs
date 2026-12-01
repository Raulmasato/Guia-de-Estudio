using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.LoggerDecorados
{
    internal class FileLogger : LoggerDecorator
    {
        public FileLogger(ILogger logger) : base(logger) { }
        public override List<Log> GetAll()
        {
            throw new NotImplementedException();
        }

        public override void Store(Log log)
        {
            throw new NotImplementedException();
        }
    }
}
