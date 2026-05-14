namespace SistemaComercialContableAPP.Forms.Cajas
{
    partial class FormCajas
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
            groupBoxGestionCaja = new GroupBox();
            txtSaldoActual = new TextBox();
            txtCuenta = new TextBox();
            txtNombreCaja = new TextBox();
            txtCajaID = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnActualizar = new FontAwesome.Sharp.IconButton();
            btnDeshabilitar = new FontAwesome.Sharp.IconButton();
            btnRegistrar = new FontAwesome.Sharp.IconButton();
            groupBoxSucursal = new GroupBox();
            btnAplicar = new Button();
            cmbSucursales = new ComboBox();
            lblCajas = new Label();
            dgvCajas = new DataGridView();
            panelSuperior = new Panel();
            lblTitulo = new Label();
            panelContenedor.SuspendLayout();
            panelLateral.SuspendLayout();
            groupBoxGestionCaja.SuspendLayout();
            groupBoxSucursal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCajas).BeginInit();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenedor
            // 
            panelContenedor.AutoScroll = true;
            panelContenedor.BackColor = Color.DimGray;
            panelContenedor.Controls.Add(panelLateral);
            panelContenedor.Controls.Add(lblCajas);
            panelContenedor.Controls.Add(dgvCajas);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 60);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1250, 590);
            panelContenedor.TabIndex = 0;
            // 
            // panelLateral
            // 
            panelLateral.AutoScroll = true;
            panelLateral.BackColor = Color.LightGray;
            panelLateral.Controls.Add(groupBoxGestionCaja);
            panelLateral.Controls.Add(groupBoxSucursal);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(400, 590);
            panelLateral.TabIndex = 0;
            // 
            // groupBoxGestionCaja
            // 
            groupBoxGestionCaja.BackColor = Color.Gainsboro;
            groupBoxGestionCaja.Controls.Add(txtSaldoActual);
            groupBoxGestionCaja.Controls.Add(txtCuenta);
            groupBoxGestionCaja.Controls.Add(txtNombreCaja);
            groupBoxGestionCaja.Controls.Add(txtCajaID);
            groupBoxGestionCaja.Controls.Add(label4);
            groupBoxGestionCaja.Controls.Add(label3);
            groupBoxGestionCaja.Controls.Add(label2);
            groupBoxGestionCaja.Controls.Add(label1);
            groupBoxGestionCaja.Controls.Add(btnActualizar);
            groupBoxGestionCaja.Controls.Add(btnDeshabilitar);
            groupBoxGestionCaja.Controls.Add(btnRegistrar);
            groupBoxGestionCaja.Location = new Point(12, 120);
            groupBoxGestionCaja.Name = "groupBoxGestionCaja";
            groupBoxGestionCaja.Size = new Size(370, 360);
            groupBoxGestionCaja.TabIndex = 1;
            groupBoxGestionCaja.TabStop = false;
            groupBoxGestionCaja.Text = "Gestión de Caja";
            // 
            // txtSaldoActual
            // 
            txtSaldoActual.Location = new Point(132, 165);
            txtSaldoActual.Name = "txtSaldoActual";
            txtSaldoActual.ReadOnly = true;
            txtSaldoActual.Size = new Size(200, 23);
            txtSaldoActual.TabIndex = 3;
            // 
            // txtCuenta
            // 
            txtCuenta.Location = new Point(132, 123);
            txtCuenta.Name = "txtCuenta";
            txtCuenta.ReadOnly = true;
            txtCuenta.Size = new Size(200, 23);
            txtCuenta.TabIndex = 2;
            // 
            // txtNombreCaja
            // 
            txtNombreCaja.Location = new Point(132, 81);
            txtNombreCaja.Name = "txtNombreCaja";
            txtNombreCaja.Size = new Size(200, 23);
            txtNombreCaja.TabIndex = 1;
            // 
            // txtCajaID
            // 
            txtCajaID.Location = new Point(132, 40);
            txtCajaID.Name = "txtCajaID";
            txtCajaID.ReadOnly = true;
            txtCajaID.Size = new Size(90, 23);
            txtCajaID.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 168);
            label4.Name = "label4";
            label4.Size = new Size(76, 15);
            label4.TabIndex = 0;
            label4.Text = "Saldo Actual:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 126);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 0;
            label3.Text = "Cuenta :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 84);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 0;
            label2.Text = "Nombre de Caja:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 43);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Caja ID:";
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.RoyalBlue;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.IconChar = FontAwesome.Sharp.IconChar.Edit;
            btnActualizar.IconColor = Color.White;
            btnActualizar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnActualizar.IconSize = 22;
            btnActualizar.Location = new Point(25, 297);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(145, 35);
            btnActualizar.TabIndex = 5;
            btnActualizar.Text = "Actualizar Caja";
            btnActualizar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnDeshabilitar
            // 
            btnDeshabilitar.BackColor = Color.Firebrick;
            btnDeshabilitar.FlatStyle = FlatStyle.Flat;
            btnDeshabilitar.ForeColor = Color.White;
            btnDeshabilitar.IconChar = FontAwesome.Sharp.IconChar.Cancel;
            btnDeshabilitar.IconColor = Color.White;
            btnDeshabilitar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnDeshabilitar.IconSize = 22;
            btnDeshabilitar.Location = new Point(187, 297);
            btnDeshabilitar.Name = "btnDeshabilitar";
            btnDeshabilitar.Size = new Size(145, 35);
            btnDeshabilitar.TabIndex = 6;
            btnDeshabilitar.Text = "Deshabilitar";
            btnDeshabilitar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDeshabilitar.UseVisualStyleBackColor = false;
            btnDeshabilitar.Click += btnDeshabilitar_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.ForestGreen;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.IconChar = FontAwesome.Sharp.IconChar.CirclePlus;
            btnRegistrar.IconColor = Color.White;
            btnRegistrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRegistrar.IconSize = 22;
            btnRegistrar.Location = new Point(25, 240);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(307, 35);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar Nueva Caja";
            btnRegistrar.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // groupBoxSucursal
            // 
            groupBoxSucursal.BackColor = Color.Gainsboro;
            groupBoxSucursal.Controls.Add(btnAplicar);
            groupBoxSucursal.Controls.Add(cmbSucursales);
            groupBoxSucursal.Location = new Point(12, 25);
            groupBoxSucursal.Name = "groupBoxSucursal";
            groupBoxSucursal.Size = new Size(370, 75);
            groupBoxSucursal.TabIndex = 0;
            groupBoxSucursal.TabStop = false;
            groupBoxSucursal.Text = "Selección de Sucursal";
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(255, 31);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(100, 23);
            btnAplicar.TabIndex = 1;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // cmbSucursales
            // 
            cmbSucursales.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSucursales.FormattingEnabled = true;
            cmbSucursales.Location = new Point(18, 31);
            cmbSucursales.Name = "cmbSucursales";
            cmbSucursales.Size = new Size(225, 23);
            cmbSucursales.TabIndex = 0;
            // 
            // lblCajas
            // 
            lblCajas.AutoSize = true;
            lblCajas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCajas.ForeColor = Color.White;
            lblCajas.Location = new Point(420, 40);
            lblCajas.Name = "lblCajas";
            lblCajas.Size = new Size(169, 21);
            lblCajas.TabIndex = 2;
            lblCajas.Text = "CAJAS REGISTRADAS";
            // 
            // dgvCajas
            // 
            dgvCajas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCajas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCajas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCajas.Location = new Point(420, 75);
            dgvCajas.MultiSelect = false;
            dgvCajas.Name = "dgvCajas";
            dgvCajas.ReadOnly = true;
            dgvCajas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCajas.Size = new Size(800, 400);
            dgvCajas.TabIndex = 3;
            dgvCajas.CellClick += dgvCajas_CellClick_1;
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.SteelBlue;
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1250, 60);
            panelSuperior.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("MS Reference Sans Serif", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Size = new Size(1250, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE CAJAS";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormCajas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1250, 650);
            Controls.Add(panelContenedor);
            Controls.Add(panelSuperior);
            Name = "FormCajas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormCajas";
            Load += FormCajas_Load;
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panelLateral.ResumeLayout(false);
            groupBoxGestionCaja.ResumeLayout(false);
            groupBoxGestionCaja.PerformLayout();
            groupBoxSucursal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCajas).EndInit();
            panelSuperior.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContenedor;
        private Panel panelSuperior;
        private Panel panelLateral;

        private Label lblTitulo;
        private Label lblCajas;

        private GroupBox groupBoxSucursal;
        private ComboBox cmbSucursales;
        private Button btnAplicar;

        private DataGridView dgvCajas;

        private GroupBox groupBoxGestionCaja;

        private TextBox txtCajaID;
        private TextBox txtNombreCaja;
        private TextBox txtCuenta;
        private TextBox txtSaldoActual;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;

        private FontAwesome.Sharp.IconButton btnRegistrar;
        private FontAwesome.Sharp.IconButton btnActualizar;
        private FontAwesome.Sharp.IconButton btnDeshabilitar;
    }
}