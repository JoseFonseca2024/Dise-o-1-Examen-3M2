namespace SistemaComercialContableAPP.Forms.Inventario
{
    partial class FormCatalogoPorSucursal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelContenedor = new Panel();
            panelLateral = new Panel();
            ibtnMayMin = new FontAwesome.Sharp.IconButton();
            btnInicializar = new FontAwesome.Sharp.IconButton();
            groupBox1 = new GroupBox();
            txtStockMinimo = new TextBox();
            txtStockActual = new TextBox();
            txtStockMaximo = new TextBox();
            txtCodigoProducto = new TextBox();
            txtNombreProducto = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBoxSucursal = new GroupBox();
            btnAplicar = new Button();
            cmbSucursales = new ComboBox();
            lblProductos = new Label();
            dgvProductos = new DataGridView();
            panelSuperior = new Panel();
            lblTitulo = new Label();
            panelContenedor.SuspendLayout();
            panelLateral.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBoxSucursal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenedor
            // 
            panelContenedor.AutoScroll = true;
            panelContenedor.AutoScrollMinSize = new Size(0, 950);
            panelContenedor.BackColor = Color.DimGray;
            panelContenedor.Controls.Add(panelLateral);
            panelContenedor.Controls.Add(lblProductos);
            panelContenedor.Controls.Add(dgvProductos);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 60);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1200, 515);
            panelContenedor.TabIndex = 0;
            // 
            // panelLateral
            // 
            panelLateral.AutoScroll = true;
            panelLateral.BackColor = Color.LightGray;
            panelLateral.Controls.Add(ibtnMayMin);
            panelLateral.Controls.Add(btnInicializar);
            panelLateral.Controls.Add(groupBox1);
            panelLateral.Controls.Add(groupBoxSucursal);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(380, 950);
            panelLateral.TabIndex = 0;
            // 
            // ibtnMayMin
            // 
            ibtnMayMin.BackColor = Color.RoyalBlue;
            ibtnMayMin.Cursor = Cursors.Hand;
            ibtnMayMin.FlatAppearance.BorderColor = Color.LightGray;
            ibtnMayMin.FlatAppearance.BorderSize = 2;
            ibtnMayMin.FlatStyle = FlatStyle.Flat;
            ibtnMayMin.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnMayMin.ForeColor = Color.White;
            ibtnMayMin.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            ibtnMayMin.IconColor = Color.White;
            ibtnMayMin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnMayMin.IconSize = 25;
            ibtnMayMin.ImageAlign = ContentAlignment.MiddleRight;
            ibtnMayMin.Location = new Point(12, 416);
            ibtnMayMin.Name = "ibtnMayMin";
            ibtnMayMin.Size = new Size(355, 37);
            ibtnMayMin.TabIndex = 10;
            ibtnMayMin.Text = "Actualizar Maximos yMinimos";
            ibtnMayMin.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnMayMin.UseVisualStyleBackColor = false;
            ibtnMayMin.Click += ibtnMayMin_Click;
            // 
            // btnInicializar
            // 
            btnInicializar.BackColor = Color.ForestGreen;
            btnInicializar.Cursor = Cursors.Hand;
            btnInicializar.FlatAppearance.BorderColor = Color.LightGray;
            btnInicializar.FlatAppearance.BorderSize = 2;
            btnInicializar.FlatStyle = FlatStyle.Flat;
            btnInicializar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInicializar.ForeColor = Color.White;
            btnInicializar.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            btnInicializar.IconColor = Color.White;
            btnInicializar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnInicializar.IconSize = 25;
            btnInicializar.ImageAlign = ContentAlignment.MiddleRight;
            btnInicializar.Location = new Point(12, 117);
            btnInicializar.Name = "btnInicializar";
            btnInicializar.Size = new Size(355, 37);
            btnInicializar.TabIndex = 10;
            btnInicializar.Text = "Inicializar Inventario";
            btnInicializar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInicializar.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(txtStockMinimo);
            groupBox1.Controls.Add(txtStockActual);
            groupBox1.Controls.Add(txtStockMaximo);
            groupBox1.Controls.Add(txtCodigoProducto);
            groupBox1.Controls.Add(txtNombreProducto);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 173);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(355, 226);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gestión del Stock";
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.Location = new Point(113, 144);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.Size = new Size(36, 23);
            txtStockMinimo.TabIndex = 1;
            // 
            // txtStockActual
            // 
            txtStockActual.Location = new Point(113, 110);
            txtStockActual.Name = "txtStockActual";
            txtStockActual.ReadOnly = true;
            txtStockActual.Size = new Size(36, 23);
            txtStockActual.TabIndex = 1;
            // 
            // txtStockMaximo
            // 
            txtStockMaximo.Location = new Point(113, 176);
            txtStockMaximo.Name = "txtStockMaximo";
            txtStockMaximo.Size = new Size(36, 23);
            txtStockMaximo.TabIndex = 1;
            // 
            // txtCodigoProducto
            // 
            txtCodigoProducto.Location = new Point(132, 72);
            txtCodigoProducto.Name = "txtCodigoProducto";
            txtCodigoProducto.ReadOnly = true;
            txtCodigoProducto.Size = new Size(202, 23);
            txtCodigoProducto.TabIndex = 1;
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Location = new Point(132, 35);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.ReadOnly = true;
            txtNombreProducto.Size = new Size(202, 23);
            txtNombreProducto.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 181);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 0;
            label5.Text = "Stock Maximo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 147);
            label4.Name = "label4";
            label4.Size = new Size(84, 15);
            label4.TabIndex = 0;
            label4.Text = "Stock Minimo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 114);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 0;
            label3.Text = "Stock Actual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 75);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 0;
            label2.Text = "Codigo Producto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 40);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre Producto:";
            // 
            // groupBoxSucursal
            // 
            groupBoxSucursal.BackColor = Color.Gainsboro;
            groupBoxSucursal.Controls.Add(btnAplicar);
            groupBoxSucursal.Controls.Add(cmbSucursales);
            groupBoxSucursal.Location = new Point(12, 30);
            groupBoxSucursal.Name = "groupBoxSucursal";
            groupBoxSucursal.Size = new Size(355, 71);
            groupBoxSucursal.TabIndex = 1;
            groupBoxSucursal.TabStop = false;
            groupBoxSucursal.Text = "Selección de Sucursal";
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(245, 29);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(101, 23);
            btnAplicar.TabIndex = 15;
            btnAplicar.Text = "Aplicar Sucursal";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // cmbSucursales
            // 
            cmbSucursales.FormattingEnabled = true;
            cmbSucursales.Location = new Point(11, 29);
            cmbSucursales.Name = "cmbSucursales";
            cmbSucursales.Size = new Size(229, 23);
            cmbSucursales.TabIndex = 14;
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductos.ForeColor = Color.White;
            lblProductos.Location = new Point(398, 42);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(183, 21);
            lblProductos.TabIndex = 3;
            lblProductos.Text = "STOCK DE PRODUCTOS";
            // 
            // dgvProductos
            // 
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(398, 72);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(757, 327);
            dgvProductos.TabIndex = 4;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.SteelBlue;
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1200, 60);
            panelSuperior.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("MS Reference Sans Serif", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1200, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CATALOGO POR SUCURSAL";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormCatalogoPorSucursal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1200, 575);
            Controls.Add(panelContenedor);
            Controls.Add(panelSuperior);
            Name = "FormCatalogoPorSucursal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormProductosyCategoriasGenerales";
            Load += FormCatalogoPorSucursal_Load;
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panelLateral.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxSucursal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            panelSuperior.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContenedor;

        private Panel panelSuperior;
        private Panel panelLateral;

        private Label lblTitulo;
        private GroupBox groupBoxSucursal;
        private Label lblProductos;
        private DataGridView dgvProductos;
        private OpenFileDialog openFileDialog1;
        private ComboBox cmbSucursales;
        private Button btnAplicar;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtNombreProducto;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox txtCodigoProducto;
        private TextBox txtStockMaximo;
        private TextBox txtStockMinimo;
        private TextBox txtStockActual;
        private FontAwesome.Sharp.IconButton ibtnMayMin;
        private FontAwesome.Sharp.IconButton btnInicializar;
    }
}