using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    public class Usuario
    {
        private readonly List<Componente> _permisos = new List<Componente>();

        public Usuario(int id, string nombreUsuario, string passwordHash)
        {
            Id = id;
            NombreUsuario = nombreUsuario;
            PasswordHash = passwordHash;
        }

        public int Id { get; private set; }
        public string NombreUsuario { get; private set; }
        public string PasswordHash { get; private set; }

        /// <summary>Perfiles (familias) y/o patentes sueltas asignadas al usuario. Puede tener varios.</summary>
        public IList<Componente> Permisos
        {
            get { return _permisos.AsReadOnly(); }
        }

        public void AsignarPermiso(Componente permiso)
        {
            if (permiso == null) throw new ArgumentNullException("permiso");
            if (!_permisos.Contains(permiso)) _permisos.Add(permiso);
        }

        public void QuitarPermiso(Componente permiso)
        {
            _permisos.Remove(permiso);
        }

        /// <summary>Unión (sin repetidos) de todas las patentes de todos sus perfiles.</summary>
        public List<Patente> ObtenerPatentes()
        {
            return _permisos.SelectMany(p => p.ObtenerPatentes()).Distinct().ToList();
        }

        public bool TienePermiso(string codigoPatente)
        {
            return ObtenerPatentes().Any(p => p.Codigo == codigoPatente);
        }
    }

    public class ReglaDeNegocioException : Exception
    {
        public ReglaDeNegocioException(string mensaje) : base(mensaje) { }
    }
}
