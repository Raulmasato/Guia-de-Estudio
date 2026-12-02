using System;
using System.Windows.Forms;
using Domain;
using BLL;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly LoginBLL _loginBLL = new LoginBLL();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                _loginBLL.Login(txtUsuario.Text, txtPassword.Text);
                DialogResult = DialogResult.OK;   // cierra el form y avisa a Program que entró
            }
            catch (ReglaDeNegocioException ex)
            {
                lblError.Text = ex.Message;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
