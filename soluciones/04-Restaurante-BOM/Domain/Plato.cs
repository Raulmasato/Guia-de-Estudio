using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    // El plato con su BOM (lista de materiales)
    public class Plato : IVendible
    {
        public string Nombre { get; set; }

        public List<ItemReceta> Receta { get; set; }

        public Plato()
        {
            Receta = new List<ItemReceta>();
        }

        public void AgregarIngrediente(MateriaPrima materiaPrima, decimal cantidad, UnidadMedida unidad)
        {
            ItemReceta item = new ItemReceta();
            item.MateriaPrima = materiaPrima;
            item.Cantidad = cantidad;
            item.UnidadMedida = unidad;
            Receta.Add(item);
        }

        // Suma de (precio unitario x cantidad) de cada materia prima
        public decimal PrecioCostoTotal()
        {
            decimal total = 0;
            foreach (ItemReceta item in Receta)
            {
                total += item.Costo();
            }
            return total;
        }

        public decimal PrecioVentaSugerido()
        {
            return PrecioCostoTotal() * 1.7m;
        }

        public decimal ObtenerPrecioVenta()
        {
            return PrecioVentaSugerido();
        }
    }
}
