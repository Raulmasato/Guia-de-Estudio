using BLL;
using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Usuario: " + LoginService.UsuarioLogueado.Nombre;

            // El menú se arma SOLO con los perfiles del usuario:
            // lo que no tiene, no se crea (no es visible).
            foreach (Componente perfil in LoginService.UsuarioLogueado.Perfiles)
            {
                menuPrincipal.Items.Add(CrearItem(perfil));
            }
        }

        // Recorre el Composite de forma RECURSIVA:
        // Familia → submenú con sus hijos / Patente → opción que se puede clickear
        private ToolStripMenuItem CrearItem(Componente componente)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(componente.Nombre);

            if (componente is Patente)
            {
                item.Click += (s, e) => MessageBox.Show("Abriendo: " + componente.Nombre);
            }
            else
            {
                foreach (Componente hijo in componente.ObtenerHijos())
                {
                    item.DropDownItems.Add(CrearItem(hijo));
                }
            }

            return item;
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Cierra con "Cerrar sesión" o con la X: en los dos casos es logout
            LoginService.Logout();
        }
    }
}
