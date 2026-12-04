using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Venta
    {
        public DateTime Fecha { get; set; }

        public Cliente Cliente { get; set; }

        public Sucursal Sucursal { get; set; }

        public List<DetalleVenta> Detalles { get; set; }

        public Venta()
        {
            Detalles = new List<DetalleVenta>();
        }

        public decimal Total()   // sin impuestos
        {
            decimal total = 0;
            foreach (DetalleVenta detalle in Detalles)
            {
                total += detalle.Item.ObtenerPrecioVenta() * detalle.Cantidad;
            }
            return total;
        }
    }

    public class DetalleVenta
    {
        public IVendible Item { get; set; }   // un Plato o un ProductoReventa

        public int Cantidad { get; set; }
    }
}
