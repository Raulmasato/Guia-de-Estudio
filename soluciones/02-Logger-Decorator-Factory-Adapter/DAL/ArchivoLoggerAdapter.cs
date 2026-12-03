using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // PATRÓN ADAPTER - ADAPTADOR
    // Implementa ILogger (lo que el sistema espera) y por dentro usa ArchivoDeTexto,
    // traduciendo: Log -> línea de texto al guardar, y línea de texto -> Log al leer.
    public class ArchivoLoggerAdapter : ILogger
    {
        private ArchivoDeTexto archivo;

        public ArchivoLoggerAdapter(ArchivoDeTexto archivo)
        {
            this.archivo = archivo;
        }

        public void Store(Log log)
        {
            // Log -> "fecha;severidad;mensaje"
            archivo.EscribirLinea(log.Fecha + ";" + log.Severidad + ";" + log.Mensaje);
        }

        public List<Log> GetAll()
        {
            List<Log> logs = new List<Log>();

            foreach (string linea in archivo.LeerLineas())
            {
                // "fecha;severidad;mensaje" -> Log
                string[] partes = linea.Split(';');

                Log log = new Log();
                log.Fecha = DateTime.Parse(partes[0]);
                log.Severidad = (Severidad)Enum.Parse(typeof(Severidad), partes[1]);
                log.Mensaje = partes[2];
                logs.Add(log);
            }

            return logs;
        }
    }
}
