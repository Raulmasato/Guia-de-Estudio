using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class StockService
    {
        // Todo cambio de stock pasa por acá: así siempre queda registrado el movimiento
        public static void CambiarStock(Sucursal sucursal, MateriaPrima materiaPrima, decimal nuevaCantidad, TipoMovimiento accion)
        {
            Stock stock = sucursal.ObtenerStock(materiaPrima);

            Movimiento movimiento = new Movimiento();
            movimiento.Fecha = DateTime.Now;
            movimiento.Accion = accion;
            movimiento.Sucursal = sucursal;
            movimiento.MateriaPrima = materiaPrima;
            movimiento.CantidadAnterior = stock.Cantidad;
            movimiento.CantidadActual = nuevaCantidad;

            stock.Cantidad = nuevaCantidad;
            MovimientoRepository.Agregar(movimiento);
        }

        public static void Ajustar(Sucursal sucursal, MateriaPrima materiaPrima, decimal nuevaCantidad)
        {
            CambiarStock(sucursal, materiaPrima, nuevaCantidad, TipoMovimiento.Ajuste);
        }

        public static List<Movimiento> ObtenerMovimientos()
        {
            return MovimientoRepository.ObtenerTodos();
        }
    }
}
