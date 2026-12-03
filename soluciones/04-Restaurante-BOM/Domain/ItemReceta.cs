using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // Una línea de la BOM: "150 g de bola de lomo"
    public class ItemReceta
    {
        public MateriaPrima MateriaPrima { get; set; }

        public decimal Cantidad { get; set; }

        public UnidadMedida UnidadMedida { get; set; }

        // La cantidad en la unidad de la materia prima (150 g -> 0,15 kg)
        public decimal CantidadConvertida()
        {
            return Conversor.Convertir(Cantidad, UnidadMedida, MateriaPrima.UnidadMedida);
        }

        public decimal Costo()
        {
            return CantidadConvertida() * MateriaPrima.PrecioUnitario;
        }
    }
}
