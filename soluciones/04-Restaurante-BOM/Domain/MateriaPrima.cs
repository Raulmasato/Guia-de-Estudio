using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class MateriaPrima
    {
        public string Nombre { get; set; }

        public Categoria Categoria { get; set; }

        public UnidadMedida UnidadMedida { get; set; }

        public decimal PuntoPedido { get; set; }

        // Precio por cada 1 unidad de su U.M. (ej: $ por kg)
        public decimal PrecioUnitario { get; set; }
    }
}
