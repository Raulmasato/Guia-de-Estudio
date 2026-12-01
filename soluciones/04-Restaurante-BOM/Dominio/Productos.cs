using System;
using System.Collections.Generic;
using System.Linq;

namespace Dominio
{
    public class Categoria
    {
        public Categoria(string nombre) { Nombre = nombre; }
        public string Nombre { get; private set; }
    }

    /// <summary>Todo lo que puede ir en el detalle de una venta (plato o producto de reventa).</summary>
    public interface IVendible
    {
        string Nombre { get; }
        decimal PrecioVenta { get; }

        /// <summary>Qué materias primas (y cuánto, en la U.M. de cada MP) consume vender "cantidad" de esto.</summary>
        Dictionary<MateriaPrima, decimal> ObtenerConsumo(decimal cantidad);
    }

    public class MateriaPrima
    {
        public MateriaPrima(string nombre, Categoria categoria, UnidadMedida unidad, decimal puntoPedido, decimal precioUnitario)
        {
            Nombre = nombre;
            Categoria = categoria;
            UnidadMedida = unidad;
            PuntoPedido = puntoPedido;
            PrecioUnitario = precioUnitario;
        }

        public string Nombre { get; private set; }
        public Categoria Categoria { get; private set; }
        public UnidadMedida UnidadMedida { get; private set; }
        public decimal PuntoPedido { get; private set; }

        /// <summary>Precio por cada 1 unidad de su U.M. (ej: $ por kg).</summary>
        public decimal PrecioUnitario { get; private set; }

        /// <summary>"El precio ingresado de una compra revaloriza el stock actual".</summary>
        public void Revalorizar(decimal nuevoPrecio)
        {
            if (nuevoPrecio <= 0) throw new ArgumentException("El precio debe ser positivo.");
            PrecioUnitario = nuevoPrecio;
        }
    }

    /// <summary>
    /// Producto de reventa (bebidas, pan, postres comprados hechos): se COMPRA como una MP
    /// (tiene stock, U.M., precio) y además se VENDE tal cual.
    /// </summary>
    public class ProductoReventa : MateriaPrima, IVendible
    {
        public ProductoReventa(string nombre, Categoria categoria, UnidadMedida unidad,
                               decimal puntoPedido, decimal precioUnitario, decimal precioVenta)
            : base(nombre, categoria, unidad, puntoPedido, precioUnitario)
        {
            PrecioVenta = precioVenta;
        }

        public decimal PrecioVenta { get; private set; }

        public Dictionary<MateriaPrima, decimal> ObtenerConsumo(decimal cantidad)
        {
            return new Dictionary<MateriaPrima, decimal> { { this, cantidad } };
        }
    }

    /// <summary>Una línea de la BOM: "150 g de bola de lomo".</summary>
    public class ItemReceta
    {
        public ItemReceta(MateriaPrima materiaPrima, decimal cantidad, UnidadMedida unidad)
        {
            MateriaPrima = materiaPrima;
            Cantidad = cantidad;
            UnidadMedida = unidad;
        }

        public MateriaPrima MateriaPrima { get; private set; }
        public decimal Cantidad { get; private set; }
        public UnidadMedida UnidadMedida { get; private set; }

        /// <summary>La cantidad expresada en la U.M. de la materia prima (150 g → 0,15 kg).</summary>
        public decimal CantidadEnUnidadDeLaMateriaPrima()
        {
            return ConversorUnidades.Convertir(Cantidad, UnidadMedida, MateriaPrima.UnidadMedida);
        }

        public decimal Costo()
        {
            return CantidadEnUnidadDeLaMateriaPrima() * MateriaPrima.PrecioUnitario;
        }
    }

    /// <summary>Plato = BOM (lista de materiales).</summary>
    public class Plato : IVendible
    {
        public const decimal Margen = 1.7m;
        private readonly List<ItemReceta> _receta = new List<ItemReceta>();

        public Plato(string nombre)
        {
            Nombre = nombre;
        }

        public string Nombre { get; private set; }

        public IReadOnlyList<ItemReceta> Receta
        {
            get { return _receta.AsReadOnly(); }
        }

        public void AgregarIngrediente(MateriaPrima mp, decimal cantidad, UnidadMedida unidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            _receta.Add(new ItemReceta(mp, cantidad, unidad));
        }

        /// <summary>Σ (precio unitario × cantidad) de cada MP, con conversión de unidades.</summary>
        public decimal PrecioCostoTotal()
        {
            return _receta.Sum(i => i.Costo());
        }

        public decimal PrecioVentaSugerido()
        {
            return PrecioCostoTotal() * Margen;
        }

        public decimal PrecioVenta
        {
            get { return PrecioVentaSugerido(); }
        }

        public Dictionary<MateriaPrima, decimal> ObtenerConsumo(decimal cantidad)
        {
            Dictionary<MateriaPrima, decimal> consumo = new Dictionary<MateriaPrima, decimal>();
            foreach (ItemReceta item in _receta)
            {
                decimal necesario = item.CantidadEnUnidadDeLaMateriaPrima() * cantidad;
                if (consumo.ContainsKey(item.MateriaPrima)) consumo[item.MateriaPrima] += necesario;
                else consumo.Add(item.MateriaPrima, necesario);
            }
            return consumo;
        }
    }
}
