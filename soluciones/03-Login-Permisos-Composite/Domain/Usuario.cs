using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Usuario
    {
        public string Nombre { get; set; }

        public string Password { get; set; }

        // Su/sus perfil/es: cada uno puede ser una Familia o una Patente suelta
        public List<Componente> Perfiles { get; set; }

        public Usuario()
        {
            Perfiles = new List<Componente>();
        }
    }
}
