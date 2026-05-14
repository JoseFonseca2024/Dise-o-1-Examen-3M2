using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Producto;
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
    public partial class FormProductosyCategoriasGenerales : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IProductoRepository _productoRepository;

        public FormProductosyCategoriasGenerales(APIClient apiClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _loginData = loginData;
            _categoriaRepository = _apiClient.Categoria;
            _productoRepository = _apiClient.Producto;
        }

        private async void ibtnAgregarCategoria_Click(object sender, EventArgs e)
        {
            var dto = new CategoriaCreateDto
            {
                EmpresaID = _loginData.Usuario.EmpresaID,
                NombreCategoria = txtNombreCategoria.Text.Trim(),
                Descripcion = txtDescripcionCategoria.Text.Trim()
            };

            var (success, message) = await _categoriaRepository.RegistrarCategoriaAsync(dto);
            MessageBox.Show(message);
            if (success) await CargarDatos();
        }

        private async void ibtnEditarCategoria_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;
            int id = (int)dgvCategorias.CurrentRow.Cells["CategoriaID"].Value;

            var dto = new CategoriaUpdateDto
            {
                NombreCategoria = txtNombreCategoria.Text.Trim(),
                Descripcion = txtDescripcionCategoria.Text.Trim()
            };

            var (success, message) = await _categoriaRepository.ActualizarCategoriaAsync(id, dto);
            MessageBox.Show(message);
            if (success) await CargarDatos();
        }

        private async void ibtnEliminarCategoria_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;
            int id = (int)dgvCategorias.CurrentRow.Cells["CategoriaID"].Value;

            if (MessageBox.Show("¿Eliminar categoría?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var (success, message) = await _categoriaRepository.EliminarCategoriaAsync(id);
                MessageBox.Show(message);
                if (success) await CargarDatos();
            }
        }

        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Imágenes|*.jpg;*.jpeg;*.png";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                pictureBox1.Tag = openFileDialog1.FileName;
            }
        }

        private async void ibtnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedValue == null) return;

            var dto = new ProductoCreateDto
            {
                CategoriaID = (int)cmbCategoria.SelectedValue,
                EmpresaID = _loginData.Usuario.EmpresaID,
                CodigoProducto = txtCodigoProducto.Text.Trim(),
                NombreProducto = txtNombreProducto.Text.Trim(),
                Precio = decimal.TryParse(txtPrecio.Text, out var p) ? p : 0,
                CostoPromedio = decimal.TryParse(txtCosto.Text, out var c) ? c : 0,
                ImagenProducto = pictureBox1.Tag?.ToString() // Usamos el Tag para guardar la ruta/base64
            };

            var (success, message) = await _productoRepository.RegistrarProductoAsync(dto);
            MessageBox.Show(message);
            if (success) await CargarDatos();
        }

        private async void ibtnEditarProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            int id = (int)dgvProductos.CurrentRow.Cells["ProductoID"].Value;

            var dto = new ProductoUpdateDto
            {
                CategoriaID = (int)cmbCategoria.SelectedValue!,
                CodigoProducto = txtCodigoProducto.Text.Trim(),
                NombreProducto = txtNombreProducto.Text.Trim(),
                Precio = decimal.TryParse(txtPrecio.Text, out var p) ? p : 0,
                CostoPromedio = decimal.TryParse(txtCosto.Text, out var c) ? c : 0,
                ImagenProducto = pictureBox1.Tag?.ToString()
            };

            var (success, message) = await _productoRepository.ActualizarProductoAsync(id, dto);
            MessageBox.Show(message);
            if (success) await CargarDatos();
        }

        private async void ibtnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            int id = (int)dgvProductos.CurrentRow.Cells["ProductoID"].Value;

            if (MessageBox.Show("¿Desea dar de baja este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var (success, message) = await _productoRepository.EliminarProductoAsync(id);
                MessageBox.Show(message);
                if (success) await CargarDatos();
            }
        }

        private async void FormProductosyCategoriasGenerales_Load(object sender, EventArgs e)
        {
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            try
            {
                // 1. Cargar Categorías
                var categorias = await _categoriaRepository.ListarCategoriasAsync(_loginData.Usuario.EmpresaID);

                // Refrescar Grid Categorías
                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = categorias;

                if (dgvCategorias.Columns["EmpresaID"] != null) dgvCategorias.Columns["EmpresaID"].Visible = false;
                if (dgvCategorias.Columns["CategoriaID"] != null) dgvCategorias.Columns["CategoriaID"].Visible = false;
                if (dgvCategorias.Columns["Estado"] != null) dgvCategorias.Columns["Estado"].Visible = false;

                // 2. Refrescar ComboBox 
                cmbCategoria.DataSource = null;
                cmbCategoria.DataSource = categorias;
                cmbCategoria.DisplayMember = "NombreCategoria";
                cmbCategoria.ValueMember = "CategoriaID";

                // 3. Cargar Productos
                var productos = await _productoRepository.ListarProductosPorEmpresaAsync(_loginData.Usuario.EmpresaID);
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productos;

                if (dgvProductos.Columns["ProductoID"] != null) dgvProductos.Columns["ProductoID"].Visible = false;
                if (dgvProductos.Columns["EmpresaID"] != null) dgvProductos.Columns["EmpresaID"].Visible = false;
                if (dgvProductos.Columns["CuentaID"] != null) dgvProductos.Columns["CuentaID"].Visible = false;
                if (dgvProductos.Columns["ImagenProducto"] != null) dgvProductos.Columns["ImagenProducto"].Visible = false;

                if (dgvProductos.Columns["CategoriaID"] != null) dgvProductos.Columns["CategoriaID"].Visible = false;
                if (dgvProductos.Columns["Estado"] != null) dgvProductos.Columns["Estado"].Visible = false;

                LimpiarCamposCategoria();
                LimpiarCamposProducto();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNombreCategoria.Text = dgvCategorias.Rows[e.RowIndex].Cells["NombreCategoria"].Value.ToString();
                txtDescripcionCategoria.Text = dgvCategorias.Rows[e.RowIndex].Cells["Descripcion"].Value?.ToString();
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProductos.Rows[e.RowIndex];
                txtCodigoProducto.Text = row.Cells["CodigoProducto"].Value.ToString();
                txtNombreProducto.Text = row.Cells["NombreProducto"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtCosto.Text = row.Cells["CostoPromedio"].Value.ToString();
                cmbCategoria.SelectedValue = (int)row.Cells["CategoriaID"].Value;

                // Manejo de imagen si tienes la ruta
                string? rutaImagen = row.Cells["ImagenProducto"].Value?.ToString();
                if (!string.IsNullOrEmpty(rutaImagen) && System.IO.File.Exists(rutaImagen))
                {
                    pictureBox1.Image = Image.FromFile(rutaImagen);
                    pictureBox1.Tag = rutaImagen;
                }
                else { pictureBox1.Image = null; }
            }
        }

        private void LimpiarCamposCategoria()
        {
            txtNombreCategoria.Clear();
            txtDescripcionCategoria.Clear();
            dgvCategorias.ClearSelection();
        }

        private void LimpiarCamposProducto()
        {
            txtCodigoProducto.Clear();
            txtNombreProducto.Clear();
            txtPrecio.Clear();
            cmbCategoria.SelectedIndex = -1;

            pictureBox1.Image = null;

            dgvProductos.ClearSelection();
        }
    }
}
