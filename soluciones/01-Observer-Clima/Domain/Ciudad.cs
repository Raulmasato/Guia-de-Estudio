using System.Collections.Generic;

namespace Domain
{
    /// <summary>SUJETO CONCRETO: guarda el estado (clima actual) y avisa cuando cambia.</summary>
    public class Ciudad : ISujeto, IEntidadConNombre
    {
        private readonly List<IObservador> _observadores = new List<IObservador>();

        public Ciudad(string nombre)
        {
            Nombre = nombre;
        }

        public string Nombre { get; private set; }

        // El estado del sujeto. Sin estado, el Observer queda "incompleto".
        public CondicionMeteorologica CondicionActual { get; private set; }

        public int CantidadSuscriptos
        {
            get { return _observadores.Count; }
        }

        public bool EstaSuscripto(IObservador observador)
        {
            return _observadores.Contains(observador);
        }

        public void Suscribir(IObservador observador)
        {
            if (!_observadores.Contains(observador))   // evita avisar dos veces al mismo
            {
                _observadores.Add(observador);
            }
        }

        public void Desuscribir(IObservador observador)
        {
            _observadores.Remove(observador);
        }

        public void Notificar()
        {
            foreach (IObservador observador in _observadores)
            {
                observador.Actualizar(CondicionActual);
            }
        }

        /// <summary>Cambia el estado y dispara la notificación.</summary>
        public void CambiarCondicion(CondicionMeteorologica nueva)
        {
            CondicionActual = nueva;
            Notificar();
        }
    }
}
