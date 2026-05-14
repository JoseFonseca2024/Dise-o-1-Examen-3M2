using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Sucursal;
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

namespace SistemaComercialContableAPP.Forms.Sucursales
{
    public partial class FormSucursales : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly ISucursalRepository _sucursalRepository;
        private int? sucursalIdSeleccionada = null;

        public FormSucursales(APIClient aPIClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = aPIClient;
            _loginData = loginData;
            _sucursalRepository = _apiClient.Sucursales;
        }

        private async void CargarSucursales()
        {
            dgvSucursales.DataSource = null;
            var lista = await _sucursalRepository.ListarSucursalesAsync(_loginData.Usuario.EmpresaID);

            dgvSucursales.DataSource = lista;
            if (dgvSucursales.Columns["EmpresaID"] != null) dgvSucursales.Columns["EmpresaID"].Visible = false;
            if (dgvSucursales.Columns["SucursalID"] != null) dgvSucursales.Columns["SucursalID"].Visible = false;
            if (dgvSucursales.Columns["Estado"] != null) dgvSucursales.Columns["Estado"].Visible = false;
        }

        private void FormSucursales_Load(object sender, EventArgs e)
        {
            CargarSucursales();
            dgvSucursales.ClearSelection();
        }

        private async void ibtnRegistrar_Click(object sender, EventArgs e)
        {
            if (!validarCampos()) return;

            var dto = new SucursalCreateDto
            {
                NombreSucursal = txtNombreSucursal.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = mskTelefono.Text.Trim()
            };

            this.Cursor = Cursors.WaitCursor;
            var (success, message) = await _sucursalRepository.InsertarAsync(dto);
            this.Cursor = Cursors.Default;

            if (success)
            {
                MessageBox.Show("Sucursal registrada con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiarCampos();
                CargarSucursales();
            }
            else
            {
                MessageBox.Show(message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void ibtnEditar_Click(object sender, EventArgs e)
        {
            if (sucursalIdSeleccionada == null)
            {
                MessageBox.Show("Por favor, seleccione una sucursal de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!validarCampos()) return;

            var dto = new SucursalUpdateDto
            {
                NombreSucursal = txtNombreSucursal.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = mskTelefono.Text.Trim(),
                Estado = true
            };

            this.Cursor = Cursors.WaitCursor;
            var (success, message) = await _sucursalRepository.ActualizarAsync(sucursalIdSeleccionada.Value, dto);
            this.Cursor = Cursors.Default;

            if (success)
            {
                MessageBox.Show(message, "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
                limpiarCampos();
                CargarSucursales();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool validarCampos()
        {
            if (string.IsNullOrEmpty(txtNombreSucursal.Text))
            {
                MessageBox.Show("El nombre de la sucursal es un campo requerido", "Campo vacio", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (string.IsNullOrEmpty(txtDireccion.Text))
            {
                MessageBox.Show("La direccion de la sucursal es un campo requerido", "Campo vacio", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            return true;
        }

        private void limpiarCampos()
        {
            txtNombreSucursal.Clear();
            txtDireccion.Clear();
            mskTelefono.Clear();
        }

        private async void ibtnEliminar_Click(object sender, EventArgs e)
        {
            if (sucursalIdSeleccionada == null)
            {
                MessageBox.Show("Seleccione la sucursal que desea eliminar.");
                return;
            }

            if (MessageBox.Show("¿Desea dar de baja esta sucursal?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Cursor = Cursors.WaitCursor;
                var (success, message) = await _sucursalRepository.EliminarAsync(sucursalIdSeleccionada.Value);
                this.Cursor = Cursors.Default;

                if (success)
                {
                    limpiarCampos();
                    CargarSucursales();
                }
                else MessageBox.Show(message);
            }
        }

        private void dgvSucursales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                sucursalIdSeleccionada = (int)dgvSucursales.Rows[e.RowIndex].Cells["SucursalID"].Value;
                txtNombreSucursal.Text = dgvSucursales.Rows[e.RowIndex].Cells["NombreSucursal"].Value.ToString();
                txtDireccion.Text = dgvSucursales.Rows[e.RowIndex].Cells["Direccion"].Value?.ToString();
                mskTelefono.Text = dgvSucursales.Rows[e.RowIndex].Cells["Telefono"].Value?.ToString();
            }
        }
    }
}
