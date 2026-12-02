using System.Collections.Generic;
using Domain;
using DAL;
using Servicios;

namespace BLL
{
    public class LoginBLL
    {
        private const string MensajeCredencialesInvalidas = "Usuario o contraseña incorrectos.";
        private readonly IUsuarioRepositorio _usuarios;

        public LoginBLL() : this(BaseDeDatosMemoria.Instancia.Usuarios) { }

        public LoginBLL(IUsuarioRepositorio usuarios)
        {
            _usuarios = usuarios;
        }

        public Usuario Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(password))
                throw new ReglaDeNegocioException("Debe ingresar usuario y contraseña.");

            if (Sesion.Instancia.EstaLogueado)
                throw new ReglaDeNegocioException("Ya hay una sesión iniciada. Cierre sesión primero.");

            Usuario usuario = _usuarios.BuscarPorNombre(nombreUsuario.Trim());

            // Mismo mensaje si no existe o si la clave está mal: no le damos pistas a un atacante.
            if (usuario == null || usuario.PasswordHash != Encriptador.Hash(password))
                throw new ReglaDeNegocioException(MensajeCredencialesInvalidas);

            Sesion.Instancia.Iniciar(usuario);
            return usuario;
        }

        public void Logout()
        {
            if (!Sesion.Instancia.EstaLogueado)
                throw new ReglaDeNegocioException("No hay ninguna sesión iniciada.");

            Sesion.Instancia.Cerrar();
        }
    }

    public class PermisoBLL
    {
        /// <summary>Lo que la UI recorre para armar el menú (árbol Composite).</summary>
        public IList<Componente> ObtenerPermisosDelUsuarioActual()
        {
            if (!Sesion.Instancia.EstaLogueado)
                return new List<Componente>();
            return Sesion.Instancia.UsuarioActual.Permisos;
        }

        public bool TienePermiso(string codigoPatente)
        {
            return Sesion.Instancia.EstaLogueado && Sesion.Instancia.UsuarioActual.TienePermiso(codigoPatente);
        }
    }
}
