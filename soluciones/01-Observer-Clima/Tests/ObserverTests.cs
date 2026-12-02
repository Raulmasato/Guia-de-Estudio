using BE;
using BLL;
using DAL;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    // Estructura de cada test: Arrange (preparar) - Act (ejecutar) - Assert (verificar)
    // Nombre: Metodo_Escenario_ResultadoEsperado

    [TestClass]
    public class ObserverTests
    {
        [TestMethod]
        public void CambiarCondicion_ConDosSuscriptos_AmbosRecibenLaNotificacion()
        {
            // Arrange
            Ciudad ciudad = new Ciudad("Rosario");
            Usuario ana = new Usuario("Ana");
            Usuario beto = new Usuario("Beto");
            ciudad.Suscribir(ana);
            ciudad.Suscribir(beto);

            // Act
            ciudad.CambiarCondicion(new CondicionMeteorologica("Rosario", "Lluvia", 15));

            // Assert
            Assert.AreEqual(1, ana.Notificaciones.Count);
            Assert.AreEqual(1, beto.Notificaciones.Count);
            Assert.AreEqual("Lluvia", ana.Notificaciones[0].Descripcion);
        }

        [TestMethod]
        public void CambiarCondicion_UsuarioDesuscripto_NoRecibeNada()
        {
            Ciudad ciudad = new Ciudad("Rosario");
            Usuario ana = new Usuario("Ana");
            ciudad.Suscribir(ana);
            ciudad.Desuscribir(ana);

            ciudad.CambiarCondicion(new CondicionMeteorologica("Rosario", "Sol", 30));

            Assert.AreEqual(0, ana.Notificaciones.Count);
        }

        [TestMethod]
        public void Suscribir_DosVecesElMismo_SeNotificaUnaSolaVez()
        {
            Ciudad ciudad = new Ciudad("Rosario");
            Usuario ana = new Usuario("Ana");
            ciudad.Suscribir(ana);
            ciudad.Suscribir(ana);

            ciudad.CambiarCondicion(new CondicionMeteorologica("Rosario", "Sol", 30));

            Assert.AreEqual(1, ciudad.CantidadSuscriptos);
            Assert.AreEqual(1, ana.Notificaciones.Count);
        }

        [TestMethod]
        public void CambiarCondicion_GuardaElEstadoEnElSujeto()
        {
            Ciudad ciudad = new Ciudad("Rosario");

            ciudad.CambiarCondicion(new CondicionMeteorologica("Rosario", "Niebla", 10));

            Assert.AreEqual("Niebla", ciudad.CondicionActual.Descripcion);
        }
    }

    [TestClass]
    public class BLLTests
    {
        private CiudadBLL _ciudades;
        private UsuarioBLL _usuarios;

        // Se ejecuta ANTES de cada test: repositorios nuevos = tests independientes.
        [TestInitialize]
        public void Inicializar()
        {
            _ciudades = new CiudadBLL(new RepositorioMemoria<Ciudad>());
            _usuarios = new UsuarioBLL(new RepositorioMemoria<Usuario>(), _ciudades);
            _ciudades.Registrar("Córdoba");
            _usuarios.Registrar("Juan");
        }

        [TestMethod]
        public void Registrar_CiudadDuplicada_LanzaReglaDeNegocio()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _ciudades.Registrar("córdoba"));
        }

        [TestMethod]
        public void Registrar_NombreVacio_LanzaReglaDeNegocio()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _ciudades.Registrar("  "));
        }

        [TestMethod]
        public void ReportarClima_TemperaturaFueraDeRango_LanzaReglaDeNegocio()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _ciudades.ReportarClima("Córdoba", "Sol", 99));
        }

        [TestMethod]
        public void ReportarClima_CiudadInexistente_LanzaReglaDeNegocio()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _ciudades.ReportarClima("Narnia", "Sol", 20));
        }

        [TestMethod]
        public void ReportarClima_UsuarioSuscripto_RecibeNotificacion()
        {
            _usuarios.Suscribir("Juan", "Córdoba");

            _ciudades.ReportarClima("Córdoba", "Viento", 18);

            Assert.AreEqual(1, _usuarios.ObtenerNotificaciones("Juan").Count);
            Assert.AreEqual(18m, _usuarios.ObtenerNotificaciones("Juan")[0].Temperatura);
        }

        [TestMethod]
        public void Suscribir_YaSuscripto_LanzaReglaDeNegocio()
        {
            _usuarios.Suscribir("Juan", "Córdoba");

            Assert.ThrowsException<ReglaDeNegocioException>(() => _usuarios.Suscribir("Juan", "Córdoba"));
        }

        [TestMethod]
        public void Desuscribir_NoSuscripto_LanzaReglaDeNegocio()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _usuarios.Desuscribir("Juan", "Córdoba"));
        }
    }
}
