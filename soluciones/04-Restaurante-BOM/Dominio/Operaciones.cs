using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio
{
    public class Proveedor
    {
        public Proveedor(string razonSocial, string cuit) { RazonSocial = razonSocial; Cuit = cuit; }
        public string RazonSocial { get; private set; }
        public string Cuit { get; private set; }
    }

    public class Cliente
    {
        public Cliente(string nombre, string dni) { Nombre = nombre; Dni = dni; }
        public string Nombre { get; private set; }
        public string Dni { get; private set; }
    }

    public class DetalleCompra
    {
        public DetalleCompra(MateriaPrima materiaPrima, decimal cantidad, decimal precioUnitario)
        {
            MateriaPrima = materiaPrima;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public MateriaPrima MateriaPrima { get; private set; }   // incluye ProductoReventa (herencia)
        public decimal Cantidad { get; private set; }
        public decimal PrecioUnitario { get; private set; }
        public decimal Subtotal { get { return Cantidad * PrecioUnitario; } }
    }

    public class Compra
    {
        private readonly List<DetalleCompra> _detalles = new List<DetalleCompra>();

        public Compra(DateTime fecha, Proveedor proveedor, decimal montoFactura)
        {
            Fecha = fecha;
            Proveedor = proveedor;
            MontoFactura = montoFactura;
        }

        public DateTime Fecha { get; private set; }
        public Proveedor Proveedor { get; private set; }
        public decimal MontoFactura { get; private set; }   // "monto total de la factura abonada"
        public IReadOnlyList<DetalleCompra> Detalles { get { return _detalles.AsReadOnly(); } }

        public void AgregarDetalle(MateriaPrima mp, decimal cantidad, decimal precioUnitario)
        {
            _detalles.Add(new DetalleCompra(mp, cantidad, precioUnitario));
        }
    }

    public class DetalleVenta
    {
        public DetalleVenta(IVendible item, decimal cantidad)
        {
            Item = item;
            Cantidad = cantidad;
            PrecioUnitario = item.PrecioVenta;   // se "congela" el precio al momento de vender
        }

        public IVendible Item { get; private set; }   // Plato o ProductoReventa (polimorfismo)
        public decimal Cantidad { get; private set; }
        public decimal PrecioUnitario { get; private set; }
        public decimal Subtotal { get { return Cantidad * PrecioUnitario; } }
    }

    public class Venta
    {
        private readonly List<DetalleVenta> _detalles = new List<DetalleVenta>();

        public Venta(DateTime fecha, Cliente cliente)
        {
            Fecha = fecha;
            Cliente = cliente;
        }

        public DateTime Fecha { get; private set; }
        public Cliente Cliente { get; private set; }
        public IReadOnlyList<DetalleVenta> Detalles { get { return _detalles.AsReadOnly(); } }
        public decimal Total { get { return _detalles.Sum(d => d.Subtotal); } }   // sin impuestos

        public void AgregarDetalle(IVendible item, decimal cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            _detalles.Add(new DetalleVenta(item, cantidad));
        }
    }

    public enum TipoMovimiento
    {
        Compra,
        Venta,
        Ajuste
    }

    /// <summary>Punto 5: registro de cada movimiento sobre una materia prima.</summary>
    public class Movimiento
    {
        public Movimiento(DateTime fecha, TipoMovimiento accion, Sucursal sucursal, MateriaPrima mp,
                          decimal anterior, decimal actual, string motivo)
        {
            Fecha = fecha;
            Accion = accion;
            Sucursal = sucursal;
            MateriaPrima = mp;
            CantidadAnterior = anterior;
            CantidadActual = actual;
            Motivo = motivo;
        }

        public DateTime Fecha { get; private set; }
        public TipoMovimiento Accion { get; private set; }
        public Sucursal Sucursal { get; private set; }
        public MateriaPrima MateriaPrima { get; private set; }
        public decimal CantidadAnterior { get; private set; }
        public decimal CantidadActual { get; private set; }
        public string Motivo { get; private set; }
    }

    /// <summary>"Repositorio aparte" para los movimientos.</summary>
    public interface IRepositorioMovimientos
    {
        void Registrar(Movimiento movimiento);
        List<Movimiento> ObtenerTodos();
    }

    public class RepositorioMovimientosMemoria : IRepositorioMovimientos
    {
        private readonly List<Movimiento> _movimientos = new List<Movimiento>();
        public void Registrar(Movimiento movimiento) { _movimientos.Add(movimiento); }
        public List<Movimiento> ObtenerTodos() { return new List<Movimiento>(_movimientos); }
    }
}
