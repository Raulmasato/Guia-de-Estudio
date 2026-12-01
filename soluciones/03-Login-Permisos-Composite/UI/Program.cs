using System;
using System.Windows.Forms;

namespace UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Ciclo: login → pantalla principal → (cerrar sesión) → login de nuevo.
            // Así se puede mostrar el acceso de DOS usuarios distintos en la misma ejecución.
            while (true)
            {
                using (FormLogin login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;   // cerró la ventana de login: fin del programa
                }

                using (FormPrincipal principal = new FormPrincipal())
                {
                    principal.ShowDialog();
                    if (!principal.CerroSesion)
                        return;   // cerró la ventana principal sin "Cerrar sesión": fin
                }
            }
        }
    }
}
