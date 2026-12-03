using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    /// <summary>Contrato de persistencia. La BLL depende de ESTO, no de la clase concreta.</summary>
    public interface IRepositorio<T> where T : IEntidadConNombre
    {
        void Agregar(T entidad);
        void Eliminar(T entidad);
        T BuscarPorNombre(string nombre);
        List<T> ObtenerTodos();
    }

    /// <summary>Persistencia en memoria (lo que pide el parcial).</summary>
    public class RepositorioMemoria<T> : IRepositorio<T> where T : IEntidadConNombre
    {
        private readonly List<T> _datos = new List<T>();

        public void Agregar(T entidad)
        {
            _datos.Add(entidad);
        }

        public void Eliminar(T entidad)
        {
            _datos.Remove(entidad);
        }

        public T BuscarPorNombre(string nombre)
        {
            // Gracias a IEntidadConNombre no hace falta reflection.
            return _datos.FirstOrDefault(e =>
                string.Equals(e.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
        }

        public List<T> ObtenerTodos()
        {
            return new List<T>(_datos);   // copia: nadie modifica la lista interna desde afuera
        }
    }

    /// <summary>
    /// SINGLETON: una única "base de datos en memoria" compartida por toda la aplicación.
    /// Así CiudadBLL y UsuarioBLL ven los mismos datos.
    /// </summary>
    public sealed class BaseDeDatosMemoria
    {
        private static readonly BaseDeDatosMemoria _instancia = new BaseDeDatosMemoria();

        private BaseDeDatosMemoria()   // constructor privado: nadie hace "new"
        {
            Ciudades = new RepositorioMemoria<Ciudad>();
            Usuarios = new RepositorioMemoria<Usuario>();
        }

        public static BaseDeDatosMemoria Instancia
        {
            get { return _instancia; }
        }

        public IRepositorio<Ciudad> Ciudades { get; private set; }
        public IRepositorio<Usuario> Usuarios { get; private set; }
    }
}
