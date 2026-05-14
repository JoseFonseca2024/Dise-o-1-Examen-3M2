using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Dto.Usuario;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    public partial class FormControldeUsuarios : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly ISucursalRepository _sucursalRepository;
        bool asignaraSucursal;
        private int _usuarioSeleccionadoId;
        public FormControldeUsuarios(APIClient aPIClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = aPIClient;
            _loginData = loginData;
            _usuarioRepository = _apiClient.Usuario;
            _rolRepository = _apiClient.Rol;
            _sucursalRepository = _apiClient.Sucursales;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            var formDatosUsuario = new RegistrodeUsuario(_apiClient, _loginData);

            var result = formDatosUsuario.ShowDialog();

            if (result == DialogResult.OK)
            {
                CargarUsuarios();
            }
        }

        private void FormControldeUsuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarRoles();
            CargarSucursales();
        }

        private async void CargarUsuarios()
        {
            dgvUsuarios.DataSource = null;
            var lista = await _usuarioRepository.ObtenerUsuarioEmpresa(_loginData.Usuario.EmpresaID);

            dgvUsuarios.DataSource = lista;
            if (dgvUsuarios.Columns["EmpresaID"] != null) dgvUsuarios.Columns["EmpresaID"].Visible = false;
            if (dgvUsuarios.Columns["UsuarioID"] != null) dgvUsuarios.Columns["UsuarioID"].Visible = false;
            if (dgvUsuarios.Columns["RolID"] != null) dgvUsuarios.Columns["RolID"].Visible = false;
            if (dgvUsuarios.Columns["Estado"] != null) dgvUsuarios.Columns["Estado"].Visible = false;

            foreach (DataGridViewRow row in dgvUsuarios.Rows)
            {
                var idCelda = row.Cells["UsuarioID"].Value;

                if (idCelda != null)
                {
                    if (Convert.ToInt32(idCelda) == _loginData.Usuario.UsuarioID)
                    {
                        row.Visible = false;
                    }
                }
            }
        }

        private async void CargarRoles()
        {
            var listaRoles = await _rolRepository.ObtenerRoles();

            cmbRoles.DataSource = listaRoles;

            cmbRoles.DisplayMember = "NombreRol";

            cmbRoles.ValueMember = "RolID";
        }

        private async void CargarSucursales()
        {
            var listaSucursale = await _sucursalRepository.ListarSucursalesAsync(_loginData.Usuario.EmpresaID);

            cmbSucursal.DataSource = listaSucursale;

            cmbSucursal.DisplayMember = "NombreSucursal";

            cmbSucursal.ValueMember = "SucursalID";
        }

        private void chckAsignarSucursal_CheckedChanged(object sender, EventArgs e)
        {
            asignaraSucursal = chckAsignarSucursal.Checked;

            lblSucursal.Visible = asignaraSucursal;
            cmbSucursal.Visible = asignaraSucursal;
        }

        private async void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int usuarioId = Convert.ToInt32(
                dgvUsuarios.Rows[e.RowIndex]
                .Cells["UsuarioID"].Value
            );

            var detalle = await _usuarioRepository
                .ObtenerDetalleUsuario(usuarioId);

            _usuarioSeleccionadoId = detalle!.Usuario.UsuarioID;

            if (detalle == null)
                return;

            CargarDetalleUsuario(detalle);
        }

        private void CargarDetalleUsuario(UsuarioDetalleDto detalle)
        {
            txtNombreUsuario.Text =
                detalle.Usuario.NombreUsuario;

            txtEmail.Text =
                detalle.Usuario.Email;

            cmbRoles.SelectedValue =
                detalle.Usuario.RolID;

            txtPrimerN.Text =
                detalle.Perfil.PrimerNombre;

            txtSegundoN.Text =
                detalle.Perfil.SegundoNombre;

            txtPrimerA.Text =
                detalle.Perfil.PrimerApellido;

            txtSegundoA.Text =
                detalle.Perfil.SegundoApellido;

            txtDirección.Text =
                detalle.Perfil.Direccion;

            mskCedula.Text =
                detalle.Perfil.Cedula;

            mskTelefonoPerfil.Text =
                detalle.Perfil.Telefono;

            if (detalle.SucursalID.HasValue)
            {
                chckAsignarSucursal.Checked = true;

                cmbSucursal.SelectedValue =
                    detalle.SucursalID.Value;
            }
            else
            {
                chckAsignarSucursal.Checked = false;

                cmbSucursal.SelectedIndex = -1;
            }
        }

        private async void ibtnActualzarUsuario_Click(object sender, EventArgs e)
        {
            var dto = new UsuarioUpdateDto
            {
                RolID = (int)cmbRoles.SelectedValue!,

                NombreUsuario = txtNombreUsuario.Text.Trim(),

                Email = txtEmail.Text.Trim(),

                SucursalID = chckAsignarSucursal.Checked
            ? (int?)cmbSucursal.SelectedValue
            : null,

                Perfil = new PerfilUpdateDto
                {
                    PrimerNombre = txtPrimerN.Text.Trim(),

                    SegundoNombre = txtSegundoN.Text.Trim(),

                    PrimerApellido = txtPrimerA.Text.Trim(),

                    SegundoApellido = txtSegundoA.Text.Trim(),

                    Cedula = mskCedula.Text.Trim(),

                    Telefono = mskTelefonoPerfil.Text.Trim(),

                    Direccion = txtDirección.Text.Trim()
                }
            };

            var response = await _usuarioRepository
                .ActualizarUsuarioAsync(
                    _usuarioSeleccionadoId,
                    dto);

            MessageBox.Show(response.Message);

            if (response.Success)
            {
                CargarUsuarios();

                LimpiarCampos();
            }
        }

        private async void ibtnDeshabilitar_Click(object sender, EventArgs e)
        {
            var confirmacion = MessageBox.Show("¿Desea deshabilitar este usuario?","Confirmación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            var response = await _usuarioRepository.DeshabilitarUsuarioAsync(_usuarioSeleccionadoId);

            MessageBox.Show(response.Message);

            if (response.Success)
            {
                CargarUsuarios();

                LimpiarCampos();
            }
        }

        private void LimpiarCampos()
        {
            // Usuario
            txtNombreUsuario.Clear();

            txtEmail.Clear();

            cmbRoles.SelectedIndex = -1;

            // Perfil
            txtPrimerN.Clear();

            txtSegundoN.Clear();

            txtPrimerA.Clear();

            txtSegundoA.Clear();

            txtDirección.Clear();

            mskCedula.Clear();

            mskTelefonoPerfil.Clear();

            // Sucursal
            chckAsignarSucursal.Checked = false;

            cmbSucursal.SelectedIndex = -1;

            lblSucursal.Visible = false;

            cmbSucursal.Visible = false;

            // Reset usuario seleccionado
            _usuarioSeleccionadoId = 0;

            // Quitar selección del DataGridView
            dgvUsuarios.ClearSelection();
        }
    }
}
