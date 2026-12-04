using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Bebidas, pan, postres comprados hechos: se COMPRAN como una materia prima
    // (tienen stock y precio de compra) y se VENDEN tal cual.
    public class ProductoReventa : MateriaPrima, IVendible
    {
        public decimal PrecioVenta { get; set; }

        public decimal ObtenerPrecioVenta()
        {
            return PrecioVenta;
        }
    }
}
