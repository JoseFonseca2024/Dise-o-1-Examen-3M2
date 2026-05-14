using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Forms.AsientosContables;
using SistemaComercialContableAPP.Forms.Cajas;
using SistemaComercialContableAPP.Forms.CatalogoCuentas;
using SistemaComercialContableAPP.Forms.Control_de_Usuarios;
using SistemaComercialContableAPP.Forms.Empresa;
using SistemaComercialContableAPP.Forms.Entidades_Externas;
using SistemaComercialContableAPP.Forms.Inventario;
using SistemaComercialContableAPP.Forms.LibrosContables;
using SistemaComercialContableAPP.Forms.Perfil;
using SistemaComercialContableAPP.Forms.Sucursales;
using SistemaComercialContableAPP.Models.Dto.Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaComercialContableAPP.Forms
{
    public partial class MainForm : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        public MainForm(APIClient apiClient, LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = apiClient;
            _loginData = loginData;
            _apiClient.SetAuthToken(_loginData.Token);
        }

        private void imiCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Está seguro que desea cerrar sesión?",
                "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Limpiar el token del APIClient (Seguridad)
                _apiClient.SetAuthToken(string.Empty);

                this.Hide();

                LoginForm login = new LoginForm();
                login.ShowDialog();

                this.Close();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Inicializar el Timer
            relojTimer.Interval = 1000; // 1000 ms = 1 segundo
            relojTimer.Start();

            lblFecha.Text = $"Fecha: {DateTime.Now.ToShortDateString()}";
            lblUsuario.Text = $"Usuario operario: {_loginData.Usuario.NombreUsuario.ToString()}";

            if (_loginData.Usuario.Rol == "Cajero")
            {
                imiEmpresa.Visible = false;
                imiSucursales.Visible = false;
                imiUsuarios.Visible = false;
                imiEstadistica.Visible = false;
                imiContabilidad.Visible = false;
            }
            if (_loginData.Usuario.Rol == "Contador")
            {
                imiEmpresa.Visible = false;
                imiSucursales.Visible = false;
                imiUsuarios.Visible = false;
                imiFacturar.Visible = false;
            }
        }

        private void relojTimer_Tick(object sender, EventArgs e)
        {
            lblHora.Text = $"Hora: {DateTime.Now.ToString("hh:mm:ss tt")}";
        }

        private void imiPerfil_Click(object sender, EventArgs e)
        {
            var Perfil = new FormPerfil(_apiClient, _loginData);
            MostrarFormenPanel(Perfil, panelParaForms);
        }

        private void MostrarFormenPanel(Form form, Panel panel)
        {
            panel.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;

            form.Dock = DockStyle.Top;
            form.AutoScroll = true;

            form.Width = panel.Width - 5;

            panel.AutoScroll = true;

            panel.Controls.Add(form);
            form.Show();
        }

        private void imiSucursales_Click(object sender, EventArgs e)
        {
            var form = new FormSucursales(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void imiProveedores_Click(object sender, EventArgs e)
        {
            var form = new FormulariodeEmergencia();
            MostrarFormenPanel(form, panelParaForms);
        }

        private void imiEmpresa_Click(object sender, EventArgs e)
        {
            var form = new FormEmpresa(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void catalogoGeneralToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormProductosyCategoriasGenerales(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void catalogoDeCuentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormCatalogodeCuentas(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void imiUsuarios_Click(object sender, EventArgs e)
        {
            var form = new FormControldeUsuarios(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void imiCajas_Click(object sender, EventArgs e)
        {
            var form = new FormCajas(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void imiTurnos_Click(object sender, EventArgs e)
        {

        }

        private void imiClientes_Click(object sender, EventArgs e)
        {
            var form = new FormClientes(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void catalogoPorSucursalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormCatalogoPorSucursal(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void asientosContablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormsAsientosContables(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }

        private void lToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new FormLibrosContables(_apiClient, _loginData);
            MostrarFormenPanel(form, panelParaForms);
        }
    }
}
