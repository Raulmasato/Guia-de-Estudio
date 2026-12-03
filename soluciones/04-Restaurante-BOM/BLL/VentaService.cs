using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class VentaService
    {
        public static void RegistrarVenta(Venta venta)
        {
            // 1) Primero se controla que alcance el stock de todo (si falta algo, no se descuenta nada)
            foreach (DetalleVenta detalle in venta.Detalles)
            {
                if (detalle.Item is Plato)
                {
                    Plato plato = (Plato)detalle.Item;
                    foreach (ItemReceta ingrediente in plato.Receta)
                    {
                        Controlar(venta.Sucursal, ingrediente.MateriaPrima, ingrediente.CantidadConvertida() * detalle.Cantidad);
                    }
                }
                else
                {
                    Controlar(venta.Sucursal, (ProductoReventa)detalle.Item, detalle.Cantidad);
                }
            }

            // 2) Después se descuenta
            foreach (DetalleVenta detalle in venta.Detalles)
            {
                if (detalle.Item is Plato)
                {
                    // Plato: se descuenta cada materia prima de su receta
                    Plato plato = (Plato)detalle.Item;
                    foreach (ItemReceta ingrediente in plato.Receta)
                    {
                        Descontar(venta.Sucursal, ingrediente.MateriaPrima, ingrediente.CantidadConvertida() * detalle.Cantidad);
                    }
                }
                else
                {
                    // Producto de reventa: se descuenta él mismo
                    Descontar(venta.Sucursal, (ProductoReventa)detalle.Item, detalle.Cantidad);
                }
            }
        }

        private static void Controlar(Sucursal sucursal, MateriaPrima materiaPrima, decimal cantidad)
        {
            if (sucursal.ObtenerStock(materiaPrima).Cantidad < cantidad)
                throw new Exception("No hay stock suficiente de " + materiaPrima.Nombre);
        }

        private static void Descontar(Sucursal sucursal, MateriaPrima materiaPrima, decimal cantidad)
        {
            decimal actual = sucursal.ObtenerStock(materiaPrima).Cantidad;
            StockService.CambiarStock(sucursal, materiaPrima, actual - cantidad, TipoMovimiento.Venta);
        }
    }
}
