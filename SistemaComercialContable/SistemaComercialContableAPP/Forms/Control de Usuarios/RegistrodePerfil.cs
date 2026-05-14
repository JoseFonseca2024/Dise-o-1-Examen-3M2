using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Dto.Usuario;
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

namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    public partial class RegistrodePerfil : Form
    {
        private readonly RegistroUsuarioTemp _temp;
        private readonly IUsuarioRepository _usuarioRepository;

        public RegistrodePerfil(RegistroUsuarioTemp temp, IUsuarioRepository usuarioRepository)
        {
            InitializeComponent();
            _temp = temp;
            _usuarioRepository = usuarioRepository;
        }

        private void ibtnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ibtnConfirmar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            RegistrarUsuario();
        }

        private async void RegistrarUsuario()
        {
            _temp.PrimerNombre = txtPrimerN.Text.Trim();

            _temp.SegundoNombre = txtSegundoN.Text.Trim();

            _temp.PrimerApellido = txtPrimerA.Text.Trim();

            _temp.SegundoApellido = txtSegundoA.Text.Trim();

            _temp.Cedula = mskCedula.Text.Trim();

            _temp.Telefono = mskTelefonoPerfil.Text.Trim();

            _temp.Direccion = txtDirección.Text.Trim();

            var dto = new RegistroUsuarioDto
            {
                EmpresaID = _temp.EmpresaID,

                RolID = _temp.RolID,

                SucursalID = _temp.SucursalID,

                Usuario = new UsuarioCreateDto
                {
                    NombreUsuario = _temp.NombreUsuario,

                    Email = _temp.Email,

                    Clave = _temp.Clave
                },

                Perfil = new PerfilCreateDto
                {
                    PrimerNombre = _temp.PrimerNombre,

                    SegundoNombre = _temp.SegundoNombre,

                    PrimerApellido = _temp.PrimerApellido,

                    SegundoApellido = _temp.SegundoApellido,

                    Cedula = _temp.Cedula,

                    Telefono = _temp.Telefono,

                    Direccion = _temp.Direccion
                }
            };
            
            var response = await _usuarioRepository.RegistrarUsuarioAsync(dto);

            if (response.Success)
            {
                MessageBox.Show(
                    response.Message,
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Cerramos este form
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    response.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtPrimerN.Text))
            {
                MessageBox.Show(
                    "Ingrese el primer nombre.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrimerN.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrimerA.Text))
            {
                MessageBox.Show(
                    "Ingrese el primer apellido.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPrimerA.Focus();

                return false;
            }

            if (string.IsNullOrWhiteSpace(mskCedula.Text))
            {
                MessageBox.Show(
                      "Ingrese el numero de cedula",
                      "Validación",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Warning);

                txtPrimerA.Focus();

                return false;
            }

            if (mskCedula.Text.Length < 16)
            {
                MessageBox.Show(
                      "Ingrese un numero de cedula de 14 digitos",
                      "Validación",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Warning);

                txtPrimerA.Focus();

                return false;
            }

            return true;
        }
    }
}
