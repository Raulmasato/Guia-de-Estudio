using System;

namespace Domain
{
    /// <summary>El "mensaje" que viaja del sujeto a los observadores.</summary>
    public class CondicionMeteorologica
    {
        public CondicionMeteorologica(string ciudad, string descripcion, decimal temperatura)
        {
            Ciudad = ciudad;
            Descripcion = descripcion;
            Temperatura = temperatura;
            Fecha = DateTime.Now;
        }

        public string Ciudad { get; private set; }
        public string Descripcion { get; private set; }
        public decimal Temperatura { get; private set; }
        public DateTime Fecha { get; private set; }

        public override string ToString()
        {
            return Ciudad + ": " + Descripcion + " (" + Temperatura + " °C)";
        }
    }
}
