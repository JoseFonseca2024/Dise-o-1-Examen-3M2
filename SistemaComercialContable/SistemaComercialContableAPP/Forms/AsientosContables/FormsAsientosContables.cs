using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Forms.CatalogoCuentas;
using SistemaComercialContableAPP.Models.Dto.CatalogoCuenta;
using SistemaComercialContableAPP.Models.Dto.Login;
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

namespace SistemaComercialContableAPP.Forms.AsientosContables
{
    public partial class FormsAsientosContables : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        private readonly IAsientoContableRepository
            _asientoRepository;

        private readonly ICatalogoRepository
            _catalogoRepository;

        private readonly AsientosContablesService
            _service;

        private BindingList<DetalleAsientoDto>
            _detalles = [];

        private CatalogoCuentasDto?
            _cuentaSeleccionada;

        public FormsAsientosContables(
            APIClient apiClient,
            LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = apiClient;
            _loginData = loginData;

            _asientoRepository =
                _apiClient.Asiento;

            _catalogoRepository =
                _apiClient.Cuentas;

            _service =
                new AsientosContablesService();
        }

        private void FormsAsientosContables_Load(
            object sender,
            EventArgs e)
        {
            ConfigurarGrid();

            dtpFechaAsiento.Value =
                DateTime.Now;
        }

