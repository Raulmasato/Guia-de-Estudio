using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Todo lo que se puede poner en el detalle de una venta: un Plato o un producto de reventa
    public interface IVendible
    {
        string Nombre { get; }

        decimal ObtenerPrecioVenta();
    }
}
