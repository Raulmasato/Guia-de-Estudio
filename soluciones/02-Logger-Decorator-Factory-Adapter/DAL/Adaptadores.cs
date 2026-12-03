using System;
using System.Collections.Generic;
using System.Globalization;
using Domain;
using DAL.Externos;

namespace DAL
{
    // ============================================================
    // PATRÓN ADAPTER (estructural)
    // Target  = ILogger (lo que el sistema espera)
    // Adaptee = ArchivoDeTexto / MotorSqlSimulado (lo que tenemos, incompatible)
    // Adapter = implementa Target y por dentro traduce las llamadas al Adaptee
    // ============================================================

    public class ArchivoLoggerAdapter : ILogger
    {
        private const char Separador = '|';
        private readonly ArchivoDeTexto _archivo;   // composición: el adapter CONTIENE al adaptee

        public ArchivoLoggerAdapter(ArchivoDeTexto archivo)
        {
            _archivo = archivo;
        }

        public void Store(Log log)
        {
            // Log → línea de texto
            string mensaje = log.Mensaje.Replace("\r", " ").Replace("\n", " ");
            string linea = log.Fecha.ToString("o", CultureInfo.InvariantCulture) + Separador
                           + (int)log.Severidad + Separador
                           + mensaje;
            _archivo.EscribirLinea(linea);
        }

        public List<Log> GetAll()
        {
            // línea de texto → Log
            List<Log> logs = new List<Log>();
            foreach (string linea in _archivo.LeerLineas())
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;

                string[] partes = linea.Split(new[] { Separador }, 3);   // 3: el mensaje puede tener '|'
                DateTime fecha = DateTime.Parse(partes[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
                Severidad severidad = (Severidad)int.Parse(partes[1]);
                logs.Add(new Log(partes[2], severidad, fecha));
            }
            return logs;
        }
    }

    public class SqlLoggerAdapter : ILogger
    {
        private const string Tabla = "Logs";
        private readonly MotorSqlSimulado _motor;

        public SqlLoggerAdapter(MotorSqlSimulado motor)
        {
            _motor = motor;
        }

        public void Store(Log log)
        {
            // Log → fila
            Dictionary<string, object> fila = new Dictionary<string, object>();
            fila.Add("Fecha", log.Fecha);
            fila.Add("Severidad", (int)log.Severidad);
            fila.Add("Mensaje", log.Mensaje);
            _motor.Insertar(Tabla, fila);
        }

        public List<Log> GetAll()
        {
            // fila → Log
            List<Log> logs = new List<Log>();
            foreach (Dictionary<string, object> fila in _motor.Seleccionar(Tabla))
            {
                logs.Add(new Log((string)fila["Mensaje"], (Severidad)(int)fila["Severidad"], (DateTime)fila["Fecha"]));
            }
            return logs;
        }
    }
}
