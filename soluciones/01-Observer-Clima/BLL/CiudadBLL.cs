using System.Collections.Generic;
using Domain;
using DAL;

namespace BLL
{
    /// <summary>
    /// Reglas de negocio de las ciudades. La UI SOLO habla con esta clase.
    /// Una BLL "completa" valida, coordina el dominio y usa la DAL.
    /// </summary>
    public class CiudadBLL
    {
        private const decimal TemperaturaMinima = -90m;
        private const decimal TemperaturaMaxima = 60m;

        private readonly IRepositorio<Ciudad> _repositorio;

        // Constructor que usa la UI.
        public CiudadBLL() : this(BaseDeDatosMemoria.Instancia.Ciudades) { }

        // Permite pasarle otro repositorio (por ejemplo, uno SQL) sin tocar la BLL.
        public CiudadBLL(IRepositorio<Ciudad> repositorio)
        {
            _repositorio = repositorio;
        }

        public Ciudad Registrar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ReglaDeNegocioException("El nombre de la ciudad es obligatorio.");

            if (_repositorio.BuscarPorNombre(nombre) != null)
                throw new ReglaDeNegocioException("La ciudad " + nombre + " ya existe.");

            Ciudad ciudad = new Ciudad(nombre.Trim());
            _repositorio.Agregar(ciudad);
            return ciudad;
        }

        public Ciudad Obtener(string nombre)
        {
            Ciudad ciudad = _repositorio.BuscarPorNombre(nombre);
            if (ciudad == null)
                throw new ReglaDeNegocioException("La ciudad " + nombre + " no existe.");
            return ciudad;
        }

        public List<Ciudad> ObtenerTodas()
        {
            return _repositorio.ObtenerTodos();
        }

        /// <summary>Caso de uso: llega un nuevo reporte del clima → se avisa a los suscriptos.</summary>
        public void ReportarClima(string nombreCiudad, string descripcion, decimal temperatura)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ReglaDeNegocioException("La descripción del clima es obligatoria.");

            if (temperatura < TemperaturaMinima || temperatura > TemperaturaMaxima)
                throw new ReglaDeNegocioException("Temperatura fuera de rango.");

            Ciudad ciudad = Obtener(nombreCiudad);
            ciudad.CambiarCondicion(new CondicionMeteorologica(ciudad.Nombre, descripcion, temperatura));
        }
    }
}
