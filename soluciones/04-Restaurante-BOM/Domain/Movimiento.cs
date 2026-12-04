using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public enum TipoMovimiento
    {
        Compra,
        Venta,
        Ajuste
    }

    // Punto 5: cada cambio de stock de una materia prima
    public class Movimiento
    {
        public DateTime Fecha { get; set; }

        public TipoMovimiento Accion { get; set; }

        public Sucursal Sucursal { get; set; }

        public MateriaPrima MateriaPrima { get; set; }

        public decimal CantidadAnterior { get; set; }

        public decimal CantidadActual { get; set; }
    }
}
