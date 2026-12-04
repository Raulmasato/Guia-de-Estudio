using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    // PATRÓN OBSERVER - SUJETO
    // Cuando cambia el clima de una ciudad, avisa a todos sus suscriptos.
    public static class ClimaService
    {
        public static void AgregarCiudad(Ciudad ciudad)
        {
            MemoryRepository.AgregarCiudad(ciudad);
        }

        public static List<Ciudad> ObtenerCiudades()
        {
            return MemoryRepository.ObtenerCiudades();
        }

        public static void ActualizarClima(Ciudad ciudad, Clima clima)
        {
            // Regla de negocio: temperatura posible
            if (clima.Temperatura < -90 || clima.Temperatura > 60)
                throw new Exception("Temperatura fuera de rango");

            ciudad.ClimaActual = clima;   // cambia el estado...
            Notificar(ciudad, clima);     // ...y se notifica
        }

        private static void Notificar(Ciudad ciudad, Clima clima)
        {
            foreach (Usuario usuario in MemoryRepository.ObtenerSuscriptos(ciudad))
            {
                usuario.Actualizar(ciudad, clima);
            }
        }
    }
}
