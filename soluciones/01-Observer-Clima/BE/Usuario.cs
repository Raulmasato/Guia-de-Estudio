using System.Collections.Generic;

namespace BE
{
    /// <summary>
    /// OBSERVADOR CONCRETO. Guarda las notificaciones en vez de escribir en consola:
    /// la entidad no sabe nada de la pantalla (eso es de la UI) y así se puede testear.
    /// </summary>
    public class Usuario : IObservador, IEntidadConNombre
    {
        private readonly List<CondicionMeteorologica> _notificaciones = new List<CondicionMeteorologica>();

        public Usuario(string nombre)
        {
            Nombre = nombre;
        }

        public string Nombre { get; private set; }

        public IReadOnlyList<CondicionMeteorologica> Notificaciones
        {
            get { return _notificaciones.AsReadOnly(); }
        }

        public void Actualizar(CondicionMeteorologica condicion)
        {
            _notificaciones.Add(condicion);
        }
    }
}
