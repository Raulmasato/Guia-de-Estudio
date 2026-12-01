using System.IO;

namespace DAL.Externos
{
    /// <summary>
    /// ADAPTEE (adaptado). Imaginá que es una librería de terceros que NO podemos modificar.
    /// Su interfaz es incompatible con ILogger: trabaja con líneas de texto, no con objetos Log.
    /// </summary>
    public class ArchivoDeTexto
    {
        private readonly string _ruta;

        public ArchivoDeTexto(string ruta)
        {
            _ruta = ruta;
        }

        public void EscribirLinea(string linea)
        {
            File.AppendAllText(_ruta, linea + System.Environment.NewLine);
        }

        public string[] LeerLineas()
        {
            if (!File.Exists(_ruta))
                return new string[0];
            return File.ReadAllLines(_ruta);
        }
    }
}
