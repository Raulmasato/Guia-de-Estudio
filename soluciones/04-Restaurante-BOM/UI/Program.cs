using BLL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    // DEMO para mostrar en el examen: cada CASO dice qué se espera y después se ve qué pasa.
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Datos de prueba (los del enunciado) ----------
            Categoria carnes = new Categoria();
            carnes.Nombre = "Carnes";
            Categoria almacen = new Categoria();
            almacen.Nombre = "Almacén";

            MateriaPrima lomo = CrearMateriaPrima("Bola de lomo", carnes, UnidadMedida.Kilogramo, 10000);   // $10.000 el kg
            MateriaPrima papa = CrearMateriaPrima("Papa", almacen, UnidadMedida.Kilogramo, 1500);
            MateriaPrima panRallado = CrearMateriaPrima("Pan rallado", almacen, UnidadMedida.Kilogramo, 3000);
            MateriaPrima huevo = CrearMateriaPrima("Huevo", almacen, UnidadMedida.Unidad, 200);

            ProductoReventa gaseosa = new ProductoReventa();
            gaseosa.Nombre = "Gaseosa";
            gaseosa.UnidadMedida = UnidadMedida.Unidad;
            gaseosa.PrecioUnitario = 800;   // lo que cuesta comprarla
            gaseosa.PrecioVenta = 2000;     // lo que se cobra

            Plato milanesa = new Plato();
            milanesa.Nombre = "Milanesa con puré";
            milanesa.AgregarIngrediente(lomo, 150, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(papa, 120, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(panRallado, 50, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(huevo, 1, UnidadMedida.Unidad);

            Sucursal sucursal = new Sucursal();
            sucursal.Nombre = "Sucursal X";
            StockService.Ajustar(sucursal, lomo, 10);
            StockService.Ajustar(sucursal, papa, 20);
            StockService.Ajustar(sucursal, panRallado, 5);
            StockService.Ajustar(sucursal, huevo, 30);
            StockService.Ajustar(sucursal, gaseosa, 24);

            Cliente ana = new Cliente();
            ana.Nombre = "Ana";
            ana.Dni = "30111222";

            // ---------- Casos ----------
            Console.WriteLine("CASO 1: costo de la milanesa (esperado: 0,15x10000 + 0,12x1500 + 0,05x3000 + 1x200 = 2030)");
            Console.WriteLine("   Costo: " + milanesa.PrecioCostoTotal());

            Console.WriteLine("CASO 2: precio de venta sugerido (esperado: 2030 x 1,7 = 3451)");
            Console.WriteLine("   Sugerido: " + milanesa.PrecioVentaSugerido());

            Console.WriteLine("CASO 3: vender 1 milanesa y 2 gaseosas (esperado: lomo 9,85 kg, gaseosas 22, total 7451)");
            Venta venta = CrearVenta(ana, sucursal);
            AgregarDetalle(venta, milanesa, 1);
            AgregarDetalle(venta, gaseosa, 2);
            VentaService.RegistrarVenta(venta);
            Console.WriteLine("   Lomo: " + sucursal.ObtenerStock(lomo).Cantidad + " kg | Gaseosas: "
                              + sucursal.ObtenerStock(gaseosa).Cantidad + " | Total: $" + venta.Total());

            Console.WriteLine("CASO 4: vender 1 gaseosa + 100 milanesas (esperado: error y las gaseosas siguen en 22)");
            try
            {
                Venta ventaGrande = CrearVenta(ana, sucursal);
                AgregarDetalle(ventaGrande, gaseosa, 1);
                AgregarDetalle(ventaGrande, milanesa, 100);
                VentaService.RegistrarVenta(ventaGrande);
            }
            catch (Exception ex)
            {
                Console.WriteLine("   Error: " + ex.Message);
            }
            Console.WriteLine("   Gaseosas: " + sucursal.ObtenerStock(gaseosa).Cantidad);

            Console.WriteLine("CASO 5: comprar 5 kg de lomo a $11.000 (esperado: lomo 14,85 kg y la milanesa cuesta 2180)");
            Proveedor frigorifico = new Proveedor();
            frigorifico.RazonSocial = "Frigorífico SA";
            Compra compra = new Compra();
            compra.Fecha = DateTime.Now;
            compra.Proveedor = frigorifico;
            compra.Sucursal = sucursal;
            compra.MontoFactura = 55000;
            DetalleCompra detalle = new DetalleCompra();
            detalle.MateriaPrima = lomo;
            detalle.Cantidad = 5;
            detalle.PrecioUnitario = 11000;
            compra.Detalles.Add(detalle);
            CompraService.RegistrarCompra(compra);
            Console.WriteLine("   Lomo: " + sucursal.ObtenerStock(lomo).Cantidad + " kg | Costo milanesa: " + milanesa.PrecioCostoTotal());

            Console.WriteLine("CASO 6: movimientos del lomo (esperado: Ajuste 0->10, Venta 10->9,85, Compra 9,85->14,85)");
            foreach (Movimiento m in StockService.ObtenerMovimientos())
            {
                if (m.MateriaPrima == lomo)
                    Console.WriteLine("   " + m.Accion + ": " + m.CantidadAnterior + " -> " + m.CantidadActual);
            }

            Console.ReadKey();
        }

        private static MateriaPrima CrearMateriaPrima(string nombre, Categoria categoria, UnidadMedida unidad, decimal precio)
        {
            MateriaPrima mp = new MateriaPrima();
            mp.Nombre = nombre;
            mp.Categoria = categoria;
            mp.UnidadMedida = unidad;
            mp.PrecioUnitario = precio;
            return mp;
        }

        private static Venta CrearVenta(Cliente cliente, Sucursal sucursal)
        {
            Venta venta = new Venta();
            venta.Fecha = DateTime.Now;
            venta.Cliente = cliente;
            venta.Sucursal = sucursal;
            return venta;
        }

        private static void AgregarDetalle(Venta venta, IVendible item, int cantidad)
        {
            DetalleVenta detalle = new DetalleVenta();
            detalle.Item = item;
            detalle.Cantidad = cantidad;
            venta.Detalles.Add(detalle);
        }
    }
}
