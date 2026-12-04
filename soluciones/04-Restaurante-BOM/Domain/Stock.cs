using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Cuánto hay de UNA materia prima en UNA sucursal
    public class Stock
    {
        public MateriaPrima MateriaPrima { get; set; }

        public decimal Cantidad { get; set; }
    }
}
