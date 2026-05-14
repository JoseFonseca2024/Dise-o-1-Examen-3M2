using SistemaComercialContableAPP.Controllers;
using SistemaComercialContableAPP.Models.Dto.CatalogoCuenta;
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

namespace SistemaComercialContableAPP.Forms.CatalogoCuentas
{

    public partial class FormCatalogodeCuentas : Form
    {
        private readonly APIClient _apiClient;
        private readonly LoginResponse _loginData;

        private readonly ICatalogoRepository _catalogoCuentasService;

        public event Action<CatalogoCuentasDto>? CuentaSeleccionada;
        public bool ModoSeleccion = false;
        public FormCatalogodeCuentas(APIClient apiClient, LoginResponse loginData)
        {
            InitializeComponent();
            _apiClient = apiClient;
            _loginData = loginData;
            _catalogoCuentasService = _apiClient.Cuentas;
        }

        private async void CatalogodeCuentas_Load(object sender, EventArgs e)
        {
            await CargarTreeView();
        }

        private async void agregarNuevaCuentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null) return;

            var cuentaPadreSeleccionada = (CatalogoCuentasDto)treeView1.SelectedNode.Tag;

            var form = new CrearCuenta(
                _apiClient,
                _loginData,
                _catalogoCuentasService,
                cuentaPadreSeleccionada.CuentaID,
                cuentaPadreSeleccionada.TipoCuentaID
            );
            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarTreeView();
            }
        }


        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            treeView1.SelectedNode = e.Node;

            //  Si es click derecho → mostrar menú
            if (e.Button == MouseButtons.Right)
            {
                contextMenuStrip1.Show(treeView1, e.Location);
            }
        }

        private async void actualizarCuentaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView1.SelectedNode == null) return;

            var cuentaPadreSeleccionada = (CatalogoCuentasDto)treeView1.SelectedNode.Tag;

            var form = new ActualizarCuenta(_apiClient, _loginData, _catalogoCuentasService, cuentaPadreSeleccionada.CuentaID);

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarTreeView();
            }
        }

        private async Task CargarTreeView()
        {
            var lista = await _catalogoCuentasService.ObtenerCatalogoAsync(_loginData.Usuario.EmpresaID);

            treeView1.Nodes.Clear();

            var lookup = lista.ToLookup(x => x.CuentaPadreID);

            void AgregarNodos(int? CuentaPadreID, TreeNodeCollection nodos)
            {
                foreach (var item in lookup[CuentaPadreID])
                {
                    var nodo = new TreeNode($"{item.CodigoCuenta} - {item.NombreCuenta}")
                    {
                        Tag = item
                    };

                    nodos.Add(nodo);
                    AgregarNodos(item.CuentaID, nodo.Nodes);
                }
            }

            AgregarNodos(null, treeView1.Nodes);
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (treeView1.SelectedNode == null) return;

            var cuenta = (CatalogoCuentasDto)treeView1.SelectedNode.Tag;
            CuentaSeleccionada?.Invoke(cuenta);

            if (ModoSeleccion)
            {
                this.Close();
            }
        }
    }
}
