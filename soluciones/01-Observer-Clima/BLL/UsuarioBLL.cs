using System.Collections.Generic;
using Domain;
using DAL;

namespace BLL
{
    public class UsuarioBLL
    {
        private readonly IRepositorio<Usuario> _usuarios;
        private readonly CiudadBLL _ciudadBLL;

        public UsuarioBLL() : this(BaseDeDatosMemoria.Instancia.Usuarios, new CiudadBLL()) { }

        public UsuarioBLL(IRepositorio<Usuario> usuarios, CiudadBLL ciudadBLL)
        {
            _usuarios = usuarios;
            _ciudadBLL = ciudadBLL;
        }

        public Usuario Registrar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ReglaDeNegocioException("El nombre del usuario es obligatorio.");

            if (_usuarios.BuscarPorNombre(nombre) != null)
                throw new ReglaDeNegocioException("El usuario " + nombre + " ya existe.");

            Usuario usuario = new Usuario(nombre.Trim());
            _usuarios.Agregar(usuario);
            return usuario;
        }

        public Usuario Obtener(string nombre)
        {
            Usuario usuario = _usuarios.BuscarPorNombre(nombre);
            if (usuario == null)
                throw new ReglaDeNegocioException("El usuario " + nombre + " no existe.");
            return usuario;
        }

        public void Suscribir(string nombreUsuario, string nombreCiudad)
        {
            Usuario usuario = Obtener(nombreUsuario);
            Ciudad ciudad = _ciudadBLL.Obtener(nombreCiudad);

            if (ciudad.EstaSuscripto(usuario))
                throw new ReglaDeNegocioException(usuario.Nombre + " ya está suscripto a " + ciudad.Nombre + ".");

            ciudad.Suscribir(usuario);
        }

        public void Desuscribir(string nombreUsuario, string nombreCiudad)
        {
            Usuario usuario = Obtener(nombreUsuario);
            Ciudad ciudad = _ciudadBLL.Obtener(nombreCiudad);

            if (!ciudad.EstaSuscripto(usuario))
                throw new ReglaDeNegocioException(usuario.Nombre + " no está suscripto a " + ciudad.Nombre + ".");

            ciudad.Desuscribir(usuario);
        }

        public IReadOnlyList<CondicionMeteorologica> ObtenerNotificaciones(string nombreUsuario)
        {
            return Obtener(nombreUsuario).Notificaciones;
        }
    }
}
