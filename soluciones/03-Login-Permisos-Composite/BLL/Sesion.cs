using Domain;

namespace BLL
{
    /// <summary>
    /// SINGLETON (creacional): hay UNA sola sesión en la aplicación de escritorio.
    /// Cualquier formulario puede preguntar quién está logueado.
    /// </summary>
    public sealed class Sesion
    {
        private static readonly Sesion _instancia = new Sesion();

        private Sesion() { }

        public static Sesion Instancia
        {
            get { return _instancia; }
        }

        public Usuario UsuarioActual { get; private set; }

        public bool EstaLogueado
        {
            get { return UsuarioActual != null; }
        }

        // internal: solo la BLL puede abrir/cerrar la sesión (la UI no).
        internal void Iniciar(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        internal void Cerrar()
        {
            UsuarioActual = null;
        }
    }
}
