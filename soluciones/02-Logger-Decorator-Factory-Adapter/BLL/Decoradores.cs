using System;
using System.Collections.Generic;
using System.IO;
using Domain;
using DAL;

namespace BLL
{
    // ============================================================
    // PATRÓN DECORATOR (estructural)
    // Componente          = ILogger
    // Componentes concretos = LoggerMemoria, ArchivoLoggerAdapter, SqlLoggerAdapter (los DESTINOS)
    // Decorador (abstracto) = LoggerDecorator: implementa ILogger Y contiene un ILogger
    // Decoradores concretos = agregan comportamiento ANTES/DESPUÉS de delegar
    //
    // Error típico: hacer que los destinos (archivo, SQL) sean decoradores.
    // Un destino es el objeto que se decora; el decorador SUMA algo encima.
    // ============================================================

    public abstract class LoggerDecorator : ILogger
    {
        protected readonly ILogger Componente;

        protected LoggerDecorator(ILogger componente)
        {
            if (componente == null) throw new ArgumentNullException("componente");
            Componente = componente;
        }

        public virtual void Store(Log log)
        {
            Componente.Store(log);   // por defecto, delega
        }

        public virtual List<Log> GetAll()
        {
            return Componente.GetAll();
        }
    }

    /// <summary>Agrega: descarta los logs con severidad menor a la mínima.</summary>
    public class FiltroSeveridadDecorator : LoggerDecorator
    {
        private readonly Severidad _minima;

        public FiltroSeveridadDecorator(ILogger componente, Severidad minima) : base(componente)
        {
            _minima = minima;
        }

        public Severidad Minima
        {
            get { return _minima; }
        }

        public override void Store(Log log)
        {
            if (log.Severidad >= _minima)
            {
                base.Store(log);
            }
        }
    }

    /// <summary>Agrega: además de guardar, muestra el log por una salida de texto (consola por defecto).</summary>
    public class ConsolaDecorator : LoggerDecorator
    {
        private readonly TextWriter _salida;

        public ConsolaDecorator(ILogger componente) : this(componente, Console.Out) { }

        // TextWriter: por defecto la consola, pero se puede mandar a otro destino.
        public ConsolaDecorator(ILogger componente, TextWriter salida) : base(componente)
        {
            _salida = salida;
        }

        public override void Store(Log log)
        {
            _salida.WriteLine(log.ToString());   // comportamiento agregado
            base.Store(log);                       // y delega
        }
    }
}
