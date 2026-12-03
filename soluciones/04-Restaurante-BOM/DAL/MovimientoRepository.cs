using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // "Registrar cada movimiento en un repositorio aparte" (en memoria)
    public static class MovimientoRepository
    {
        private static List<Movimiento> movimientos = new List<Movimiento>();

        public static void Agregar(Movimiento movimiento)
        {
            movimientos.Add(movimiento);
        }

        public static List<Movimiento> ObtenerTodos()
        {
            return movimientos;
        }
    }
}
