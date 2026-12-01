using System.Collections.Generic;

namespace DAL.Externos
{
    /// <summary>
    /// ADAPTEE (adaptado). Simula un motor de base de datos de terceros:
    /// recibe y devuelve "filas" como diccionarios columna → valor.
    /// (La persistencia puede ser en memoria según el enunciado.)
    /// </summary>
    public class MotorSqlSimulado
    {
        private readonly Dictionary<string, List<Dictionary<string, object>>> _tablas =
            new Dictionary<string, List<Dictionary<string, object>>>();

        public void Insertar(string tabla, Dictionary<string, object> fila)
        {
            if (!_tablas.ContainsKey(tabla))
                _tablas.Add(tabla, new List<Dictionary<string, object>>());

            _tablas[tabla].Add(new Dictionary<string, object>(fila));
        }

        public List<Dictionary<string, object>> Seleccionar(string tabla)
        {
            if (!_tablas.ContainsKey(tabla))
                return new List<Dictionary<string, object>>();

            return new List<Dictionary<string, object>>(_tablas[tabla]);
        }
    }
}
