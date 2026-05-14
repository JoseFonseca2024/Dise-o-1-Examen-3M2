using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Usuario;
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

namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    public partial class RegistrodeUsuario : Form
    {
        bool asignaraSucursal;
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly ISucursalRepository _sucursalRepository;

        public RegistrodeUsuario(APIClient aPIClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = aPIClient;
            _loginData = loginData;
            _usuarioRepository = _apiClient.Usuario;
            _rolRepository = _apiClient.Rol;
            _sucursalRepository = _apiClient.Sucursales;
        }

        private void ibtnContinuar_Click(object sender, EventArgs e)
        {

            if (!ValidarFormulario())
                return;

            var temp = new RegistroUsuarioTemp
            {
                EmpresaID = _loginData.Usuario.EmpresaID,

                NombreUsuario = txtNombreUsuario.Text.Trim(),

                Email = txtEmail.Text.Trim(),

                Clave = txtClave.Text.Trim(),

                RolID = (int)cmbRoles.SelectedValue!,

                SucursalID = asignaraSucursal ? (int?)cmbSucursal.SelectedValue : null
            };

            var formRegistrodePerfil = new RegistrodePerfil(temp, _usuarioRepository);

            var result = formRegistrodePerfil.ShowDialog();

            // Si el registro fue exitoso
            if (result == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void ibtnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void chckAsignarSucursal_CheckedChanged(object sender, EventArgs e)
        {
            asignaraSucursal = chckAsignarSucursal.Checked;

            lblSucursal.Visible = asignaraSucursal;
            cmbSucursal.Visible = asignaraSucursal;
        }

        private void RegistrodeUsuario_Load(object sender, EventArgs e)
        {
            CargarRoles();
            CargarSucursales();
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

        private void ibtnVerContra_Click(object sender, EventArgs e)
        {
            if (txtClave.UseSystemPasswordChar == true)
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.EyeLowVision;
                txtClave.UseSystemPasswordChar = false;
            }
            else
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
                txtClave.UseSystemPasswordChar = true;
            }
        }

        private void ibtnVerConfirmaciónCompra_Click(object sender, EventArgs e)
        {
            if (txtConfirmarClave.UseSystemPasswordChar == true)
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.EyeLowVision;
                txtConfirmarClave.UseSystemPasswordChar = false;
            }
            else
            {
                ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
                txtConfirmarClave.UseSystemPasswordChar = true;
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MessageBox.Show(
                    "Ingrese un nombre de usuario.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombreUsuario.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Ingrese un correo electrónico.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEmail.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show(
                    "Ingrese una contraseña.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtClave.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmarClave.Text))
            {
                MessageBox.Show(
                    "Confirme la contraseña.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmarClave.Focus();

                return false;
            }

            if (txtClave.Text.Trim() != txtConfirmarClave.Text.Trim())
            {
                MessageBox.Show(
                    "Las contraseñas no coinciden.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmarClave.Focus();

                return false;
            }

            if (cmbRoles.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione un rol.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbRoles.Focus();

                return false;
            }

            if (asignaraSucursal && cmbSucursal.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione una sucursal.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbSucursal.Focus();

                return false;
            }

            return true;
        }
    }
}
