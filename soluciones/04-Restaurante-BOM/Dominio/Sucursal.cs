using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio
{
    /// <summary>Stock de UNA materia prima en UNA sucursal (clase de asociación).</summary>
    public class Stock
    {
        public Stock(MateriaPrima materiaPrima, decimal cantidad)
        {
            MateriaPrima = materiaPrima;
            Cantidad = cantidad;
        }

        public MateriaPrima MateriaPrima { get; private set; }
        public decimal Cantidad { get; internal set; }

        public bool DebePedir
        {
            get { return Cantidad <= MateriaPrima.PuntoPedido; }
        }
    }

    public class Sucursal
    {
        private readonly List<Stock> _stocks = new List<Stock>();
        private readonly IRepositorioMovimientos _movimientos;

        public Sucursal(string nombre, IRepositorioMovimientos movimientos)
        {
            Nombre = nombre;
            _movimientos = movimientos;
        }

        public string Nombre { get; private set; }

        public decimal ObtenerStock(MateriaPrima mp)
        {
            Stock s = Buscar(mp);
            return s == null ? 0 : s.Cantidad;
        }

        public void RegistrarCompra(Compra compra)
        {
            foreach (DetalleCompra d in compra.Detalles)
            {
                Modificar(d.MateriaPrima, ObtenerStock(d.MateriaPrima) + d.Cantidad, TipoMovimiento.Compra, "Compra a " + compra.Proveedor.RazonSocial, compra.Fecha);
                d.MateriaPrima.Revalorizar(d.PrecioUnitario);
            }
        }

        public void RegistrarVenta(Venta venta)
        {
            // 1) Calcular el consumo total de MP de toda la venta (platos + reventa).
            Dictionary<MateriaPrima, decimal> consumoTotal = new Dictionary<MateriaPrima, decimal>();
            foreach (DetalleVenta d in venta.Detalles)
            {
                foreach (KeyValuePair<MateriaPrima, decimal> c in d.Item.ObtenerConsumo(d.Cantidad))
                {
                    if (consumoTotal.ContainsKey(c.Key)) consumoTotal[c.Key] += c.Value;
                    else consumoTotal.Add(c.Key, c.Value);
                }
            }

            // 2) Validar TODO antes de tocar nada (o se descuenta todo, o nada).
            foreach (KeyValuePair<MateriaPrima, decimal> c in consumoTotal)
            {
                if (ObtenerStock(c.Key) < c.Value)
                    throw new InvalidOperationException("Stock insuficiente de " + c.Key.Nombre + " en " + Nombre + ".");
            }

            // 3) Descontar y registrar movimientos.
            foreach (KeyValuePair<MateriaPrima, decimal> c in consumoTotal)
            {
                Modificar(c.Key, ObtenerStock(c.Key) - c.Value, TipoMovimiento.Venta, "Venta a " + venta.Cliente.Nombre, venta.Fecha);
            }
        }

        public void AjustarStock(MateriaPrima mp, decimal nuevaCantidad, string motivo)
        {
            if (nuevaCantidad < 0) throw new ArgumentException("El stock no puede ser negativo.");
            Modificar(mp, nuevaCantidad, TipoMovimiento.Ajuste, motivo, DateTime.Now);
        }

        private void Modificar(MateriaPrima mp, decimal nuevaCantidad, TipoMovimiento accion, string motivo, DateTime fecha)
        {
            Stock stock = Buscar(mp);
            if (stock == null)
            {
                stock = new Stock(mp, 0);
                _stocks.Add(stock);
            }

            decimal anterior = stock.Cantidad;
            stock.Cantidad = nuevaCantidad;
            _movimientos.Registrar(new Movimiento(fecha, accion, this, mp, anterior, nuevaCantidad, motivo));
        }

        private Stock Buscar(MateriaPrima mp)
        {
            return _stocks.FirstOrDefault(s => s.MateriaPrima == mp);
        }
    }
}
