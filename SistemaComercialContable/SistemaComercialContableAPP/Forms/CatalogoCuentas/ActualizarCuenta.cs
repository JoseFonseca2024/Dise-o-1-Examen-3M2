using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.CatalogoCuenta;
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

namespace SistemaComercialContableAPP.Forms.CatalogoCuentas
{
    public partial class ActualizarCuenta : Form
    {
        private readonly ICatalogoRepository _catalogoCuentasService;
        private readonly LoginResponse _loginData;
        private readonly APIClient _apiClient;
        private readonly int? _idCuentaSeleccionda;
        public ActualizarCuenta(APIClient apiClient, LoginResponse loginData, ICatalogoRepository CatalogoCuentasService, int? idCuentaSeleccionada)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _loginData = loginData;
            _idCuentaSeleccionda = idCuentaSeleccionada;
            _catalogoCuentasService = _apiClient.Cuentas;
        }

        private void ibtnAceptar_Click(object sender, EventArgs e)
        {
            ActualzarCuentaSeleccionada();
        }

        private async void ActualzarCuentaSeleccionada()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Debe ingresar el nombre de la cuenta.",
                        "Validación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var dto = new CatalogoCuentaUpdateDto
                {
                    CuentaID = _idCuentaSeleccionda ?? 0,
                    NombreCuenta = txtNombre.Text.Trim(),
                };

                var result = await _catalogoCuentasService.ActualizarCuentaAsync(dto);

                if (result.Success)
                {
                    MessageBox.Show(result.Message,
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