        private void ConfigurarGrid()
        {
            dgvDetallesAsientos
                .AutoGenerateColumns = false;

            dgvDetallesAsientos
                .Columns.Clear();

            dgvDetallesAsientos
                .Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "CodigoCuenta",

                    HeaderText =
                        "Código",

                    Width = 120
                });

            dgvDetallesAsientos
                .Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "NombreCuenta",

                    HeaderText =
                        "Cuenta",

                    Width = 260
                });

            dgvDetallesAsientos
                .Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "Debe",

                    HeaderText =
                        "Debe",

                    Width = 120,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Format = "N2"
                        }
                });

            dgvDetallesAsientos
                .Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName =
                        "Haber",

                    HeaderText =
                        "Haber",

                    Width = 120,

                    DefaultCellStyle =
                        new DataGridViewCellStyle
                        {
                            Format = "N2"
                        }
                });

            dgvDetallesAsientos
                .DataSource = _detalles;
        }

        private void ibtnConsultar_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                var form =
                    new FormCatalogodeCuentas(
                        _apiClient,
                        _loginData)
                    {
                        ModoSeleccion = true
                    };

                form.CuentaSeleccionada += cuenta =>
                {
                    _cuentaSeleccionada =
                        cuenta;

                    txtCodigo.Text =
                        cuenta.CodigoCuenta;

                    txtNombre.Text =
                        cuenta.NombreCuenta;
                };

                form.ShowDialog();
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

        private void ibtnAgregar_Click(
            object sender,
            EventArgs e)
        {
            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show(
                    "Seleccione una cuenta.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ObtenerValores(
                out decimal debe,
                out decimal haber,
                out string mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!_service.ValidarDebeHaber(
                _cuentaSeleccionada.CuentaID,
                debe,
                haber,
                out mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_service.ExisteDuplicado(
                _detalles,
                _cuentaSeleccionada.CuentaID))
            {
                MessageBox.Show(
                    "La cuenta ya fue agregada.",
                    "Duplicado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _detalles.Add(
                new DetalleAsientoDto
                {
                    CuentaID =
                        _cuentaSeleccionada.CuentaID,

                    CodigoCuenta =
                        _cuentaSeleccionada.CodigoCuenta,

                    NombreCuenta =
                        _cuentaSeleccionada.NombreCuenta,

                    Debe = debe,
                    Haber = haber
                });

            ActualizarDiferencia();

            LimpiarCampos();
        }

        private void ibtnEditar_Click(
            object sender,
            EventArgs e)
        {
            if (
                dgvDetallesAsientos
                .CurrentRow?
                .DataBoundItem
                is not DetalleAsientoDto detalle
            )
            {
                MessageBox.Show(
                    "Seleccione un detalle.",
                    "Atención",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_cuentaSeleccionada == null)
            {
                MessageBox.Show(
                    "Seleccione una cuenta.");

                return;
            }

            if (!ObtenerValores(
                out decimal debe,
                out decimal haber,
                out string mensaje))
            {
                MessageBox.Show(mensaje);

                return;
            }

            if (!_service.ValidarDebeHaber(
                _cuentaSeleccionada.CuentaID,
                debe,
                haber,
                out mensaje))
            {
                MessageBox.Show(mensaje);

                return;
            }

            if (_service.ExisteDuplicado(
                _detalles,
                _cuentaSeleccionada.CuentaID,
                detalle))
            {
                MessageBox.Show(
                    "La cuenta ya existe.");

                return;
            }

            if (
                MessageBox.Show(
                    "¿Desea actualizar el detalle?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question)
                == DialogResult.No
            )
            {
                return;
            }

            detalle.CuentaID =
                _cuentaSeleccionada.CuentaID;

            detalle.CodigoCuenta =
                _cuentaSeleccionada.CodigoCuenta;

            detalle.NombreCuenta =
                _cuentaSeleccionada.NombreCuenta;

            detalle.Debe = debe;
            detalle.Haber = haber;

            dgvDetallesAsientos.Refresh();

            ActualizarDiferencia();

            LimpiarCampos();
        }

        private void ibtnEliminar_Click(
            object sender,
            EventArgs e)
        {
            if (
                dgvDetallesAsientos
                .CurrentRow?
                .DataBoundItem
                is not DetalleAsientoDto detalle
            )
            {
                MessageBox.Show(
                    "Seleccione un detalle.");

                return;
            }

            if (
                MessageBox.Show(
                    "¿Eliminar detalle?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question)
                == DialogResult.No
            )
            {
                return;
            }

            _detalles.Remove(detalle);

            ActualizarDiferencia();

            LimpiarCampos();
        }

        private void dgvDetallesAsientos_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (
                dgvDetallesAsientos
                .Rows[e.RowIndex]
                .DataBoundItem
                is not DetalleAsientoDto detalle
            )
            {
                return;
            }

            txtCodigo.Text =
                detalle.CodigoCuenta;

            txtNombre.Text =
                detalle.NombreCuenta;

            txtDebe.Text =
                detalle.Debe.ToString("N2");

            txtHaber.Text =
                detalle.Haber.ToString("N2");

            _cuentaSeleccionada =
                new CatalogoCuentasDto
                {
                    CuentaID =
                        detalle.CuentaID,

                    CodigoCuenta =
                        detalle.CodigoCuenta,

                    NombreCuenta =
                        detalle.NombreCuenta
                };
        }

        private async void ibnRegistrarAsiento_Click(
            object sender,
            EventArgs e)
        {
            if (!_service.ValidarAsiento(
                _detalles,
                out string mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (
                MessageBox.Show(
                    "¿Desea registrar el asiento?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question)
                == DialogResult.No
            )
            {
                return;
            }

            await RegistrarAsientoAsync();
        }

        private async Task RegistrarAsientoAsync()
        {
            try
            {
                Cursor =
                    Cursors.WaitCursor;

                var asiento =
                    _service.ConstruirAsiento(
                        _loginData.Usuario.EmpresaID,
                        dtpFechaAsiento.Value,
                        txtConcepto.Text,
                        _detalles);

                var resultado =
                    await _asientoRepository
                        .CrearAsync(
                            asiento);

                MessageBox.Show(
                    resultado.Message,
                    "Información",
                    MessageBoxButtons.OK,
                    resultado.Success
                        ? MessageBoxIcon.Information
                        : MessageBoxIcon.Error);

                if (resultado.Success)
                {
                    LimpiarFormularioCompleto();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor =
                    Cursors.Default;
            }
        }

        private bool ObtenerValores(
            out decimal debe,
            out decimal haber,
            out string mensaje)
        {
            mensaje = "";

            debe = 0;
            haber = 0;

            if (
                string.IsNullOrWhiteSpace(
                    txtDebe.Text)
                &&
                string.IsNullOrWhiteSpace(
                    txtHaber.Text)
            )
            {
                mensaje =
                    "Debe ingresar debe o haber.";

                return false;
            }

            if (
                !string.IsNullOrWhiteSpace(
                    txtDebe.Text)
                &&
                !decimal.TryParse(
                    txtDebe.Text,
                    out debe)
            )
            {
                mensaje =
                    "Debe inválido.";

                return false;
            }

            if (
                !string.IsNullOrWhiteSpace(
                    txtHaber.Text)
                &&
                !decimal.TryParse(
                    txtHaber.Text,
                    out haber)
            )
            {
                mensaje =
                    "Haber inválido.";

                return false;
            }

            return true;
        }

        private void ActualizarDiferencia()
        {
            decimal diferencia =
                _service
                .CalcularDiferencia(
                    _detalles);

            lblDiferencia.Text =
                $"Diferencia: {diferencia:N2}";

            lblDiferencia.ForeColor =
                diferencia == 0
                ? Color.Green
                : Color.Red;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDebe.Clear();
            txtHaber.Clear();

            _cuentaSeleccionada = null;
        }

        private void LimpiarFormularioCompleto()
        {
            _detalles.Clear();

            txtConcepto.Clear();

            LimpiarCampos();

            lblDiferencia.Text =
                "Diferencia: 0.00";

            lblDiferencia.ForeColor =
                Color.Black;
        }
    }
}
