using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // Persistencia en memoria: los datos viven mientras el programa está abierto.
    public static class MemoryRepository
    {
        private static List<Ciudad> ciudades = new List<Ciudad>();

        // Para cada ciudad, la lista de usuarios suscriptos
        private static Dictionary<Ciudad, List<Usuario>> suscripciones = new Dictionary<Ciudad, List<Usuario>>();

        public static void AgregarCiudad(Ciudad ciudad)
        {
            foreach (Ciudad item in ciudades)
            {
                if (item.Nombre == ciudad.Nombre)
                    throw new Exception("La ciudad " + ciudad.Nombre + " ya existe");
            }

            ciudades.Add(ciudad);
            suscripciones.Add(ciudad, new List<Usuario>());   // arranca sin suscriptos
        }

        public static List<Ciudad> ObtenerCiudades()
        {
            return ciudades;
        }

        public static void Suscribir(Ciudad ciudad, Usuario usuario)
        {
            foreach (Usuario item in suscripciones[ciudad])
            {
                if (item.Id == usuario.Id)
                    throw new Exception(usuario.Nombre + " ya está suscripto a " + ciudad.Nombre);
            }

            suscripciones[ciudad].Add(usuario);
        }

        public static void Desuscribir(Ciudad ciudad, Usuario usuario)
        {
            suscripciones[ciudad].Remove(usuario);
        }

        public static List<Usuario> ObtenerSuscriptos(Ciudad ciudad)
        {
            return suscripciones[ciudad];
        }
    }
}
