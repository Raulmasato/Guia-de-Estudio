using DAL;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class LoginService
    {
        // El usuario que está logueado (null = nadie)
        public static Usuario UsuarioLogueado { get; private set; }

        public static void Login(string nombre, string password)
        {
            Usuario usuario = UsuarioRepository.BuscarPorNombre(nombre);

            if (usuario == null || usuario.Password != password)
                throw new Exception("Usuario o contraseña incorrectos");

            UsuarioLogueado = usuario;
        }

        public static void Logout()
        {
            UsuarioLogueado = null;
        }
    }
}
