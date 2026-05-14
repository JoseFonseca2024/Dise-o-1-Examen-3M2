using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaComercialContableAPP.Forms.Perfil
{
    public partial class FormPerfil : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly IPerfilRepository _perfilRepository;

        public FormPerfil(APIClient apiClient, LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = apiClient;
            _loginData = loginData;
            _apiClient.SetAuthToken(_loginData.Token);
            _perfilRepository = _apiClient.Perfil;
        }

        private void FormPerfil_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            CargarPerfil();
            txtUser.Text = _loginData.Usuario.NombreUsuario.ToString();
            txtRol.Text = _loginData.Usuario.Rol.ToString();

            this.Cursor = Cursors.Default;
        }

        private async void ibtnRegistrarCambios_Click(object sender, EventArgs e)
        {
            var dto = new PerfilUpdateDto
            {
                PrimerNombre = txtPrimerNombre.Text,
                SegundoNombre = txtSegundoNombre.Text,
                PrimerApellido = txtPrimerApellido.Text,
                SegundoApellido = txtSegundoApellido.Text,
                Cedula = msktxtCedula.Text,
                Telefono = mskbxTelefono.Text,
                Direccion = txtDireccion.Text
            };

            var (success, message) = await _apiClient.Perfil.ActualizarPerfilAsync(dto);
            MessageBox.Show(message, success ? "Éxito" : "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarPerfil();
        }

        private async void CargarPerfil()
        {
            var perfil = await _perfilRepository.ObtenerPerfilAsync();

            if (perfil != null)
            {
                txtPrimerNombre.Text = perfil.PrimerNombre;
                txtSegundoNombre.Text = perfil.SegundoNombre;
                txtPrimerApellido.Text = perfil.PrimerApellido;
                txtSegundoApellido.Text = perfil.SegundoApellido;
                msktxtCedula.Text = perfil.Cedula;
                mskbxTelefono.Text = perfil.Telefono;
                txtDireccion.Text = perfil.Direccion;
            }
        }
    }
}
