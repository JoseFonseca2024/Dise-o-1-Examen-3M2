namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    partial class RegistrodeUsuario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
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
            ibtnContinuar = new FontAwesome.Sharp.IconButton();
            ibtnCancelar = new FontAwesome.Sharp.IconButton();
            label4 = new Label();
            txtClave = new TextBox();
            label5 = new Label();
            txtConfirmarClave = new TextBox();
            ibtnVerContra = new FontAwesome.Sharp.IconButton();
            ibtnVerConfirmaciónCompra = new FontAwesome.Sharp.IconButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.SteelBlue;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("MS Reference Sans Serif", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(414, 60);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "PASO 1: DATOS DE USUARIO";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(ibtnVerConfirmaciónCompra);
            groupBox1.Controls.Add(ibtnVerContra);
            groupBox1.Controls.Add(chckAsignarSucursal);
            groupBox1.Controls.Add(cmbSucursal);
            groupBox1.Controls.Add(cmbRoles);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(lblSucursal);
            groupBox1.Controls.Add(txtConfirmarClave);
            groupBox1.Controls.Add(txtClave);
            groupBox1.Controls.Add(txtNombreUsuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(30, 87);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(355, 283);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Usuario:";
            // 
            // chckAsignarSucursal
            // 
            chckAsignarSucursal.AutoSize = true;
            chckAsignarSucursal.Location = new Point(18, 216);
            chckAsignarSucursal.Name = "chckAsignarSucursal";
            chckAsignarSucursal.Size = new Size(145, 19);
            chckAsignarSucursal.TabIndex = 5;
            chckAsignarSucursal.Text = "Asignar a una Sucursal";
            chckAsignarSucursal.UseVisualStyleBackColor = true;
            chckAsignarSucursal.CheckedChanged += chckAsignarSucursal_CheckedChanged;
            // 
            // cmbSucursal
            // 
            cmbSucursal.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSucursal.FormattingEnabled = true;
            cmbSucursal.Location = new Point(78, 241);
            cmbSucursal.Name = "cmbSucursal";
            cmbSucursal.Size = new Size(263, 23);
            cmbSucursal.TabIndex = 2;
            cmbSucursal.Visible = false;
            // 
            // cmbRoles
            // 
            cmbRoles.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoles.FormattingEnabled = true;
            cmbRoles.Location = new Point(51, 180);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new Size(290, 23);
            cmbRoles.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(63, 143);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(278, 23);
            txtEmail.TabIndex = 1;
            // 
            // lblSucursal
            // 
            lblSucursal.AutoSize = true;
            lblSucursal.Location = new Point(18, 244);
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
            label3.Location = new Point(18, 186);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 0;
            label3.Text = "Rol:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 148);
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
            // ibtnContinuar
            // 
            ibtnContinuar.BackColor = Color.ForestGreen;
            ibtnContinuar.Cursor = Cursors.Hand;
            ibtnContinuar.FlatAppearance.BorderColor = Color.LightGray;
            ibtnContinuar.FlatAppearance.BorderSize = 2;
            ibtnContinuar.FlatStyle = FlatStyle.Flat;
            ibtnContinuar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnContinuar.ForeColor = Color.White;
            ibtnContinuar.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            ibtnContinuar.IconColor = Color.White;
            ibtnContinuar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnContinuar.IconSize = 25;
            ibtnContinuar.ImageAlign = ContentAlignment.MiddleRight;
            ibtnContinuar.Location = new Point(217, 390);
            ibtnContinuar.Name = "ibtnContinuar";
            ibtnContinuar.Size = new Size(154, 37);
            ibtnContinuar.TabIndex = 10;
            ibtnContinuar.Text = "Continuar";
            ibtnContinuar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnContinuar.UseVisualStyleBackColor = false;
            ibtnContinuar.Click += ibtnContinuar_Click;
            // 
            // ibtnCancelar
            // 
            ibtnCancelar.BackColor = Color.Red;
            ibtnCancelar.Cursor = Cursors.Hand;
            ibtnCancelar.FlatAppearance.BorderColor = Color.LightGray;
            ibtnCancelar.FlatAppearance.BorderSize = 2;
            ibtnCancelar.FlatStyle = FlatStyle.Flat;
            ibtnCancelar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnCancelar.ForeColor = Color.White;
            ibtnCancelar.IconChar = FontAwesome.Sharp.IconChar.Close;
            ibtnCancelar.IconColor = Color.White;
            ibtnCancelar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnCancelar.IconSize = 25;
            ibtnCancelar.ImageAlign = ContentAlignment.MiddleRight;
            ibtnCancelar.Location = new Point(48, 392);
            ibtnCancelar.Name = "ibtnCancelar";
            ibtnCancelar.Size = new Size(145, 37);
            ibtnCancelar.TabIndex = 10;
            ibtnCancelar.Text = "Cancelar";
            ibtnCancelar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnCancelar.UseVisualStyleBackColor = false;
            ibtnCancelar.Click += ibtnCancelar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 78);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 0;
            label4.Text = "Clave:";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(63, 75);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(246, 23);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 113);
            label5.Name = "label5";
            label5.Size = new Size(96, 15);
            label5.TabIndex = 0;
            label5.Text = "Confirmar Clave:";
            // 
            // txtConfirmarClave
            // 
            txtConfirmarClave.Location = new Point(120, 110);
            txtConfirmarClave.Name = "txtConfirmarClave";
            txtConfirmarClave.Size = new Size(189, 23);
            txtConfirmarClave.TabIndex = 1;
            txtConfirmarClave.UseSystemPasswordChar = true;
            // 
            // ibtnVerContra
            // 
            ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
            ibtnVerContra.IconColor = Color.Black;
            ibtnVerContra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnVerContra.IconSize = 24;
            ibtnVerContra.Location = new Point(315, 75);
            ibtnVerContra.Name = "ibtnVerContra";
            ibtnVerContra.Size = new Size(26, 23);
            ibtnVerContra.TabIndex = 6;
            ibtnVerContra.UseVisualStyleBackColor = true;
            ibtnVerContra.Click += ibtnVerContra_Click;
            // 
            // ibtnVerConfirmaciónCompra
            // 
            ibtnVerConfirmaciónCompra.IconChar = FontAwesome.Sharp.IconChar.Eye;
            ibtnVerConfirmaciónCompra.IconColor = Color.Black;
            ibtnVerConfirmaciónCompra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnVerConfirmaciónCompra.IconSize = 24;
            ibtnVerConfirmaciónCompra.Location = new Point(315, 109);
            ibtnVerConfirmaciónCompra.Name = "ibtnVerConfirmaciónCompra";
            ibtnVerConfirmaciónCompra.Size = new Size(26, 23);
            ibtnVerConfirmaciónCompra.TabIndex = 6;
            ibtnVerConfirmaciónCompra.UseVisualStyleBackColor = true;
            ibtnVerConfirmaciónCompra.Click += ibtnVerConfirmaciónCompra_Click;
            // 
            // RegistrodeUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(414, 449);
            Controls.Add(ibtnCancelar);
            Controls.Add(ibtnContinuar);
            Controls.Add(groupBox1);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistrodeUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistrodeUsuario";
            Load += RegistrodeUsuario_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private GroupBox groupBox1;
        private ComboBox cmbSucursal;
        private ComboBox cmbRoles;
        private TextBox txtEmail;
        private Label lblSucursal;
        private TextBox txtNombreUsuario;
        private Label label3;
        private Label label2;
        private Label label1;
        private FontAwesome.Sharp.IconButton ibtnContinuar;
        private FontAwesome.Sharp.IconButton ibtnCancelar;
        private CheckBox chckAsignarSucursal;
        private TextBox txtConfirmarClave;
        private TextBox txtClave;
        private Label label5;
        private Label label4;
        private FontAwesome.Sharp.IconButton ibtnVerConfirmaciónCompra;
        private FontAwesome.Sharp.IconButton ibtnVerContra;
    }
}