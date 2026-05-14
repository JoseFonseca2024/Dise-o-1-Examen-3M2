using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Producto;
using SistemaComercialContableAPP.Models.Repository;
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

namespace SistemaComercialContableAPP.Forms.Inventario
{
    public partial class FormCatalogoPorSucursal : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        private readonly IProductoRepository _productoRepository;
        private readonly ISucursalRepository _sucursalRepository;

        public FormCatalogoPorSucursal(
            APIClient apiClient,
            LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = apiClient;
            _loginData = loginData;

            _productoRepository = _apiClient.Producto;
            _sucursalRepository = _apiClient.Sucursales;
        }

        private async void FormCatalogoPorSucursal_Load(
            object sender,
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

                btnInicializar.Visible = false;
                ibtnMayMin.Visible = false;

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

                await CargarInventarioAsync(
                    sucursal.SucursalID);
            }
        }

        // =====================================================
        // CARGAR SUCURSALES
        // =====================================================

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

        // =====================================================
        // CARGAR INVENTARIO
        // =====================================================

        private async Task CargarInventarioAsync(
            int sucursalId)
        {
            try
            {
                var inventario =
                    await _productoRepository
                        .ObtenerInventarioSucursalAsync(
                            sucursalId);

                dgvProductos.DataSource = null;

                dgvProductos.DataSource =
                    inventario;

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

        // =====================================================
        // CONFIGURAR GRID
        // =====================================================

        private void ConfigurarGrid()
        {
            if (dgvProductos.Columns["InventarioSucursalID"] != null)
                dgvProductos.Columns["InventarioSucursalID"].Visible = false;

            if (dgvProductos.Columns["SucursalID"] != null)
                dgvProductos.Columns["SucursalID"].Visible = false;

            if (dgvProductos.Columns["ProductoID"] != null)
                dgvProductos.Columns["ProductoID"].Visible = false;

            dgvProductos.Columns["CodigoProducto"]
                .HeaderText = "Código";

            dgvProductos.Columns["NombreProducto"]
                .HeaderText = "Producto";

            dgvProductos.Columns["StockActual"]
                .HeaderText = "Stock Actual";

            dgvProductos.Columns["StockMinimo"]
                .HeaderText = "Stock Mínimo";

            dgvProductos.Columns["StockMaximo"]
                .HeaderText = "Stock Máximo";

            if (dgvProductos.Columns["FechaActualizacion"] != null)
            {
                dgvProductos.Columns["FechaActualizacion"]
                    .HeaderText = "Actualizado";
            }
        }

        // =====================================================
        // BOTÓN APLICAR
        // =====================================================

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

            await CargarInventarioAsync(
                sucursalId);
        }

        // =====================================================
        // SELECCIÓN DEL GRID
        // =====================================================

        private void dgvProductos_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila =
                dgvProductos.Rows[e.RowIndex];

            txtCodigoProducto.Text =
                fila.Cells["CodigoProducto"]
                .Value?.ToString();

            txtNombreProducto.Text =
                fila.Cells["NombreProducto"]
                .Value?.ToString();

            txtStockActual.Text =
                fila.Cells["StockActual"]
                .Value?.ToString();

            txtStockMinimo.Text =
                fila.Cells["StockMinimo"]
                .Value?.ToString();

            txtStockMaximo.Text =
                fila.Cells["StockMaximo"]
                .Value?.ToString();
        }

        // =====================================================
        // ACTUALIZAR STOCK MIN/MAX
        // =====================================================

        private async void ibtnMayMin_Click(
            object sender,
            EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show(
                    "Seleccione un producto.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!decimal.TryParse(
                txtStockMinimo.Text,
                out decimal stockMinimo))
            {
                MessageBox.Show(
                    "Stock mínimo inválido.");

                return;
            }

            decimal? stockMaximo = null;

            if (!string.IsNullOrWhiteSpace(
                txtStockMaximo.Text))
            {
                if (decimal.TryParse(
                    txtStockMaximo.Text,
                    out decimal max))
                {
                    stockMaximo = max;
                }
            }

            int productoId =
                Convert.ToInt32(
                    dgvProductos.CurrentRow
                    .Cells["ProductoID"]
                    .Value);

            int sucursalId;

            bool esAdministrador =
                _loginData.Usuario.Rol == "Administrador"
                || _loginData.Usuario.Rol == "Contador";

            if (esAdministrador)
            {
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
                    return;

                sucursalId =
                    sucursal.SucursalID;
            }

            var dto =
                new ActualizarStockMinMaxDto
                {
                    ProductoID = productoId,
                    SucursalID = sucursalId,
                    StockMinimo = stockMinimo,
                    StockMaximo = stockMaximo
                };

            var resultado =
                await _productoRepository
                    .ActualizarStockMinMaxAsync(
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
                await CargarInventarioAsync(
                    sucursalId);
            }
        }
    }
}
