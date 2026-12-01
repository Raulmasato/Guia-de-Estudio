using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class LoggerDecorator: ILogger
    {
        protected ILogger _logger;
        public LoggerDecorator(ILogger logger)
        {
            _logger = logger;
        }

        public virtual List<Log> GetAll()
        {
            return _logger.GetAll();
        }   
        public virtual void Store(Log log)
        {
            _logger.Store(log);
        }
    }
}
