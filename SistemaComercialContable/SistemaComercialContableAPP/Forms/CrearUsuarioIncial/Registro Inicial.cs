using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.Empresa;
using SistemaComercialContableAPP.Models.Dto.Login;
using SistemaComercialContableAPP.Models.Dto.Perfil;
using SistemaComercialContableAPP.Models.Dto.Usuario;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaComercialContableAPP.Forms.CrearUsuarioIncial
{
    public partial class RegistroInicial : Form
    {
        private readonly APIClient _apiClient;
        public RegistroInicial(APIClient apiClient)
        {
            InitializeComponent();
            _apiClient = apiClient;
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

        private void ibtnVerContra2_Click(object sender, EventArgs e)
        {
            if (txtConfirmarClave.UseSystemPasswordChar == true)
            {
                ibtnVerContra2.IconChar = FontAwesome.Sharp.IconChar.EyeLowVision;
                txtConfirmarClave.UseSystemPasswordChar = false;
            }
            else
            {
                ibtnVerContra2.IconChar = FontAwesome.Sharp.IconChar.Eye;
                txtConfirmarClave.UseSystemPasswordChar = true;
            }
        }

        private async void ibtnRegistrar_Click(object sender, EventArgs e)
        {
            if (!verificarUsuario() || !VerificarEmpresa() || !VerificarPerfil()) return;

            var dto = new RegistroInicialDto
            {
                Empresa = new EmpresaCreateDto
                {
                    NombreEmpresa = NombreEmpresa.Text.Trim(),
                    RUC = txtRUC.Text.Trim(),
                    Direccion = txtDireccionEmpresa.Text.Trim(),
                    Telefono = mskTelefonoEmpresa.Text.Trim()
                },
                Usuario = new UsuarioCreateDto
                {
                    NombreUsuario = txtNombreUsuario.Text.Trim(),
                    Email = txtEmail.Text.Trim(), 
                    Clave = txtClave.Text
                },
                Perfil = new PerfilCreateDto
                {
                    PrimerNombre = txtPNombre.Text.Trim(),
                    SegundoNombre = txtSNombre.Text.Trim(),
                    PrimerApellido = txtPApellido.Text.Trim(),
                    SegundoApellido = txtSApellido.Text.Trim(),
                    Cedula = mskCedula.Text.Trim(),
                    Telefono = mskTelefonoPerfil.Text.Trim(),
                    Direccion = txtDireccionPerfil.Text.Trim()
                }
            };

            this.Cursor = Cursors.WaitCursor;

            try
            {
                var (success, message) = await _apiClient.Autenticacion.RegistrarInicialAsync(dto);

                if (success)
                {
                    MessageBox.Show(message, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show(message, "Error al registrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private bool verificarUsuario()
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text))
            {
                MostrarError("El nombre de usuario está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MostrarError("La clave está vacía, por favor rellene el campo");
                return false;
            }

            if (txtClave.Text.Length < 8)
            {
                MessageBox.Show("La clave debe tener al menos 8 caracteres",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MostrarError("El email está vacía, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmarClave.Text))
            {
                MostrarError("La verificación de clave está vacía, por favor rellene el campo");
                return false;
            }

            if (txtClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("Las claves no coinciden, por favor verifique",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            return true;
        }

        private bool VerificarEmpresa()
        {
            if (string.IsNullOrWhiteSpace(NombreEmpresa.Text))
            {
                MostrarError("El nombre de la empresa está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRUC.Text))
            {
                MostrarError("El RUC está vacío, por favor rellene el campo");
                return false;
            }

            if (txtRUC.Text.Length != 14)
            {
                MessageBox.Show("El RUC debe tener exactamente 14 dígitos",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (string.IsNullOrWhiteSpace(mskTelefonoEmpresa.Text))
            {
                MostrarError("El teléfono de la empresa está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDireccionEmpresa.Text))
            {
                MostrarError("La dirección de la empresa está vacía, por favor rellene el campo");
                return false;
            }

            return true;
        }

        private bool VerificarPerfil()
        {
            if (string.IsNullOrWhiteSpace(txtPNombre.Text))
            {
                MostrarError("El primer nombre está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPApellido.Text))
            {
                MostrarError("El primer apellido está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(mskTelefonoPerfil.Text))
            {
                MostrarError("El teléfono está vacío, por favor rellene el campo");
                return false;
            }

            if (string.IsNullOrWhiteSpace(mskCedula.Text))
            {
                MostrarError("La cédula está vacía, por favor rellene el campo");
                return false;
            }

            if (mskCedula.Text.Length != 16) //incluyendo espacio
            {
                MessageBox.Show("La cédula debe tener exactamente 14 dígitos",
                                "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDireccionPerfil.Text))
            {
                MostrarError("La dirección está vacía, por favor rellene el campo");
                return false;
            }

            return true;
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }
    }
}
