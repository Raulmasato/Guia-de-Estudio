using System;

namespace Domain
{
    // ============================================================
    // PATRÓN OBSERVER (comportamiento)
    // Sujeto  = quien tiene el estado y avisa cuando cambia (Ciudad)
    // Observador = quien quiere enterarse (Usuario)
    // El sujeto NO conoce la clase concreta del observador: solo la interfaz.
    // ============================================================

    /// <summary>Lo que tiene que saber hacer cualquier objeto observable.</summary>
    public interface ISujeto
    {
        void Suscribir(IObservador observador);
        void Desuscribir(IObservador observador);
        void Notificar();
    }

    /// <summary>Lo que tiene que saber hacer cualquier objeto que observa.</summary>
    public interface IObservador
    {
        // Modelo "push": el sujeto le manda el dato nuevo.
        void Actualizar(CondicionMeteorologica condicion);
    }

    /// <summary>Excepción para reglas de negocio (la lanza la BLL).</summary>
    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string mensaje) : base(mensaje) { }
    }

    /// <summary>Permite que el repositorio busque por nombre sin usar reflection.</summary>
    public interface IEntidadConNombre
    {
        string Nombre { get; }
    }
}
