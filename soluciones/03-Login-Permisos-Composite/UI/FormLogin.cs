using BLL;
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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                LoginService.Login(txtUsuario.Text, txtPassword.Text);

                // Oculto el login, abro la pantalla principal y espero a que se cierre (logout)
                this.Hide();
                FormPrincipal principal = new FormPrincipal();
                principal.ShowDialog();

                // Volvió del logout: muestro el login otra vez para que entre otro usuario
                txtUsuario.Clear();
                txtPassword.Clear();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
