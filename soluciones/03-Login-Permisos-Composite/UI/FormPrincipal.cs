using System;
using System.Windows.Forms;
using Domain;
using BLL;

namespace UI
{
    public partial class FormPrincipal : Form
    {
        private readonly PermisoBLL _permisoBLL = new PermisoBLL();
        private readonly LoginBLL _loginBLL = new LoginBLL();

        public FormPrincipal()
        {
            InitializeComponent();
        }

        /// <summary>Program lo consulta para saber si tiene que volver a mostrar el login.</summary>
        public bool CerroSesion { get; private set; }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Usuario: " + Sesion.Instancia.UsuarioActual.NombreUsuario;
            GenerarMenu();
        }

        // ---------- Generación del menú según el perfil (recorrido del Composite) ----------

        private void GenerarMenu()
        {
            // Solo se agregan los permisos que TIENE el usuario: lo que no tiene, no existe en el menú.
            foreach (Componente permiso in _permisoBLL.ObtenerPermisosDelUsuarioActual())
            {
                menuPrincipal.Items.Add(CrearItem(permiso));
            }
        }

        /// <summary>Recursivo: una Familia es un submenú, una Patente es una opción clickeable.</summary>
        private ToolStripMenuItem CrearItem(Componente componente)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(componente.Nombre);

            Patente patente = componente as Patente;
            if (patente != null)
            {
                item.Tag = patente.Codigo;
                item.Click += AbrirFuncionalidad;
            }
            else
            {
                foreach (Componente hijo in componente.Hijos)
                {
                    item.DropDownItems.Add(CrearItem(hijo));
                }
            }
            return item;
        }

        private void AbrirFuncionalidad(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            string codigo = (string)item.Tag;

            // Doble control: aunque el botón exista, la BLL verifica el permiso.
            if (!_permisoBLL.TienePermiso(codigo))
            {
                MessageBox.Show("Acceso denegado.", "Permisos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // En un sistema real acá se abre el formulario de esa funcionalidad.
            MessageBox.Show("Abriendo: " + item.Text + " (" + codigo + ")", "Funcionalidad");
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _loginBLL.Logout();
            CerroSesion = true;
            Close();
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Si cerró con la X, igual cerramos la sesión.
            if (!CerroSesion && Sesion.Instancia.EstaLogueado)
                _loginBLL.Logout();
        }
    }
}
