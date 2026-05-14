namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    partial class FormControldeUsuarios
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
            ibtnDeshabilitar = new FontAwesome.Sharp.IconButton();
            ibtnActualzarUsuario = new FontAwesome.Sharp.IconButton();
            btnRegistrar = new FontAwesome.Sharp.IconButton();
            grbPerfiles = new GroupBox();
            mskTelefonoPerfil = new MaskedTextBox();
            mskCedula = new MaskedTextBox();
            label8 = new Label();
            label9 = new Label();
            txtDirección = new TextBox();
            label10 = new Label();
            txtSegundoA = new TextBox();
            label7 = new Label();
            txtSegundoN = new TextBox();
            txtPrimerA = new TextBox();
            label4 = new Label();
            label5 = new Label();
            txtPrimerN = new TextBox();
            label6 = new Label();
            groupBox1 = new GroupBox();
            chckAsignarSucursal = new CheckBox();
            cmbSucursal = new ComboBox();
            cmbRoles = new ComboBox();
            txtEmail = new TextBox();
            lblSucursal = new Label();
            txtNombreUsuario = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblProductos = new Label();
            dgvUsuarios = new DataGridView();
            panelSuperior = new Panel();
            lblTitulo = new Label();
            panelContenedor.SuspendLayout();
            panelLateral.SuspendLayout();
            grbPerfiles.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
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
            panelContenedor.Controls.Add(dgvUsuarios);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 60);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1200, 603);
            panelContenedor.TabIndex = 0;
            // 
            // panelLateral
            // 
            panelLateral.BackColor = Color.LightGray;
            panelLateral.Controls.Add(ibtnDeshabilitar);
            panelLateral.Controls.Add(ibtnActualzarUsuario);
            panelLateral.Controls.Add(btnRegistrar);
            panelLateral.Controls.Add(grbPerfiles);
            panelLateral.Controls.Add(groupBox1);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(380, 950);
            panelLateral.TabIndex = 0;
            // 
            // ibtnDeshabilitar
            // 
            ibtnDeshabilitar.BackColor = Color.Firebrick;
            ibtnDeshabilitar.Cursor = Cursors.Hand;
            ibtnDeshabilitar.FlatAppearance.BorderColor = Color.LightGray;
            ibtnDeshabilitar.FlatAppearance.BorderSize = 2;
            ibtnDeshabilitar.FlatStyle = FlatStyle.Flat;
            ibtnDeshabilitar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnDeshabilitar.ForeColor = Color.White;
            ibtnDeshabilitar.IconChar = FontAwesome.Sharp.IconChar.UserSlash;
            ibtnDeshabilitar.IconColor = Color.White;
            ibtnDeshabilitar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnDeshabilitar.IconSize = 25;
            ibtnDeshabilitar.ImageAlign = ContentAlignment.MiddleRight;
            ibtnDeshabilitar.Location = new Point(26, 608);
            ibtnDeshabilitar.Name = "ibtnDeshabilitar";
            ibtnDeshabilitar.Size = new Size(327, 34);
            ibtnDeshabilitar.TabIndex = 9;
            ibtnDeshabilitar.Text = "Deshabilitar Usuario";
            ibtnDeshabilitar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnDeshabilitar.UseVisualStyleBackColor = false;
            ibtnDeshabilitar.Click += ibtnDeshabilitar_Click;
            // 
            // ibtnActualzarUsuario
            // 
            ibtnActualzarUsuario.BackColor = SystemColors.Highlight;
            ibtnActualzarUsuario.Cursor = Cursors.Hand;
            ibtnActualzarUsuario.FlatAppearance.BorderColor = Color.LightGray;
            ibtnActualzarUsuario.FlatAppearance.BorderSize = 2;
            ibtnActualzarUsuario.FlatStyle = FlatStyle.Flat;
            ibtnActualzarUsuario.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnActualzarUsuario.ForeColor = Color.White;
            ibtnActualzarUsuario.IconChar = FontAwesome.Sharp.IconChar.UserPen;
            ibtnActualzarUsuario.IconColor = Color.White;
            ibtnActualzarUsuario.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnActualzarUsuario.IconSize = 25;
            ibtnActualzarUsuario.ImageAlign = ContentAlignment.MiddleRight;
            ibtnActualzarUsuario.Location = new Point(26, 568);
            ibtnActualzarUsuario.Name = "ibtnActualzarUsuario";
            ibtnActualzarUsuario.Size = new Size(327, 34);
            ibtnActualzarUsuario.TabIndex = 9;
            ibtnActualzarUsuario.Text = "Actualiza Usuario";
            ibtnActualzarUsuario.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnActualzarUsuario.UseVisualStyleBackColor = false;
            ibtnActualzarUsuario.Click += ibtnActualzarUsuario_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.ForestGreen;
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderColor = Color.LightGray;
            btnRegistrar.FlatAppearance.BorderSize = 2;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            btnRegistrar.IconColor = Color.White;
            btnRegistrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRegistrar.IconSize = 25;
            btnRegistrar.ImageAlign = ContentAlignment.MiddleRight;
            btnRegistrar.Location = new Point(12, 17);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(355, 37);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrar un Nuevo Usuario";
            btnRegistrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // grbPerfiles
            // 
            grbPerfiles.BackColor = Color.Gainsboro;
            grbPerfiles.Controls.Add(mskTelefonoPerfil);
            grbPerfiles.Controls.Add(mskCedula);
            grbPerfiles.Controls.Add(label8);
            grbPerfiles.Controls.Add(label9);
            grbPerfiles.Controls.Add(txtDirección);
            grbPerfiles.Controls.Add(label10);
            grbPerfiles.Controls.Add(txtSegundoA);
            grbPerfiles.Controls.Add(label7);
            grbPerfiles.Controls.Add(txtSegundoN);
            grbPerfiles.Controls.Add(txtPrimerA);
            grbPerfiles.Controls.Add(label4);
            grbPerfiles.Controls.Add(label5);
            grbPerfiles.Controls.Add(txtPrimerN);
            grbPerfiles.Controls.Add(label6);
            grbPerfiles.Location = new Point(12, 281);
            grbPerfiles.Name = "grbPerfiles";
            grbPerfiles.Size = new Size(355, 272);
            grbPerfiles.TabIndex = 1;
            grbPerfiles.TabStop = false;
            grbPerfiles.Text = "Gestion de Perfiles";
            // 
            // mskTelefonoPerfil
            // 
            mskTelefonoPerfil.Font = new Font("Segoe UI", 9F);
            mskTelefonoPerfil.Location = new Point(74, 192);
            mskTelefonoPerfil.Mask = "aaaa-aaaa";
            mskTelefonoPerfil.Name = "mskTelefonoPerfil";
            mskTelefonoPerfil.Size = new Size(132, 23);
            mskTelefonoPerfil.TabIndex = 5;
            // 
            // mskCedula
            // 
            mskCedula.Font = new Font("Segoe UI", 9F);
            mskCedula.Location = new Point(74, 155);
            mskCedula.Mask = "aaa-aaaaaa-aaaaa";
            mskCedula.Name = "mskCedula";
            mskCedula.Size = new Size(132, 23);
            mskCedula.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.Location = new Point(21, 198);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 3;
            label8.Text = "Telefono:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F);
            label9.Location = new Point(21, 161);
            label9.Name = "label9";
            label9.Size = new Size(47, 15);
            label9.TabIndex = 4;
            label9.Text = "Cedula:";
            // 
            // txtDirección
            // 
            txtDirección.Location = new Point(90, 227);
            txtDirección.Name = "txtDirección";
            txtDirección.Size = new Size(251, 23);
            txtDirección.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(24, 233);
            label10.Name = "label10";
            label10.Size = new Size(60, 15);
            label10.TabIndex = 0;
            label10.Text = "Dirección:";
            // 
            // txtSegundoA
            // 
            txtSegundoA.Location = new Point(128, 123);
            txtSegundoA.Name = "txtSegundoA";
            txtSegundoA.Size = new Size(213, 23);
            txtSegundoA.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 127);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 0;
            label7.Text = "Segundo Apellido:";
            // 
            // txtSegundoN
            // 
            txtSegundoN.Location = new Point(128, 64);
            txtSegundoN.Name = "txtSegundoN";
            txtSegundoN.Size = new Size(213, 23);
            txtSegundoN.TabIndex = 1;
            // 
            // txtPrimerA
            // 
            txtPrimerA.Location = new Point(115, 94);
            txtPrimerA.Name = "txtPrimerA";
            txtPrimerA.Size = new Size(226, 23);
            txtPrimerA.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 68);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 0;
            label4.Text = "Segundo Nombre:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 98);
            label5.Name = "label5";
            label5.Size = new Size(92, 15);
            label5.TabIndex = 0;
            label5.Text = "Primer Apellido:";
            // 
            // txtPrimerN
            // 
            txtPrimerN.Location = new Point(115, 35);
            txtPrimerN.Name = "txtPrimerN";
            txtPrimerN.Size = new Size(226, 23);
            txtPrimerN.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 39);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 0;
            label6.Text = "Primer Nombre:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(chckAsignarSucursal);
            groupBox1.Controls.Add(cmbSucursal);
            groupBox1.Controls.Add(cmbRoles);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(lblSucursal);
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 72);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(355, 203);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gestion de Usuarios";
            // 
            // chckAsignarSucursal
            // 
            chckAsignarSucursal.AutoSize = true;
            chckAsignarSucursal.Location = new Point(21, 141);
            chckAsignarSucursal.Name = "chckAsignarSucursal";
            chckAsignarSucursal.Size = new Size(145, 19);
            chckAsignarSucursal.TabIndex = 4;
            chckAsignarSucursal.Text = "Asignar a una Sucursal";
            chckAsignarSucursal.UseVisualStyleBackColor = true;
            chckAsignarSucursal.CheckedChanged += chckAsignarSucursal_CheckedChanged;
            // 
            // cmbSucursal
            // 
            cmbSucursal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSucursal.FormattingEnabled = true;
            cmbSucursal.Location = new Point(78, 166);
            cmbSucursal.Name = "cmbSucursal";
            cmbSucursal.Size = new Size(263, 23);
            cmbSucursal.TabIndex = 2;
            cmbSucursal.Visible = false;
            // 
            // cmbRoles
            // 
            cmbRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(51, 105);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(290, 23);
            cmbRoles.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(63, 68);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(278, 23);
            txtEmail.TabIndex = 1;
            // 
            // lblSucursal
            // 
            lblSucursal.AutoSize = true;
            lblSucursal.Location = new Point(18, 169);
            lblSucursal.Name = "lblSucursal";
            lblSucursal.Size = new Size(54, 15);
            lblSucursal.TabIndex = 0;
            lblSucursal.Text = "Sucursal:";
            lblSucursal.Visible = false;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(137, 36);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(204, 23);
            txtNombreUsuario.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 111);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 0;
            label3.Text = "Rol:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 73);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Email:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 39);
            label1.Name = "label1";
            label1.Size = new Size(113, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre de Usuario:";
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductos.ForeColor = Color.White;
            lblProductos.Location = new Point(398, 23);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(189, 21);
            lblProductos.TabIndex = 3;
            lblProductos.Text = "REGISTRO DE USUARIO:";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(398, 58);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(774, 327);
            dgvUsuarios.TabIndex = 4;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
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
            lblTitulo.Text = "CONTROL DE USUARIOS";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormControldeUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1200, 663);
            Controls.Add(panelContenedor);
            Controls.Add(panelSuperior);
            Name = "FormControldeUsuarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormProductosyCategoriasGenerales";
            Load += FormControldeUsuarios_Load;
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panelLateral.ResumeLayout(false);
            grbPerfiles.ResumeLayout(false);
            grbPerfiles.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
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
        private DataGridView dgvUsuarios;
        private Button btnAplicar;
        private GroupBox groupBox1;
        private TextBox txtEmail;
        private FontAwesome.Sharp.IconButton btnRegistrar;
        private ComboBox cmbRoles;
        private TextBox txtNombreUsuario;
        private Label label3;
        private Label label2;
        private Label label1;
        private FontAwesome.Sharp.IconButton ibtnActualzarUsuario;
        private FontAwesome.Sharp.IconButton ibtnDeshabilitar;
        private GroupBox grbPerfiles;
        private TextBox txtPrimerN;
        private Label label6;
        private TextBox txtSegundoA;
        private Label label7;
        private TextBox txtSegundoN;
        private TextBox txtPrimerA;
        private Label label4;
        private Label label5;
        private MaskedTextBox mskTelefonoPerfil;
        private MaskedTextBox mskCedula;
        private Label label8;
        private Label label9;
        private TextBox txtDirección;
        private Label label10;
        private ComboBox cmbSucursal;
        private Label lblSucursal;
        private CheckBox chckAsignarSucursal;
    }
}