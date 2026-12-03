using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DAL
{
    // PATRÓN ADAPTER - ADAPTADO (Adaptee)
    // Imaginá que es una librería externa que NO podemos modificar.
    // Solo sabe escribir y leer LÍNEAS DE TEXTO: no conoce la clase Log.
    public class ArchivoDeTexto
    {
        private string ruta;

        public ArchivoDeTexto(string ruta)
        {
            this.ruta = ruta;
        }

        public void EscribirLinea(string linea)
        {
            File.AppendAllText(ruta, linea + Environment.NewLine);
        }

        public string[] LeerLineas()
        {
            if (!File.Exists(ruta))
                return new string[0];

            return File.ReadAllLines(ruta);
        }
    }
}
