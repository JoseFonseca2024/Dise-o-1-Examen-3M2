using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Forms;
using SistemaComercialContableAPP.Forms.CrearUsuarioIncial;
using SistemaComercialContableAPP.Models.Dto.Login;
using System.Windows.Forms;

namespace SistemaComercialContableAPP
{
    public partial class LoginForm : Form
    {
        private readonly APIClient _apiClient;
        public LoginForm()
        {
            InitializeComponent();
            _apiClient = new APIClient();
        }

        private void ibtnVerContra_Click(object sender, EventArgs e)
        {
            if (txtContra.UseSystemPasswordChar == true)
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.EyeLowVision;
                txtContra.UseSystemPasswordChar = false;
            }
            else
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
                txtContra.UseSystemPasswordChar = true;
            }
        }

        private void lnllblCrearUsuario_LinkClicked(object sender, EventArgs e)
        {
            var form = new RegistroInicial(_apiClient);
            form.ShowDialog();
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("El nombre de usuario es requerido para iniciar sesion", "Sin nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtContra.Text))
            {
                MessageBox.Show("La clave es requerida para iniciar sesion", "Sin clave", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var resp = await _apiClient.Autenticacion.LoginAsync(txtNombre.Text, txtContra.Text);
            if (resp.Ok)
            {
                MessageBox.Show($"Bienvenido {resp.Usuario.NombreUsuario}", "Inicio de Sesion exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MainForm main = new MainForm(_apiClient, resp);
                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(resp.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
