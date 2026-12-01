using System;
using System.IO;
using BE;
using BLL;
using DAL;
using DAL.Externos;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class DecoratorTests
    {
        [TestMethod]
        public void FiltroSeveridad_LogMenorALaMinima_NoSeGuarda()
        {
            ILogger destino = new LoggerMemoria();
            ILogger logger = new FiltroSeveridadDecorator(destino, Severidad.Media);

            logger.Store(new Log("detalle", Severidad.Baja));

            Assert.AreEqual(0, destino.GetAll().Count);
        }

        [TestMethod]
        public void FiltroSeveridad_LogIgualOMayor_SeGuarda()
        {
            ILogger destino = new LoggerMemoria();
            ILogger logger = new FiltroSeveridadDecorator(destino, Severidad.Media);

            logger.Store(new Log("medio", Severidad.Media));
            logger.Store(new Log("alto", Severidad.Alta));

            Assert.AreEqual(2, destino.GetAll().Count);
        }

        [TestMethod]
        public void Consola_Store_EscribeYTambienDelega()
        {
            StringWriter salida = new StringWriter();
            ILogger destino = new LoggerMemoria();
            ILogger logger = new ConsolaDecorator(destino, salida);

            logger.Store(new Log("hola", Severidad.Alta));

            StringAssert.Contains(salida.ToString(), "hola");
            Assert.AreEqual(1, destino.GetAll().Count);
        }

        [TestMethod]
        public void Decoradores_Apilados_FiltroAfueraEvitaQueSeMuestreLoDescartado()
        {
            StringWriter salida = new StringWriter();
            ILogger destino = new LoggerMemoria();
            ILogger logger = new FiltroSeveridadDecorator(new ConsolaDecorator(destino, salida), Severidad.Alta);

            logger.Store(new Log("no importante", Severidad.Baja));
            logger.Store(new Log("importante", Severidad.Alta));

            Assert.AreEqual(1, destino.GetAll().Count);
            Assert.IsFalse(salida.ToString().Contains("no importante"));
        }

        [TestMethod]
        public void Decorador_ComponenteNulo_LanzaExcepcion()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ConsolaDecorator(null));
        }
    }

    [TestClass]
    public class AdapterTests
    {
        private string _ruta;

        [TestInitialize]
        public void Inicializar()
        {
            _ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
        }

        [TestCleanup]
        public void Limpiar()
        {
            if (File.Exists(_ruta)) File.Delete(_ruta);
        }

        [TestMethod]
        public void ArchivoAdapter_GuardarYLeer_DevuelveLosMismosDatos()
        {
            ILogger logger = new ArchivoLoggerAdapter(new ArchivoDeTexto(_ruta));
            DateTime fecha = new DateTime(2026, 12, 1, 10, 30, 0);

            logger.Store(new Log("error | con barra", Severidad.Alta, fecha));
            Log leido = logger.GetAll()[0];

            Assert.AreEqual("error | con barra", leido.Mensaje);
            Assert.AreEqual(Severidad.Alta, leido.Severidad);
            Assert.AreEqual(fecha, leido.Fecha);
        }

        [TestMethod]
        public void ArchivoAdapter_ArchivoInexistente_DevuelveListaVacia()
        {
            ILogger logger = new ArchivoLoggerAdapter(new ArchivoDeTexto(_ruta));

            Assert.AreEqual(0, logger.GetAll().Count);
        }

        [TestMethod]
        public void SqlAdapter_GuardarYLeer_DevuelveLosMismosDatos()
        {
            ILogger logger = new SqlLoggerAdapter(new MotorSqlSimulado());

            logger.Store(new Log("a", Severidad.Baja));
            logger.Store(new Log("b", Severidad.Media));

            Assert.AreEqual(2, logger.GetAll().Count);
            Assert.AreEqual(Severidad.Media, logger.GetAll()[1].Severidad);
        }
    }

    [TestClass]
    public class FactoryTests
    {
        [TestMethod]
        public void Crear_Memoria_DevuelveLoggerMemoria()
        {
            Assert.IsInstanceOfType(LoggerFactory.Crear(TipoLogger.Memoria), typeof(LoggerMemoria));
        }

        [TestMethod]
        public void Crear_Archivo_DevuelveAdapterDeArchivo()
        {
            Assert.IsInstanceOfType(LoggerFactory.Crear(TipoLogger.Archivo, "x.txt"), typeof(ArchivoLoggerAdapter));
        }

        [TestMethod]
        public void Crear_BaseDeDatos_DevuelveAdapterSql()
        {
            Assert.IsInstanceOfType(LoggerFactory.Crear(TipoLogger.BaseDeDatos), typeof(SqlLoggerAdapter));
        }

        [TestMethod]
        public void Crear_ConFiltroYConsola_DevuelveDecoradoConFiltroAfuera()
        {
            ILogger logger = LoggerFactory.Crear(TipoLogger.Memoria, null, Severidad.Alta, true);

            Assert.IsInstanceOfType(logger, typeof(FiltroSeveridadDecorator));
        }

        [TestMethod]
        public void Crear_SinOpciones_NoDecora()
        {
            ILogger logger = LoggerFactory.Crear(TipoLogger.Memoria, null, Severidad.Baja, false);

            Assert.IsInstanceOfType(logger, typeof(LoggerMemoria));
        }
    }

    [TestClass]
    public class LogBLLTests
    {
        [TestMethod]
        public void Registrar_MensajeVacio_LanzaReglaDeNegocio()
        {
            LogBLL bll = new LogBLL(new LoggerMemoria());

            Assert.ThrowsException<ReglaDeNegocioException>(() => bll.Registrar("   ", Severidad.Alta));
        }

        [TestMethod]
        public void Registrar_MensajeMuyLargo_LanzaReglaDeNegocio()
        {
            LogBLL bll = new LogBLL(new LoggerMemoria());

            Assert.ThrowsException<ReglaDeNegocioException>(() => bll.Registrar(new string('x', 501), Severidad.Alta));
        }

        [TestMethod]
        public void ObtenerPorSeveridad_DevuelveSoloLosDeEsaSeveridad()
        {
            LogBLL bll = new LogBLL(new LoggerMemoria());
            bll.Registrar("1", Severidad.Baja);
            bll.Registrar("2", Severidad.Alta);
            bll.Registrar("3", Severidad.Alta);

            Assert.AreEqual(2, bll.ObtenerPorSeveridad(Severidad.Alta).Count);
        }
    }
}
