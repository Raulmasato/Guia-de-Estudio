using System;
using BE;
using BLL;
using DAL;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Servicios;

namespace Tests
{
    [TestClass]
    public class CompositeTests
    {
        private Patente _altaVenta;
        private Patente _consultaVenta;
        private Patente _reportes;
        private Familia _ventas;
        private Familia _perfil;

        [TestInitialize]
        public void Inicializar()
        {
            _altaVenta = new Patente(1, "Alta venta", "VENTA_ALTA");
            _consultaVenta = new Patente(2, "Consulta venta", "VENTA_CONSULTA");
            _reportes = new Patente(3, "Reportes", "REPORTES");
            _ventas = new Familia(10, "Ventas");
            _ventas.Agregar(_altaVenta);
            _ventas.Agregar(_consultaVenta);
            _perfil = new Familia(20, "Perfil");
            _perfil.Agregar(_ventas);       // compuesta dentro de compuesta
            _perfil.Agregar(_reportes);
        }

        [TestMethod]
        public void ObtenerPatentes_FamiliaAnidada_DevuelveTodasLasHojas()
        {
            Assert.AreEqual(3, _perfil.ObtenerPatentes().Count);
        }

        [TestMethod]
        public void Contiene_PatenteEnNivelProfundo_DevuelveTrue()
        {
            Assert.IsTrue(_perfil.Contiene(_altaVenta));
        }

        [TestMethod]
        public void Agregar_Repetido_LanzaExcepcion()
        {
            Assert.ThrowsException<InvalidOperationException>(() => _ventas.Agregar(_altaVenta));
        }

        [TestMethod]
        public void Agregar_GeneraCiclo_LanzaExcepcion()
        {
            // Perfil ya contiene Ventas; meter Perfil dentro de Ventas sería un ciclo.
            Assert.ThrowsException<InvalidOperationException>(() => _ventas.Agregar(_perfil));
        }

        [TestMethod]
        public void Agregar_ASiMisma_LanzaExcepcion()
        {
            Assert.ThrowsException<InvalidOperationException>(() => _ventas.Agregar(_ventas));
        }

        [TestMethod]
        public void Agregar_EnUnaPatente_LanzaExcepcion()
        {
            Assert.ThrowsException<InvalidOperationException>(() => _reportes.Agregar(_altaVenta));
        }

        [TestMethod]
        public void Usuario_ConDosPerfilesQueSeSolapan_NoRepitePatentes()
        {
            Usuario u = new Usuario(1, "x", "hash");
            u.AsignarPermiso(_perfil);
            u.AsignarPermiso(_ventas);   // ya incluida dentro de _perfil

            Assert.AreEqual(3, u.ObtenerPatentes().Count);
        }

        [TestMethod]
        public void TienePermiso_PatenteQueNoTiene_DevuelveFalse()
        {
            Usuario u = new Usuario(1, "x", "hash");
            u.AsignarPermiso(_ventas);

            Assert.IsTrue(u.TienePermiso("VENTA_ALTA"));
            Assert.IsFalse(u.TienePermiso("REPORTES"));
        }
    }

    [TestClass]
    public class LoginTests
    {
        private LoginBLL _login;

        [TestInitialize]
        public void Inicializar()
        {
            IUsuarioRepositorio repo = new UsuarioRepositorioMemoria();
            Usuario ana = new Usuario(1, "ana", Encriptador.Hash("clave1"));
            ana.AsignarPermiso(new Patente(1, "Reportes", "REPORTES"));
            repo.Agregar(ana);
            _login = new LoginBLL(repo);
        }

        // La sesión es un Singleton: hay que dejarla limpia para el próximo test.
        [TestCleanup]
        public void Limpiar()
        {
            if (Sesion.Instancia.EstaLogueado) _login.Logout();
        }

        [TestMethod]
        public void Login_CredencialesCorrectas_IniciaSesion()
        {
            _login.Login("ana", "clave1");

            Assert.IsTrue(Sesion.Instancia.EstaLogueado);
            Assert.AreEqual("ana", Sesion.Instancia.UsuarioActual.NombreUsuario);
        }

        [TestMethod]
        public void Login_PasswordIncorrecta_LanzaExcepcionYNoIniciaSesion()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _login.Login("ana", "mala"));
            Assert.IsFalse(Sesion.Instancia.EstaLogueado);
        }

        [TestMethod]
        public void Login_UsuarioInexistente_LanzaExcepcion()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _login.Login("pepe", "clave1"));
        }

        [TestMethod]
        public void Login_CamposVacios_LanzaExcepcion()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _login.Login("", ""));
        }

        [TestMethod]
        public void Login_ConSesionYaIniciada_LanzaExcepcion()
        {
            _login.Login("ana", "clave1");

            Assert.ThrowsException<ReglaDeNegocioException>(() => _login.Login("ana", "clave1"));
        }

        [TestMethod]
        public void Logout_ConSesion_CierraSesion()
        {
            _login.Login("ana", "clave1");

            _login.Logout();

            Assert.IsFalse(Sesion.Instancia.EstaLogueado);
        }

        [TestMethod]
        public void Logout_SinSesion_LanzaExcepcion()
        {
            Assert.ThrowsException<ReglaDeNegocioException>(() => _login.Logout());
        }

        [TestMethod]
        public void PermisoBLL_UsuarioLogueado_RespondeSegunSusPermisos()
        {
            PermisoBLL permisos = new PermisoBLL();
            Assert.IsFalse(permisos.TienePermiso("REPORTES"));   // sin sesión: nada

            _login.Login("ana", "clave1");

            Assert.IsTrue(permisos.TienePermiso("REPORTES"));
            Assert.IsFalse(permisos.TienePermiso("ADMIN_USUARIOS"));
        }

        [TestMethod]
        public void DatosDePrueba_VendedorNoVeSeguridad_AdminSi()
        {
            IUsuarioRepositorio repo = BaseDeDatosMemoria.Instancia.Usuarios;

            Assert.IsTrue(repo.BuscarPorNombre("admin").TienePermiso("ADMIN_USUARIOS"));
            Assert.IsFalse(repo.BuscarPorNombre("vendedor").TienePermiso("ADMIN_USUARIOS"));
            Assert.IsTrue(repo.BuscarPorNombre("supervisor").TienePermiso("REPORTES"));
        }

        [TestMethod]
        public void Encriptador_MismoTexto_MismoHashYDistintoDelOriginal()
        {
            Assert.AreEqual(Encriptador.Hash("abc"), Encriptador.Hash("abc"));
            Assert.AreNotEqual("abc", Encriptador.Hash("abc"));
        }
    }
}
