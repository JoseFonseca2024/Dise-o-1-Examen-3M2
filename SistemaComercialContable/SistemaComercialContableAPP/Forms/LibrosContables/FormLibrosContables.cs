using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.LibrosContables;
using SistemaComercialContableAPP.Models.Dto.Login;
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

namespace SistemaComercialContableAPP.Forms.LibrosContables
{
    public partial class FormLibrosContables : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        private readonly LibrosService _service;

        private List<LibroDiarioDto> _diario = new();
        private List<LibroMayorDto> _mayor = new();

        private int indiceActual = 0;
        private string tipoActual = "";

        public FormLibrosContables(APIClient api, LoginResponse loginData)
        {
            InitializeComponent();

            _apiClient = api;
            _loginData = loginData;

            _service = new LibrosService(api.Libro);

            cmbTipo.Items.Add("Libro Mayor");
            cmbTipo.Items.Add("Libro Diario");

            printDocument1.PrintPage += PrintDocument_PrintPage;
        }

        private async void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario(out DateTime desde, out DateTime hasta))
                return;

            try
            {
                Cursor = Cursors.WaitCursor;

                tipoActual = cmbTipo.SelectedItem!.ToString()!;

                if (tipoActual == "Libro Diario")
                    _diario = await _service.GetDiario(desde, hasta);
                else
                    _mayor = await _service.GetMayor(desde, hasta);

                indiceActual = 0;

                if ((tipoActual == "Libro Diario" && !_diario.Any()) ||
                    (tipoActual == "Libro Mayor" && !_mayor.Any()))
                {
                    MessageBox.Show("No hay datos para mostrar");
                    return;
                }

                MostrarVistaPrevia();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private bool ValidarFormulario(out DateTime desde, out DateTime hasta)
        {
            desde = dtpFechaIncial.Value.Date;
            hasta = dtpFechaFinal.Value.Date;

            if (cmbTipo.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de libro");
                return false;
            }

            if (desde > hasta)
            {
                MessageBox.Show("Rango inválido");
                return false;
            }

            return true;
        }

        private void MostrarVistaPrevia()
        {
            new PrintPreviewDialog
            {
                Document = printDocument1,
                Width = 900,
                Height = 700
            }.ShowDialog();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (tipoActual == "Libro Diario")
                PrintDiario(e);
            else
                PrintMayor(e);
        }

        private void PrintDiario(PrintPageEventArgs e)
        {
            float y = e.MarginBounds.Top;
            float left = e.MarginBounds.Left;

            Font font = new Font("Arial", 9);
            Font bold = new Font("Arial", 9, FontStyle.Bold);

            float line = font.GetHeight(e.Graphics);

            float xCuenta = left + 40;
            float xDebe = left + 300;
            float xHaber = left + 450;

            while (indiceActual < _diario.Count)
            {
                var asiento = _diario[indiceActual];

                if (y + line > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                e.Graphics.DrawString(asiento.Fecha.ToString("dd/MM/yyyy") + " - " + asiento.Descripcion,
                    bold, Brushes.Black, left, y);

                y += line * 1.5f;

                decimal totalDebe = 0;
                decimal totalHaber = 0;

                foreach (var d in asiento.Detalles)
                {
                    e.Graphics.DrawString(d.NombreCuenta, font, Brushes.Black, xCuenta, y);

                    if (d.Debe > 0)
                        e.Graphics.DrawString(d.Debe.ToString("N2"), font, Brushes.Black, xDebe, y);

                    if (d.Haber > 0)
                        e.Graphics.DrawString(d.Haber.ToString("N2"), font, Brushes.Black, xHaber, y);

                    totalDebe += d.Debe;
                    totalHaber += d.Haber;

                    y += line;
                }

                e.Graphics.DrawLine(Pens.Black, xDebe, y, xHaber + 80, y);

                e.Graphics.DrawString(totalDebe.ToString("N2"), bold, Brushes.Black, xDebe, y);
                e.Graphics.DrawString(totalHaber.ToString("N2"), bold, Brushes.Black, xHaber, y);

                y += line * 2;

                indiceActual++;
            }

            e.HasMorePages = false;
            indiceActual = 0;
        }

        private void PrintMayor(PrintPageEventArgs e)
        {
            float y = e.MarginBounds.Top;
            float left = e.MarginBounds.Left;

            Font font = new Font("Arial", 9);
            Font bold = new Font("Arial", 9, FontStyle.Bold);

            float line = font.GetHeight(e.Graphics);

            float xFecha = left;
            float xCuenta = left + 120;
            float xDebe = left + 300;
            float xHaber = left + 400;
            float xSaldo = left + 500;

            while (indiceActual < _mayor.Count)
            {
                var cuenta = _mayor[indiceActual];

                if (y + line > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                e.Graphics.DrawString(cuenta.NombreCuenta, bold, Brushes.Black, left, y);
                y += line * 1.5f;

                foreach (var m in cuenta.Movimientos)
                {
                    e.Graphics.DrawString(m.Fecha.ToString("dd/MM/yyyy"), font, Brushes.Black, xFecha, y);
                    e.Graphics.DrawString(cuenta.NombreCuenta, font, Brushes.Black, xCuenta, y);

                    e.Graphics.DrawString(m.Debe.ToString("N2"), font, Brushes.Black, xDebe, y);
                    e.Graphics.DrawString(m.Haber.ToString("N2"), font, Brushes.Black, xHaber, y);
                    e.Graphics.DrawString(m.Saldo.ToString("N2"), font, Brushes.Black, xSaldo, y);

                    y += line;
                }

                y += line;

                indiceActual++;
            }

            e.HasMorePages = false;
            indiceActual = 0;
        }
    }
}
