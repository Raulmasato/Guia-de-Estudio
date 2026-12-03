using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Sucursal
    {
        public string Nombre { get; set; }

        public List<Stock> Stocks { get; set; }

        public Sucursal()
        {
            Stocks = new List<Stock>();
        }

        // Devuelve el stock de esa materia prima (si no existe, lo crea en 0)
        public Stock ObtenerStock(MateriaPrima materiaPrima)
        {
            foreach (Stock stock in Stocks)
            {
                if (stock.MateriaPrima == materiaPrima)
                    return stock;
            }

            Stock nuevo = new Stock();
            nuevo.MateriaPrima = materiaPrima;
            nuevo.Cantidad = 0;
            Stocks.Add(nuevo);
            return nuevo;
        }
    }
}
