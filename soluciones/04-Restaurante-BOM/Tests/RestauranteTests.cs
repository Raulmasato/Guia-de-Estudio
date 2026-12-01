using System;
using Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class RestauranteTests
    {
        private RepositorioMovimientosMemoria _movimientos;
        private Sucursal _sucursal;
        private MateriaPrima _lomo, _papa, _panRallado, _huevo;
        private ProductoReventa _gaseosa;
        private Plato _milanesa;

        [TestInitialize]
        public void Inicializar()
        {
            Categoria carnes = new Categoria("Carnes");
            Categoria verduras = new Categoria("Verduras");
            Categoria almacen = new Categoria("Almacén");
            Categoria bebidas = new Categoria("Bebidas");

            _lomo = new MateriaPrima("Bola de lomo", carnes, UnidadMedida.Kilogramo, 2, 10000);   // $10.000 / kg
            _papa = new MateriaPrima("Papa", verduras, UnidadMedida.Kilogramo, 5, 1500);
            _panRallado = new MateriaPrima("Pan rallado", almacen, UnidadMedida.Kilogramo, 1, 3000);
            _huevo = new MateriaPrima("Huevo", almacen, UnidadMedida.Unidad, 12, 200);
            _gaseosa = new ProductoReventa("Gaseosa 500 ml", bebidas, UnidadMedida.Unidad, 10, 800, 2000);

            _milanesa = new Plato("Milanesa con puré");
            _milanesa.AgregarIngrediente(_lomo, 150, UnidadMedida.Gramo);
            _milanesa.AgregarIngrediente(_papa, 120, UnidadMedida.Gramo);
            _milanesa.AgregarIngrediente(_panRallado, 50, UnidadMedida.Gramo);
            _milanesa.AgregarIngrediente(_huevo, 1, UnidadMedida.Unidad);

            _movimientos = new RepositorioMovimientosMemoria();
            _sucursal = new Sucursal("Sucursal X", _movimientos);
            _sucursal.AjustarStock(_lomo, 10, "Inventario inicial");
            _sucursal.AjustarStock(_papa, 20, "Inventario inicial");
            _sucursal.AjustarStock(_panRallado, 5, "Inventario inicial");
            _sucursal.AjustarStock(_huevo, 30, "Inventario inicial");
            _sucursal.AjustarStock(_gaseosa, 24, "Inventario inicial");
        }

        [TestMethod]
        public void Convertir_GramosAKilos_Divide1000()
        {
            Assert.AreEqual(0.15m, ConversorUnidades.Convertir(150, UnidadMedida.Gramo, UnidadMedida.Kilogramo));
        }

        [TestMethod]
        public void Convertir_MasaAVolumen_LanzaExcepcion()
        {
            Assert.ThrowsException<InvalidOperationException>(
                () => ConversorUnidades.Convertir(1, UnidadMedida.Kilogramo, UnidadMedida.Litro));
        }

        [TestMethod]
        public void PrecioCostoTotal_Milanesa_SumaConConversion()
        {
            // 0,15×10000 + 0,12×1500 + 0,05×3000 + 1×200 = 1500 + 180 + 150 + 200
            Assert.AreEqual(2030m, _milanesa.PrecioCostoTotal());
        }

        [TestMethod]
        public void PrecioVentaSugerido_EsCostoPor1Coma7()
        {
            Assert.AreEqual(3451m, _milanesa.PrecioVentaSugerido());
        }

        [TestMethod]
        public void RegistrarVenta_UnaMilanesa_LomoQuedaEn9Coma85()
        {
            Venta venta = new Venta(DateTime.Now, new Cliente("Ana", "30111222"));
            venta.AgregarDetalle(_milanesa, 1);

            _sucursal.RegistrarVenta(venta);

            Assert.AreEqual(9.85m, _sucursal.ObtenerStock(_lomo));   // el ejemplo del enunciado
            Assert.AreEqual(29m, _sucursal.ObtenerStock(_huevo));
        }

        [TestMethod]
        public void RegistrarVenta_ProductoReventa_DescuentaDirecto()
        {
            Venta venta = new Venta(DateTime.Now, new Cliente("Ana", "30111222"));
            venta.AgregarDetalle(_gaseosa, 2);

            _sucursal.RegistrarVenta(venta);

            Assert.AreEqual(22m, _sucursal.ObtenerStock(_gaseosa));
            Assert.AreEqual(4000m, venta.Total);
        }

        [TestMethod]
        public void RegistrarVenta_StockInsuficiente_NoDescuentaNada()
        {
            Venta venta = new Venta(DateTime.Now, new Cliente("Ana", "30111222"));
            venta.AgregarDetalle(_gaseosa, 1);
            venta.AgregarDetalle(_milanesa, 100);   // 15 kg de lomo: no alcanza

            Assert.ThrowsException<InvalidOperationException>(() => _sucursal.RegistrarVenta(venta));
            Assert.AreEqual(24m, _sucursal.ObtenerStock(_gaseosa));   // no se tocó
        }

        [TestMethod]
        public void RegistrarCompra_SumaStockYRevalorizaPrecio()
        {
            Compra compra = new Compra(DateTime.Now, new Proveedor("Frigorífico SA", "30-1"), 55000);
            compra.AgregarDetalle(_lomo, 5, 11000);

            _sucursal.RegistrarCompra(compra);

            Assert.AreEqual(15m, _sucursal.ObtenerStock(_lomo));
            Assert.AreEqual(11000m, _lomo.PrecioUnitario);
            Assert.AreEqual(2180m, _milanesa.PrecioCostoTotal());   // el plato se encarece solo
        }

        [TestMethod]
        public void RegistrarVenta_GuardaMovimientoConAnteriorYActual()
        {
            Venta venta = new Venta(DateTime.Now, new Cliente("Ana", "30111222"));
            venta.AgregarDetalle(_milanesa, 1);
            int antes = _movimientos.ObtenerTodos().Count;

            _sucursal.RegistrarVenta(venta);

            Movimiento mLomo = _movimientos.ObtenerTodos().Find(m => m.MateriaPrima == _lomo && m.Accion == TipoMovimiento.Venta);
            Assert.AreEqual(antes + 4, _movimientos.ObtenerTodos().Count);   // 4 MP en la receta
            Assert.AreEqual(10m, mLomo.CantidadAnterior);
            Assert.AreEqual(9.85m, mLomo.CantidadActual);
        }
    }
}
