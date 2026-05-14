namespace SistemaComercialContableAPP.Forms.CrearUsuarioIncial
{
    partial class RegistroInicial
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
            label1 = new Label();
            gbxUsuario = new GroupBox();
            ibtnVerContra2 = new FontAwesome.Sharp.IconButton();
            ibtnVerContra = new FontAwesome.Sharp.IconButton();
            txtConfirmarClave = new TextBox();
            txtClave = new TextBox();
            txtEmail = new TextBox();
            txtNombreUsuario = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label16 = new Label();
            label2 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            mskTelefonoPerfil = new MaskedTextBox();
            mskCedula = new MaskedTextBox();
            txtDireccionPerfil = new TextBox();
            txtSApellido = new TextBox();
            txtPApellido = new TextBox();
            txtSNombre = new TextBox();
            txtPNombre = new TextBox();
            label11 = new Label();
            label12 = new Label();
            label7 = new Label();
            label9 = new Label();
            label6 = new Label();
            label10 = new Label();
            label8 = new Label();
            label13 = new Label();
            groupBox2 = new GroupBox();
            mskTelefonoEmpresa = new MaskedTextBox();
            txtDireccionEmpresa = new TextBox();
            txtRUC = new TextBox();
            NombreEmpresa = new TextBox();
            label15 = new Label();
            label18 = new Label();
            label20 = new Label();
            label14 = new Label();
            ibtnRegistrar = new FontAwesome.Sharp.IconButton();
            gbxUsuario.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 17F, FontStyle.Bold);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(382, 20);
            label1.Name = "label1";
            label1.Size = new Size(383, 29);
            label1.TabIndex = 1;
            label1.Text = "PASO 1: DATOS DEL USUARIO";
            // 
            // gbxUsuario
            // 
            gbxUsuario.BackColor = Color.Gainsboro;
            gbxUsuario.Controls.Add(ibtnVerContra2);
            gbxUsuario.Controls.Add(ibtnVerContra);
            gbxUsuario.Controls.Add(txtConfirmarClave);
            gbxUsuario.Controls.Add(txtClave);
            gbxUsuario.Controls.Add(txtEmail);
            gbxUsuario.Controls.Add(txtNombreUsuario);
            gbxUsuario.Controls.Add(label4);
            gbxUsuario.Controls.Add(label3);
            gbxUsuario.Controls.Add(label16);
            gbxUsuario.Controls.Add(label2);
            gbxUsuario.Font = new Font("Microsoft Sans Serif", 12F);
            gbxUsuario.ForeColor = Color.Black;
            gbxUsuario.Location = new Point(289, 63);
            gbxUsuario.Name = "gbxUsuario";
            gbxUsuario.Size = new Size(544, 169);
            gbxUsuario.TabIndex = 2;
            gbxUsuario.TabStop = false;
            gbxUsuario.Text = "Datos del Usuario";
            // 
            // ibtnVerContra2
            // 
            ibtnVerContra2.IconChar = FontAwesome.Sharp.IconChar.Eye;
            ibtnVerContra2.IconColor = Color.Black;
            ibtnVerContra2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnVerContra2.IconSize = 24;
            ibtnVerContra2.Location = new Point(431, 125);
            ibtnVerContra2.Name = "ibtnVerContra2";
            ibtnVerContra2.Size = new Size(33, 23);
            ibtnVerContra2.TabIndex = 4;
            ibtnVerContra2.UseVisualStyleBackColor = true;
            ibtnVerContra2.Click += ibtnVerContra2_Click;
            // 
            // ibtnVerContra
            // 
            ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
            ibtnVerContra.IconColor = Color.Black;
            ibtnVerContra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnVerContra.IconSize = 24;
            ibtnVerContra.Location = new Point(431, 90);
            ibtnVerContra.Name = "ibtnVerContra";
            ibtnVerContra.Size = new Size(33, 23);
            ibtnVerContra.TabIndex = 4;
            ibtnVerContra.UseVisualStyleBackColor = true;
            ibtnVerContra.Click += ibtnVerContra_Click;
            // 
            // txtConfirmarClave
            // 
            txtConfirmarClave.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmarClave.Location = new Point(201, 125);
            txtConfirmarClave.Name = "txtConfirmarClave";
            txtConfirmarClave.Size = new Size(224, 24);
            txtConfirmarClave.TabIndex = 1;
            txtConfirmarClave.UseSystemPasswordChar = true;
            // 
            // txtClave
            // 
            txtClave.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClave.Location = new Point(115, 92);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(310, 24);
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(114, 64);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(350, 21);
            txtEmail.TabIndex = 1;
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreUsuario.Location = new Point(203, 37);
            txtNombreUsuario.Multiline = true;
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(261, 21);
            txtNombreUsuario.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10F);
            label4.Location = new Point(62, 125);
            label4.Name = "label4";
            label4.Size = new Size(133, 17);
            label4.TabIndex = 0;
            label4.Text = "Confirmación Clave:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10F);
            label3.Location = new Point(62, 92);
            label3.Name = "label3";
            label3.Size = new Size(47, 17);
            label3.TabIndex = 0;
            label3.Text = "Clave:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 10F);
            label16.Location = new Point(62, 65);
            label16.Name = "label16";
            label16.Size = new Size(46, 17);
            label16.TabIndex = 0;
            label16.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F);
            label2.Location = new Point(62, 39);
            label2.Name = "label2";
            label2.Size = new Size(135, 17);
            label2.TabIndex = 0;
            label2.Text = "Nombre de Usuario:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 17F, FontStyle.Bold);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(123, 252);
            label5.Name = "label5";
            label5.Size = new Size(358, 29);
            label5.TabIndex = 1;
            label5.Text = "PASO 2: DATOS DEL PERFIL";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Gainsboro;
            groupBox1.Controls.Add(mskTelefonoPerfil);
            groupBox1.Controls.Add(mskCedula);
            groupBox1.Controls.Add(txtDireccionPerfil);
            groupBox1.Controls.Add(txtSApellido);
            groupBox1.Controls.Add(txtPApellido);
            groupBox1.Controls.Add(txtSNombre);
            groupBox1.Controls.Add(txtPNombre);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label8);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(30, 296);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(544, 229);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Perfil";
            // 
            // mskTelefonoPerfil
            // 
            mskTelefonoPerfil.Font = new Font("Microsoft Sans Serif", 11F);
            mskTelefonoPerfil.Location = new Point(93, 156);
            mskTelefonoPerfil.Mask = "aaaa-aaaa";
            mskTelefonoPerfil.Name = "mskTelefonoPerfil";
            mskTelefonoPerfil.Size = new Size(132, 24);
            mskTelefonoPerfil.TabIndex = 2;
            // 
            // mskCedula
            // 
            mskCedula.Font = new Font("Microsoft Sans Serif", 11F);
            mskCedula.Location = new Point(85, 121);
            mskCedula.Mask = "aaa-aaaaaa-aaaaa";
            mskCedula.Name = "mskCedula";
            mskCedula.Size = new Size(132, 24);
            mskCedula.TabIndex = 2;
            // 
            // txtDireccionPerfil
            // 
            txtDireccionPerfil.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDireccionPerfil.Location = new Point(100, 192);
            txtDireccionPerfil.Multiline = true;
            txtDireccionPerfil.Name = "txtDireccionPerfil";
            txtDireccionPerfil.Size = new Size(428, 21);
            txtDireccionPerfil.TabIndex = 1;
            txtDireccionPerfil.UseSystemPasswordChar = true;
            // 
            // txtSApellido
            // 
            txtSApellido.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSApellido.Location = new Point(393, 72);
            txtSApellido.Multiline = true;
            txtSApellido.Name = "txtSApellido";
            txtSApellido.Size = new Size(135, 21);
            txtSApellido.TabIndex = 1;
            // 
            // txtPApellido
            // 
            txtPApellido.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPApellido.Location = new Point(129, 71);
            txtPApellido.Multiline = true;
            txtPApellido.Name = "txtPApellido";
            txtPApellido.Size = new Size(126, 21);
            txtPApellido.TabIndex = 1;
            // 
            // txtSNombre
            // 
            txtSNombre.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSNombre.Location = new Point(393, 39);
            txtSNombre.Multiline = true;
            txtSNombre.Name = "txtSNombre";
            txtSNombre.Size = new Size(135, 21);
            txtSNombre.TabIndex = 1;
            // 
            // txtPNombre
            // 
            txtPNombre.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPNombre.Location = new Point(129, 40);
            txtPNombre.Multiline = true;
            txtPNombre.Name = "txtPNombre";
            txtPNombre.Size = new Size(126, 21);
            txtPNombre.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 10F);
            label11.Location = new Point(268, 73);
            label11.Name = "label11";
            label11.Size = new Size(123, 17);
            label11.TabIndex = 0;
            label11.Text = "Segunda Apellido:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 10F);
            label12.Location = new Point(23, 192);
            label12.Name = "label12";
            label12.Size = new Size(71, 17);
            label12.TabIndex = 0;
            label12.Text = "Dirección:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10F);
            label7.Location = new Point(23, 161);
            label7.Name = "label7";
            label7.Size = new Size(68, 17);
            label7.TabIndex = 0;
            label7.Text = "Telefono:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 10F);
            label9.Location = new Point(268, 40);
            label9.Name = "label9";
            label9.Size = new Size(123, 17);
            label9.TabIndex = 0;
            label9.Text = "Segunda Nombre:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10F);
            label6.Location = new Point(23, 124);
            label6.Name = "label6";
            label6.Size = new Size(56, 17);
            label6.TabIndex = 0;
            label6.Text = "Cedula:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 10F);
            label10.Location = new Point(20, 73);
            label10.Name = "label10";
            label10.Size = new Size(107, 17);
            label10.TabIndex = 0;
            label10.Text = "Primer Apellido:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 10F);
            label8.Location = new Point(20, 40);
            label8.Name = "label8";
            label8.Size = new Size(107, 17);
            label8.TabIndex = 0;
            label8.Text = "Primer Nombre:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 17F, FontStyle.Bold);
            label13.ForeColor = SystemColors.Control;
            label13.Location = new Point(648, 252);
            label13.Name = "label13";
            label13.Size = new Size(415, 29);
            label13.TabIndex = 1;
            label13.Text = "PASO 3: DATOS DE LA EMPRESA";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Gainsboro;
            groupBox2.Controls.Add(mskTelefonoEmpresa);
            groupBox2.Controls.Add(txtDireccionEmpresa);
            groupBox2.Controls.Add(txtRUC);
            groupBox2.Controls.Add(NombreEmpresa);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(label18);
            groupBox2.Controls.Add(label20);
            groupBox2.Controls.Add(label14);
            groupBox2.Font = new Font("Microsoft Sans Serif", 12F);
            groupBox2.ForeColor = Color.Black;
            groupBox2.Location = new Point(603, 294);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(512, 170);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos de la Empresa";
            // 
            // mskTelefonoEmpresa
            // 
            mskTelefonoEmpresa.Font = new Font("Microsoft Sans Serif", 11F);
            mskTelefonoEmpresa.Location = new Point(93, 133);
            mskTelefonoEmpresa.Mask = "aaaa-aaaa";
            mskTelefonoEmpresa.Name = "mskTelefonoEmpresa";
            mskTelefonoEmpresa.Size = new Size(102, 24);
            mskTelefonoEmpresa.TabIndex = 2;
            // 
            // txtDireccionEmpresa
            // 
            txtDireccionEmpresa.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDireccionEmpresa.Location = new Point(100, 104);
            txtDireccionEmpresa.Multiline = true;
            txtDireccionEmpresa.Name = "txtDireccionEmpresa";
            txtDireccionEmpresa.Size = new Size(392, 21);
            txtDireccionEmpresa.TabIndex = 1;
            txtDireccionEmpresa.UseSystemPasswordChar = true;
            // 
            // txtRUC
            // 
            txtRUC.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRUC.Location = new Point(70, 71);
            txtRUC.Multiline = true;
            txtRUC.Name = "txtRUC";
            txtRUC.Size = new Size(230, 21);
            txtRUC.TabIndex = 1;
            // 
            // NombreEmpresa
            // 
            NombreEmpresa.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            NombreEmpresa.Location = new Point(148, 40);
            NombreEmpresa.Multiline = true;
            NombreEmpresa.Name = "NombreEmpresa";
            NombreEmpresa.Size = new Size(152, 21);
            NombreEmpresa.TabIndex = 1;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 10F);
            label15.Location = new Point(20, 104);
            label15.Name = "label15";
            label15.Size = new Size(71, 17);
            label15.TabIndex = 0;
            label15.Text = "Dirección:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Microsoft Sans Serif", 10F);
            label18.Location = new Point(20, 71);
            label18.Name = "label18";
            label18.Size = new Size(41, 17);
            label18.TabIndex = 0;
            label18.Text = "RUC:";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Microsoft Sans Serif", 10F);
            label20.Location = new Point(20, 40);
            label20.Name = "label20";
            label20.Size = new Size(122, 17);
            label20.TabIndex = 0;
            label20.Text = "Nombre Empresa:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 10F);
            label14.Location = new Point(21, 136);
            label14.Name = "label14";
            label14.Size = new Size(68, 17);
            label14.TabIndex = 0;
            label14.Text = "Telefono:";
            // 
            // ibtnRegistrar
            // 
            ibtnRegistrar.BackColor = Color.SeaGreen;
            ibtnRegistrar.Cursor = Cursors.Hand;
            ibtnRegistrar.FlatAppearance.BorderSize = 2;
            ibtnRegistrar.FlatStyle = FlatStyle.Flat;
            ibtnRegistrar.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnRegistrar.ForeColor = Color.White;
            ibtnRegistrar.IconChar = FontAwesome.Sharp.IconChar.UserCheck;
            ibtnRegistrar.IconColor = Color.White;
            ibtnRegistrar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnRegistrar.IconSize = 20;
            ibtnRegistrar.Location = new Point(469, 543);
            ibtnRegistrar.Margin = new Padding(4, 3, 4, 3);
            ibtnRegistrar.Name = "ibtnRegistrar";
            ibtnRegistrar.Size = new Size(267, 31);
            ibtnRegistrar.TabIndex = 25;
            ibtnRegistrar.Text = "Registrar";
            ibtnRegistrar.TextAlign = ContentAlignment.MiddleRight;
            ibtnRegistrar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnRegistrar.UseVisualStyleBackColor = false;
            ibtnRegistrar.Click += ibtnRegistrar_Click;
            // 
            // RegistroInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1164, 586);
            Controls.Add(ibtnRegistrar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(gbxUsuario);
            Controls.Add(label13);
            Controls.Add(label5);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistroInicial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro Inicial";
            gbxUsuario.ResumeLayout(false);
            gbxUsuario.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox gbxUsuario;
        private TextBox txtNombreUsuario;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtConfirmarClave;
        private TextBox txtClave;
        private FontAwesome.Sharp.IconButton ibtnVerContra2;
        private FontAwesome.Sharp.IconButton ibtnVerContra;
        private Label label5;
        private GroupBox groupBox1;
        private TextBox txtSApellido;
        private TextBox txtPApellido;
        private TextBox txtSNombre;
        private TextBox txtPNombre;
        private Label label11;
        private Label label9;
        private Label label10;
        private Label label8;
        private MaskedTextBox mskTelefonoPerfil;
        private MaskedTextBox mskCedula;
        private Label label12;
        private Label label7;
        private Label label6;
        private TextBox txtDireccionPerfil;
        private Label label13;
        private GroupBox groupBox2;
        private TextBox txtDireccionEmpresa;
        private TextBox txtRUC;
        private TextBox NombreEmpresa;
        private Label label15;
        private Label label18;
        private Label label20;
        private MaskedTextBox mskTelefonoEmpresa;
        private Label label14;
        private FontAwesome.Sharp.IconButton ibtnRegistrar;
        private TextBox txtEmail;
        private Label label16;
    }
}