using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Cliente;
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaComercialContableAPP.Forms.Entidades_Externas
{
    public partial class FormClientes : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly IClienteRepository _clienteRepository;
        private int _clienteIdSeleccionado = 0;

        public FormClientes(APIClient aPIClient, LoginResponse loginResponse)
        {
            InitializeComponent();
            _apiClient = aPIClient;
            _loginData = loginResponse;
            _clienteRepository = _apiClient.Cliente;
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private async void CargarClientes()
        {
            dgvCliente.DataSource = null;
            var clientes = await _clienteRepository.GetClientesAsync(_loginData.Usuario.EmpresaID);
            dgvCliente.DataSource = clientes;

            if (dgvCliente.Columns["EmpresaID"] != null) dgvCliente.Columns["EmpresaID"].Visible = false;
            if (dgvCliente.Columns["ClienteID"] != null) dgvCliente.Columns["ClienteID"].Visible = false;
            if (dgvCliente.Columns["CuentaID"] != null) dgvCliente.Columns["CuentaID"].Visible = false;
            if (dgvCliente.Columns["Estado"] != null) dgvCliente.Columns["Estado"].Visible = false;
        }

        private async void ibtnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            var dto = new ClienteCreateDto
            {
                EmpresaID = _loginData.Usuario.EmpresaID,
                CodigoCliente = txtCodigo.Text.Trim(),
                NombreCliente = txtNombreCliente.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };

            var res = await _clienteRepository.CreateAsync(dto);
            ManejarRespuesta(res);
        }

        private async void ibtnEditar_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (!ValidarCampos()) return;

            var dto = new ClienteUpdateDto
            {
                CodigoCliente = txtCodigo.Text.Trim(),
                NombreCliente = txtNombreCliente.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };

            var res = await _clienteRepository.UpdateAsync(_clienteIdSeleccionado, dto);
            ManejarRespuesta(res);
        }

        private async void ibtnEliminar_Click(object sender, EventArgs e)
        {
            if (_clienteIdSeleccionado == 0)
            {
                MessageBox.Show("Por favor, seleccione un cliente de la lista para deshabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            var confirm = MessageBox.Show($"¿Desea deshabilitar al cliente seleccionado?", "Confirmar",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var res = await _clienteRepository.DeleteAsync(_clienteIdSeleccionado);
                ManejarRespuesta(res);
            }
        }

        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _clienteIdSeleccionado = (int)dgvCliente.Rows[e.RowIndex].Cells["ClienteID"].Value;
                txtNombreCliente.Text = dgvCliente.Rows[e.RowIndex].Cells["NombreCliente"].Value.ToString();
                txtCodigo.Text = dgvCliente.Rows[e.RowIndex].Cells["CodigoCliente"].Value?.ToString();
                txtTelefono.Text = dgvCliente.Rows[e.RowIndex].Cells["Telefono"].Value?.ToString();
            }
        }

        private void LimpiarFormulario()
        {
            _clienteIdSeleccionado = 0;
            txtCodigo.Clear();
            txtNombreCliente.Clear();
            txtTelefono.Clear();
            txtCodigo.Focus();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("El código es obligatorio.", "Validación");
                txtCodigo.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación");
                txtNombreCliente.Focus();
                return false;
            }
            return true;
        }

        private void ManejarRespuesta((bool Success, string Message) res)
        {
            if (res.Success)
            {
                MessageBox.Show(res.Message, "Sistema");
                LimpiarFormulario();
                CargarClientes();
            }
            else
            {
                MessageBox.Show(res.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
