
namespace DOMAIN
{
    public class Ciudad 
    {
        private List<IObservador> usuarios = new List<IObservador>();
        public string Nombre { get; private set; }
        public Ciudad(string nombre)
        {
            Nombre = nombre;
        }

        public void Suscribir(IObservador observador)
        {
            usuarios.Add(observador);
        }
        public void Desuscribir(IObservador observador)
        {
            usuarios.Remove(observador);
        }
        public void Notificar(CondicionesMeteorologicas condicion)
        {
            foreach (var usuario in usuarios)
            {
                usuario.Actualizar(condicion);
            }
        }
        public void ActualizarCondicion(string nombre,string condicion)
        {
            CondicionesMeteorologicas clima = new CondicionesMeteorologicas(nombre ,condicion);
            Notificar(clima);
        }

       
    }
}
