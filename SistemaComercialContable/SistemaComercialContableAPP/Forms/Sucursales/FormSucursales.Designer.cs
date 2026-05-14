namespace SistemaComercialContableAPP.Forms.Sucursales
{
    partial class FormSucursales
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
            panel1 = new Panel();
            dgvSucursales = new DataGridView();
            label5 = new Label();
            groupBox1 = new GroupBox();
            txtNombreSucursal = new TextBox();
            txtDireccion = new TextBox();
            mskTelefono = new MaskedTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ibtnRegistrar = new FontAwesome.Sharp.IconButton();
            ibtnEditar = new FontAwesome.Sharp.IconButton();
            ibtnEliminar = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSucursales).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Gainsboro;
            panel1.Controls.Add(dgvSucursales);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(24, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(860, 394);
            panel1.TabIndex = 0;
            // 
            // dgvSucursales
            // 
            dgvSucursales.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSucursales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSucursales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSucursales.Location = new Point(357, 58);
            dgvSucursales.Name = "dgvSucursales";
            dgvSucursales.ReadOnly = true;
            dgvSucursales.Size = new Size(478, 309);
            dgvSucursales.TabIndex = 0;
            dgvSucursales.CellClick += dgvSucursales_CellClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft PhagsPa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(357, 20);
            label5.Name = "label5";
            label5.Size = new Size(267, 25);
            label5.TabIndex = 1;
            label5.Text = "SUCURSALES REGISTRADAS:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightGray;
            groupBox1.Controls.Add(txtNombreSucursal);
            groupBox1.Controls.Add(txtDireccion);
            groupBox1.Controls.Add(mskTelefono);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(ibtnRegistrar);
            groupBox1.Controls.Add(ibtnEditar);
            groupBox1.Controls.Add(ibtnEliminar);
            groupBox1.Location = new Point(23, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(314, 336);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Campos de Gestión de Sucursales";
            // 
            // txtNombreSucursal
            // 
            txtNombreSucursal.Location = new Point(139, 57);
            txtNombreSucursal.Name = "txtNombreSucursal";
            txtNombreSucursal.Size = new Size(155, 23);
            txtNombreSucursal.TabIndex = 0;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(82, 97);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(212, 23);
            txtDireccion.TabIndex = 1;
            // 
            // mskTelefono
            // 
            mskTelefono.Location = new Point(82, 135);
            mskTelefono.Mask = "0000-0000";
            mskTelefono.Name = "mskTelefono";
            mskTelefono.Size = new Size(212, 23);
            mskTelefono.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 60);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 4;
            label1.Text = "Nombre Sucursal:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 100);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 5;
            label2.Text = "Dirección:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 138);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 6;
            label3.Text = "Teléfono:";
            // 
            // ibtnRegistrar
            // 
            ibtnRegistrar.BackColor = Color.SeaGreen;
            ibtnRegistrar.Cursor = Cursors.Hand;
            ibtnRegistrar.FlatAppearance.BorderSize = 2;
            ibtnRegistrar.FlatStyle = FlatStyle.Flat;
            ibtnRegistrar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnRegistrar.ForeColor = Color.White;
            ibtnRegistrar.IconChar = FontAwesome.Sharp.IconChar.PlusSquare;
            ibtnRegistrar.IconColor = Color.White;
            ibtnRegistrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnRegistrar.IconSize = 20;
            ibtnRegistrar.Location = new Point(18, 201);
            ibtnRegistrar.Name = "ibtnRegistrar";
            ibtnRegistrar.Size = new Size(276, 31);
            ibtnRegistrar.TabIndex = 8;
            ibtnRegistrar.Text = "Registrar";
            ibtnRegistrar.TextAlign = ContentAlignment.MiddleRight;
            ibtnRegistrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnRegistrar.UseVisualStyleBackColor = false;
            ibtnRegistrar.Click += ibtnRegistrar_Click;
            // 
            // ibtnEditar
            // 
            ibtnEditar.BackColor = Color.SteelBlue;
            ibtnEditar.Cursor = Cursors.Hand;
            ibtnEditar.FlatAppearance.BorderSize = 2;
            ibtnEditar.FlatStyle = FlatStyle.Flat;
            ibtnEditar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnEditar.ForeColor = Color.White;
            ibtnEditar.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            ibtnEditar.IconColor = Color.White;
            ibtnEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEditar.IconSize = 20;
            ibtnEditar.Location = new Point(18, 240);
            ibtnEditar.Name = "ibtnEditar";
            ibtnEditar.Size = new Size(276, 31);
            ibtnEditar.TabIndex = 9;
            ibtnEditar.Text = "Editar";
            ibtnEditar.TextAlign = ContentAlignment.MiddleRight;
            ibtnEditar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEditar.UseVisualStyleBackColor = false;
            ibtnEditar.Click += ibtnEditar_Click;
            // 
            // ibtnEliminar
            // 
            ibtnEliminar.BackColor = Color.Firebrick;
            ibtnEliminar.Cursor = Cursors.Hand;
            ibtnEliminar.FlatAppearance.BorderSize = 2;
            ibtnEliminar.FlatStyle = FlatStyle.Flat;
            ibtnEliminar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnEliminar.ForeColor = Color.White;
            ibtnEliminar.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            ibtnEliminar.IconColor = Color.White;
            ibtnEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEliminar.IconSize = 20;
            ibtnEliminar.Location = new Point(18, 279);
            ibtnEliminar.Name = "ibtnEliminar";
            ibtnEliminar.Size = new Size(276, 31);
            ibtnEliminar.TabIndex = 10;
            ibtnEliminar.Text = "Eliminar";
            ibtnEliminar.TextAlign = ContentAlignment.MiddleRight;
            ibtnEliminar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEliminar.UseVisualStyleBackColor = false;
            ibtnEliminar.Click += ibtnEliminar_Click;
            // 
            // FormSucursales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(908, 421);
            Controls.Add(panel1);
            Name = "FormSucursales";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormSucursales";
            Load += FormSucursales_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSucursales).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;

        private GroupBox groupBox1;

        private DataGridView dgvSucursales;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;

        private TextBox txtNombreSucursal;
        private TextBox txtDireccion;

        private MaskedTextBox mskTelefono;

        private FontAwesome.Sharp.IconButton ibtnRegistrar;
        private FontAwesome.Sharp.IconButton ibtnEditar;
        private FontAwesome.Sharp.IconButton ibtnEliminar;
    }
}