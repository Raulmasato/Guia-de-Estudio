using System;
using Domain;

namespace UI
{
    // DEMO del dominio del Tema 1: cada CASO es un caso de prueba
    // con lo que se espera y lo que realmente pasa.
    internal class Program
    {
        private static void Main(string[] args)
        {
            // ---------- Datos de la demo (los del enunciado) ----------
            Categoria carnes = new Categoria("Carnes");
            Categoria verduras = new Categoria("Verduras");
            Categoria almacen = new Categoria("Almacén");
            Categoria bebidas = new Categoria("Bebidas");

            MateriaPrima lomo = new MateriaPrima("Bola de lomo", carnes, UnidadMedida.Kilogramo, 2, 10000);   // $10.000 / kg
            MateriaPrima papa = new MateriaPrima("Papa", verduras, UnidadMedida.Kilogramo, 5, 1500);
            MateriaPrima panRallado = new MateriaPrima("Pan rallado", almacen, UnidadMedida.Kilogramo, 1, 3000);
            MateriaPrima huevo = new MateriaPrima("Huevo", almacen, UnidadMedida.Unidad, 12, 200);
            ProductoReventa gaseosa = new ProductoReventa("Gaseosa 500 ml", bebidas, UnidadMedida.Unidad, 10, 800, 2000);

            Plato milanesa = new Plato("Milanesa con puré");
            milanesa.AgregarIngrediente(lomo, 150, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(papa, 120, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(panRallado, 50, UnidadMedida.Gramo);
            milanesa.AgregarIngrediente(huevo, 1, UnidadMedida.Unidad);

            RepositorioMovimientosMemoria movimientos = new RepositorioMovimientosMemoria();
            Sucursal sucursal = new Sucursal("Sucursal X", movimientos);
            sucursal.AjustarStock(lomo, 10, "Inventario inicial");
            sucursal.AjustarStock(papa, 20, "Inventario inicial");
            sucursal.AjustarStock(panRallado, 5, "Inventario inicial");
            sucursal.AjustarStock(huevo, 30, "Inventario inicial");
            sucursal.AjustarStock(gaseosa, 24, "Inventario inicial");

            Cliente ana = new Cliente("Ana", "30111222");

            // ---------- Casos ----------
            Caso("1. Conversión de unidades: 150 g a kg", "0,15", () =>
                Console.WriteLine("   " + ConversorUnidades.Convertir(150, UnidadMedida.Gramo, UnidadMedida.Kilogramo)));

            Caso("2. Convertir kg a litros", "error: no se puede convertir", () =>
                ConversorUnidades.Convertir(1, UnidadMedida.Kilogramo, UnidadMedida.Litro));

            Caso("3. Costo de la milanesa (BOM con conversión)",
                 "0,15×10000 + 0,12×1500 + 0,05×3000 + 1×200 = 2030", () =>
                Console.WriteLine("   Costo: " + milanesa.PrecioCostoTotal()));

            Caso("4. Precio de venta sugerido", "2030 × 1,7 = 3451", () =>
                Console.WriteLine("   Sugerido: " + milanesa.PrecioVentaSugerido()));

            Caso("5. Vender 1 milanesa", "el lomo pasa de 10 kg a 9,85 kg (ejemplo del enunciado)", () =>
            {
                Venta venta = new Venta(DateTime.Now, ana);
                venta.AgregarDetalle(milanesa, 1);
                sucursal.RegistrarVenta(venta);
                Console.WriteLine("   Lomo: " + sucursal.ObtenerStock(lomo) + " kg | Huevos: " + sucursal.ObtenerStock(huevo));
            });

            Caso("6. Vender 2 gaseosas (producto de reventa)", "stock 24 → 22, total $4000", () =>
            {
                Venta venta = new Venta(DateTime.Now, ana);
                venta.AgregarDetalle(gaseosa, 2);
                sucursal.RegistrarVenta(venta);
                Console.WriteLine("   Gaseosas: " + sucursal.ObtenerStock(gaseosa) + " | Total: $" + venta.Total);
            });

            Caso("7. Vender 1 gaseosa + 100 milanesas (no alcanza el lomo)",
                 "error y NO se descuenta nada (las gaseosas siguen en 22)", () =>
            {
                Venta venta = new Venta(DateTime.Now, ana);
                venta.AgregarDetalle(gaseosa, 1);
                venta.AgregarDetalle(milanesa, 100);
                try
                {
                    sucursal.RegistrarVenta(venta);
                }
                finally
                {
                    Console.WriteLine("   Gaseosas después del intento: " + sucursal.ObtenerStock(gaseosa));
                }
            });

            Caso("8. Comprar 5 kg de lomo a $11.000/kg", "stock +5 y el costo de la milanesa se recalcula a 2180", () =>
            {
                Compra compra = new Compra(DateTime.Now, new Proveedor("Frigorífico SA", "30-11111111-1"), 55000);
                compra.AgregarDetalle(lomo, 5, 11000);
                sucursal.RegistrarCompra(compra);
                Console.WriteLine("   Lomo: " + sucursal.ObtenerStock(lomo) + " kg | Precio: " + lomo.PrecioUnitario
                                  + " | Costo milanesa: " + milanesa.PrecioCostoTotal());
            });

            Caso("9. Repositorio de movimientos del lomo", "Ajuste 0→10, Venta 10→9,85, Compra 9,85→14,85", () =>
            {
                foreach (Movimiento m in movimientos.ObtenerTodos())
                {
                    if (m.MateriaPrima == lomo)
                        Console.WriteLine("   " + m.Accion + ": " + m.CantidadAnterior + " → " + m.CantidadActual + " (" + m.Motivo + ")");
                }
            });

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        private static void Caso(string titulo, string esperado, Action accion)
        {
            Console.WriteLine();
            Console.WriteLine("CASO " + titulo);
            Console.WriteLine("   Esperado: " + esperado);
            try
            {
                accion();
                Console.WriteLine("   Resultado: OK");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("   Resultado: error → " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("   Resultado: error → " + ex.Message);
            }
        }
    }
}
