using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto;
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
    public partial class CrearCuenta : Form
    {
        private readonly ICatalogoRepository _catalogoCuentasService;
        private readonly LoginResponse _loginData;
        private readonly APIClient _apiClient;
        private readonly int? _idPadre;
        private readonly int _idTipo;

        public CrearCuenta(APIClient apiClient, LoginResponse loginData, ICatalogoRepository CatalogoCuentasService, int? idPadre, int idTipo)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _loginData = loginData;
            _catalogoCuentasService = _apiClient.Cuentas;
            _idPadre = idPadre;
            _idTipo = idTipo;
        }

        private void ibtnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre para la cuenta", "Cuenta sin nombre", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            RegistrarCuenta();
        }

        private async void RegistrarCuenta()
        {
            try
            {
                var dto = new CatalogoCuentaCreateDto
                {
                    NombreCuenta = txtNombre.Text.Trim(),
                    TipoCuentaID = _idTipo,
                    CuentaPadreID = _idPadre,
                    EmpresaID = _loginData.Usuario.EmpresaID,
                    PermiteMovimiento = true 
                };

                var result = await _catalogoCuentasService.GuardarCuentaAsync(dto);

                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
