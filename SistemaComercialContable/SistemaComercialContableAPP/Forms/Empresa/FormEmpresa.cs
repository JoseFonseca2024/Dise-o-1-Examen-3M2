using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Empresa;
using SistemaComercialContableAPP.Models.Dto.Login;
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

namespace SistemaComercialContableAPP.Forms.Empresa
{
    public partial class FormEmpresa : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly IEmpresaRepository _empresaRepository;
        public FormEmpresa(APIClient apiClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _loginData = loginData;
            _apiClient.SetAuthToken(_loginData.Token);
            _empresaRepository = _apiClient.Empresa;
        }

        private async void CargarEmpresa()
        {
            var empresa = await _empresaRepository.ObtenerDatosEmpresaAsync();

            if (empresa != null)
            {
                txtNombreEmpresa.Text = empresa.NombreEmpresa;
                txtRUC.Text = empresa.RUC;
                msktxtTelefono.Text = empresa.Telefono;
                txtDireccion.Text = empresa.Direccion;
            }
            else
            {
                MessageBox.Show("No se pudieron cargar los datos de la empresa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormEmpresa_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            CargarEmpresa();
            this.Cursor = Cursors.Default;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreEmpresa.Text))
            {
                MessageBox.Show("El nombre de la empresa es obligatorio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRUC.Text))
            {
                MessageBox.Show("El RUC de la empresa es obligatorio.");
                return;
            }

            var dto = new EmpresaUpdateDto
            {
                NombreEmpresa = txtNombreEmpresa.Text.Trim(),
                RUC = txtRUC.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = msktxtTelefono.Text.Trim()
            };

            this.Cursor = Cursors.WaitCursor;
            var (success, message) = await _apiClient.Empresa.ActualizarEmpresaAsync(dto);
            this.Cursor = Cursors.Default;

            MessageBox.Show(message, success ? "Éxito" : "Validación",
                            MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
