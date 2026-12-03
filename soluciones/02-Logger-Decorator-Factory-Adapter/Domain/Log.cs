using System;

namespace Domain
{
    public enum Severidad
    {
        Baja = 1,
        Media = 2,
        Alta = 3
    }

    /// <summary>Qué destino de logs quiere la UI. Lo usa la Factory.</summary>
    public enum TipoLogger
    {
        Memoria = 1,
        Archivo = 2,
        BaseDeDatos = 3
    }

    // En .NET Framework (C# 7.3) NO existen los "primary constructors" (class Log(string m)).
    // Se escribe el constructor clásico.
    public class Log
    {
        public Log(string mensaje, Severidad severidad) : this(mensaje, severidad, DateTime.Now) { }

        public Log(string mensaje, Severidad severidad, DateTime fecha)
        {
            Mensaje = mensaje;
            Severidad = severidad;
            Fecha = fecha;
        }

        public string Mensaje { get; private set; }
        public Severidad Severidad { get; private set; }   // el tipo es el enum, no "Enum"
        public DateTime Fecha { get; private set; }

        public override string ToString()
        {
            return "[" + Fecha.ToString("dd/MM/yyyy HH:mm:ss") + "] " + Severidad + ": " + Mensaje;
        }
    }

    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string mensaje) : base(mensaje) { }
    }
}
