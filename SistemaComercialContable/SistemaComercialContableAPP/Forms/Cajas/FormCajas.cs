using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Caja;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaComercialContableAPP.Forms.Cajas
{
    public partial class FormCajas : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        private readonly ICajaRepository _cajaRepository;
        private readonly ISucursalRepository _sucursalRepository;

        public FormCajas(
            APIClient apiClient,
            LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = apiClient;
            _loginData = loginData;

            _cajaRepository = _apiClient.Caja;
            _sucursalRepository = _apiClient.Sucursales;

            Load += FormCajas_Load;
        }

        private async void FormCajas_Load(
            object? sender,
            EventArgs e)
        {
            bool esAdministrador =
                _loginData.Usuario.Rol == "Administrador"
                || _loginData.Usuario.Rol == "Contador";

            if (esAdministrador)
            {
                groupBoxSucursal.Visible = true;

                await CargarSucursalesAsync();
            }
            else
            {
                groupBoxSucursal.Visible = false;

                btnRegistrar.Visible = false;
                btnActualizar.Visible = false;
                btnDeshabilitar.Visible = false;

                var sucursal =
                    await _sucursalRepository
                    .ObtenerSucursalUsuarioAsync(
                        _loginData.Usuario.UsuarioID);

                if (sucursal == null)
                {
                    MessageBox.Show(
                        "El usuario no tiene sucursal asignada.",
                        "Atención",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                await CargarCajasSucursalAsync(
                    sucursal.SucursalID);
            }
        }

        private async Task CargarSucursalesAsync()
        {
            try
            {
                int empresaId =
                    _loginData.Usuario.EmpresaID;

                var sucursales =
                    await _sucursalRepository
                    .ListarSucursalesAsync(
                        empresaId);

                cmbSucursales.DataSource =
                    sucursales;

                cmbSucursales.DisplayMember =
                    "NombreSucursal";

                cmbSucursales.ValueMember =
                    "SucursalID";

                cmbSucursales.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task CargarCajasSucursalAsync(
            int sucursalId)
        {
            try
            {
                var cajas =
                    await _cajaRepository
                    .ObtenerCajasSucursalAsync(
                        sucursalId);

                dgvCajas.DataSource = cajas;

                ConfigurarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task CargarCajasSegunRolAsync()
        {
            bool esAdministrador =
                _loginData.Usuario.Rol == "Administrador"
                || _loginData.Usuario.Rol == "Contador";

            if (esAdministrador)
            {
                if (cmbSucursales.SelectedValue == null)
                    return;

                int sucursalId =
                    Convert.ToInt32(
                        cmbSucursales.SelectedValue);

                await CargarCajasSucursalAsync(
                    sucursalId);
            }
            else
            {
                var sucursal =
                    await _sucursalRepository
                    .ObtenerSucursalUsuarioAsync(
                        _loginData.Usuario.UsuarioID);

                if (sucursal == null)
                    return;

                await CargarCajasSucursalAsync(
                    sucursal.SucursalID);
            }
        }

        private void ConfigurarGrid()
        {
            dgvCajas.Columns["CajaID"].Visible = false;
            dgvCajas.Columns["CuentaID"].Visible = false;
            dgvCajas.Columns["SucursalID"].Visible = false;
            dgvCajas.Columns["Estado"].Visible = false;

            dgvCajas.Columns["NombreCaja"]
                .HeaderText = "Caja";

            dgvCajas.Columns["SaldoActual"]
                .HeaderText = "Saldo Actual";
        }

        private async void btnAplicar_Click(
            object sender,
            EventArgs e)
        {
            if (cmbSucursales.SelectedValue == null)
            {
                MessageBox.Show(
                    "Seleccione una sucursal.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int sucursalId =
                Convert.ToInt32(
                    cmbSucursales.SelectedValue);

            await CargarCajasSucursalAsync(
                sucursalId);
        }

        private async void btnRegistrar_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                txtNombreCaja.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el nombre de la caja.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombreCaja.Focus();

                return;
            }

            int sucursalId;

            bool esAdministrador =
                _loginData.Usuario.Rol == "Administrador"
                || _loginData.Usuario.Rol == "Contador";

            if (esAdministrador)
            {
                if (cmbSucursales.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Debe seleccionar una sucursal.",
                        "Sucursal requerida",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                sucursalId =
                    Convert.ToInt32(
                        cmbSucursales.SelectedValue);
            }
            else
            {
                var sucursal =
                    await _sucursalRepository
                    .ObtenerSucursalUsuarioAsync(
                        _loginData.Usuario.UsuarioID);

                if (sucursal == null)
                {
                    MessageBox.Show(
                        "El usuario no tiene sucursal asignada.",
                        "Atención",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                sucursalId =
                    sucursal.SucursalID;
            }

            var dto = new CajaCreateDto
            {
                SucursalID = sucursalId,
                NombreCaja =
                    txtNombreCaja.Text.Trim()
            };

            var resultado =
                await _cajaRepository
                .RegistrarCajaAsync(
                    _loginData.Usuario.EmpresaID,
                    dto);

            MessageBox.Show(
                resultado.Message,
                "Información",
                MessageBoxButtons.OK,
                resultado.Success
                    ? MessageBoxIcon.Information
                    : MessageBoxIcon.Error);

            if (resultado.Success)
            {
                await CargarCajasSegunRolAsync();

                LimpiarCampos();
            }
        }

        private async void btnActualizar_Click(
            object sender,
            EventArgs e)
        {
            if (dgvCajas.CurrentRow == null)
            {
                MessageBox.Show(
                    "Debe seleccionar una caja.",
                    "Sin selección",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(
                txtNombreCaja.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el nombre de la caja.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombreCaja.Focus();

                return;
            }

            int cajaId =
                Convert.ToInt32(
                    dgvCajas.CurrentRow
                    .Cells["CajaID"].Value);

            var dto = new CajaUpdateDto
            {
                NombreCaja =
                    txtNombreCaja.Text.Trim()
            };

            var resultado =
                await _cajaRepository
                .ActualizarCajaAsync(
                    cajaId,
                    dto);

            MessageBox.Show(
                resultado.Message,
                "Información",
                MessageBoxButtons.OK,
                resultado.Success
                    ? MessageBoxIcon.Information
                    : MessageBoxIcon.Error);

            if (resultado.Success)
            {
                await CargarCajasSegunRolAsync();

                LimpiarCampos();
            }
        }

        private async void btnDeshabilitar_Click(
            object sender,
            EventArgs e)
        {
            if (dgvCajas.CurrentRow == null)
            {
                MessageBox.Show(
                    "Debe seleccionar una caja.",
                    "Sin selección",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var confirmar = MessageBox.Show(
                "¿Desea deshabilitar la caja seleccionada?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            int cajaId =
                Convert.ToInt32(
                    dgvCajas.CurrentRow
                    .Cells["CajaID"].Value);

            var resultado =
                await _cajaRepository
                .DeshabilitarCajaAsync(
                    cajaId);

            MessageBox.Show(
                resultado.Message,
                "Información",
                MessageBoxButtons.OK,
                resultado.Success
                    ? MessageBoxIcon.Information
                    : MessageBoxIcon.Error);

            if (resultado.Success)
            {
                await CargarCajasSegunRolAsync();

                LimpiarCampos();
            }
        }

        private void dgvCajas_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            txtNombreCaja.Text =
                dgvCajas.Rows[e.RowIndex]
                .Cells["NombreCaja"]
                .Value
                .ToString();
        }

        private void LimpiarCampos()
        {
            txtNombreCaja.Clear();

            dgvCajas.ClearSelection();

            txtNombreCaja.Focus();
        }

        private void dgvCajas_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvCajas.Rows[e.RowIndex];

                txtCajaID.Text = fila.Cells["CajaID"].Value?.ToString();
                txtNombreCaja.Text = fila.Cells["NombreCaja"].Value?.ToString();
                txtCuenta.Text = fila.Cells["CuentaID"].Value?.ToString();

                if (fila.Cells["SaldoActual"].Value != null)
                {
                    decimal saldo = (decimal)fila.Cells["SaldoActual"].Value;
                    txtSaldoActual.Text = saldo.ToString("N2");
                }
            }
        }
    }
}
