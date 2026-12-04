using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Compra
    {
        public DateTime Fecha { get; set; }

        public Proveedor Proveedor { get; set; }

        public Sucursal Sucursal { get; set; }

        public decimal MontoFactura { get; set; }   // monto total de la factura abonada

        public List<DetalleCompra> Detalles { get; set; }

        public Compra()
        {
            Detalles = new List<DetalleCompra>();
        }
    }

    public class DetalleCompra
    {
        public MateriaPrima MateriaPrima { get; set; }   // también puede ser un ProductoReventa

        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }
}
