using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class SuscripcionService
    {
        public static void Suscribir(Usuario usuario, Ciudad ciudad)
        {
            MemoryRepository.Suscribir(ciudad, usuario);
        }

        public static void Desuscribir(Usuario usuario, Ciudad ciudad)
        {
            MemoryRepository.Desuscribir(ciudad, usuario);
        }
    }
}
