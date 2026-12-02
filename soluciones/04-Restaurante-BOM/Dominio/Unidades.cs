using System;

namespace Dominio
{
    public enum UnidadMedida
    {
        Kilogramo,
        Gramo,
        Litro,
        Mililitro,
        Unidad
    }

    /// <summary>"Tener en cuenta la conversión de unidades si la MP está en kg y la BOM en gramos".</summary>
    public static class ConversorUnidades
    {
        public static decimal Convertir(decimal cantidad, UnidadMedida desde, UnidadMedida hacia)
        {
            if (desde == hacia) return cantidad;

            if (Familia(desde) != Familia(hacia))
                throw new InvalidOperationException("No se puede convertir " + desde + " a " + hacia + ".");

            // Paso todo a la unidad base (g, ml o unidad) y de ahí a la de destino.
            return cantidad * FactorABase(desde) / FactorABase(hacia);
        }

        private static decimal FactorABase(UnidadMedida unidad)
        {
            switch (unidad)
            {
                case UnidadMedida.Kilogramo: return 1000m;
                case UnidadMedida.Litro: return 1000m;
                default: return 1m;   // Gramo, Mililitro, Unidad
            }
        }

        private static string Familia(UnidadMedida unidad)
        {
            switch (unidad)
            {
                case UnidadMedida.Kilogramo:
                case UnidadMedida.Gramo:
                    return "masa";
                case UnidadMedida.Litro:
                case UnidadMedida.Mililitro:
                    return "volumen";
                default:
                    return "unidad";
            }
        }
    }
}
