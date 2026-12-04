using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class CompraService
    {
        public static void RegistrarCompra(Compra compra)
        {
            foreach (DetalleCompra detalle in compra.Detalles)
            {
                decimal actual = compra.Sucursal.ObtenerStock(detalle.MateriaPrima).Cantidad;
                StockService.CambiarStock(compra.Sucursal, detalle.MateriaPrima, actual + detalle.Cantidad, TipoMovimiento.Compra);

                // "El precio ingresado de una compra revaloriza el stock actual"
                detalle.MateriaPrima.PrecioUnitario = detalle.PrecioUnitario;
            }
        }
    }
}
