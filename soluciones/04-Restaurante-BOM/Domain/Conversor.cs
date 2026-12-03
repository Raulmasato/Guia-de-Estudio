using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // "Tener en cuenta la conversión de unidades si la MP está en kg y la BOM en gramos"
    public static class Conversor
    {
        public static decimal Convertir(decimal cantidad, UnidadMedida desde, UnidadMedida hacia)
        {
            if (desde == hacia)
                return cantidad;

            if (desde == UnidadMedida.Gramo && hacia == UnidadMedida.Kilogramo) return cantidad / 1000;
            if (desde == UnidadMedida.Kilogramo && hacia == UnidadMedida.Gramo) return cantidad * 1000;
            if (desde == UnidadMedida.Mililitro && hacia == UnidadMedida.Litro) return cantidad / 1000;
            if (desde == UnidadMedida.Litro && hacia == UnidadMedida.Mililitro) return cantidad * 1000;

            throw new Exception("No se puede convertir " + desde + " a " + hacia);
        }
    }
}
