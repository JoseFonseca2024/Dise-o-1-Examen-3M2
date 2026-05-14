namespace SistemaComercialContableAPP.Forms.Perfil
{
    partial class FormPerfil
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
            panel1 = new Panel();
            groupBox1 = new GroupBox();
            msktxtCedula = new MaskedTextBox();
            btnRegistrarCambios = new FontAwesome.Sharp.IconButton();
            mskbxTelefono = new MaskedTextBox();
            txtSegundoApellido = new TextBox();
            label10 = new Label();
            label7 = new Label();
            txtSegundoNombre = new TextBox();
            txtDireccion = new TextBox();
            txtPrimerApellido = new TextBox();
            label9 = new Label();
            label5 = new Label();
            label8 = new Label();
            label6 = new Label();
            txtPrimerNombre = new TextBox();
            label4 = new Label();
            txtRol = new TextBox();
            txtUser = new TextBox();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(txtRol);
            panel1.Controls.Add(txtUser);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(19, 18);
            panel1.Name = "panel1";
            panel1.Size = new Size(893, 385);
            panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(msktxtCedula);
            groupBox1.Controls.Add(btnRegistrarCambios);
            groupBox1.Controls.Add(mskbxTelefono);
            groupBox1.Controls.Add(txtSegundoApellido);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtSegundoNombre);
            groupBox1.Controls.Add(txtDireccion);
            groupBox1.Controls.Add(txtPrimerApellido);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtPrimerNombre);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(279, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(591, 337);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalles del Perfil";
            // 
            // msktxtCedula
            // 
            msktxtCedula.Location = new Point(80, 142);
            msktxtCedula.Mask = "aaa-aaaaaa-aaaaa";
            msktxtCedula.Name = "msktxtCedula";
            msktxtCedula.Size = new Size(193, 23);
            msktxtCedula.TabIndex = 13;
            // 
            // btnRegistrarCambios
            // 
            btnRegistrarCambios.BackColor = Color.ForestGreen;
            btnRegistrarCambios.Cursor = Cursors.Hand;
            btnRegistrarCambios.FlatAppearance.BorderColor = Color.LightGray;
            btnRegistrarCambios.FlatAppearance.BorderSize = 2;
            btnRegistrarCambios.FlatStyle = FlatStyle.Flat;
            btnRegistrarCambios.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrarCambios.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarCambios.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            btnRegistrarCambios.IconColor = Color.White;
            btnRegistrarCambios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRegistrarCambios.IconSize = 25;
            btnRegistrarCambios.Location = new Point(229, 269);
            btnRegistrarCambios.Margin = new Padding(4, 3, 4, 3);
            btnRegistrarCambios.Name = "btnRegistrarCambios";
            btnRegistrarCambios.Size = new Size(185, 34);
            btnRegistrarCambios.TabIndex = 12;
            btnRegistrarCambios.Text = "Registrar Cambios";
            btnRegistrarCambios.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarCambios.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRegistrarCambios.UseVisualStyleBackColor = false;
            btnRegistrarCambios.Click += ibtnRegistrarCambios_Click;
            // 
            // mskbxTelefono
            // 
            mskbxTelefono.Location = new Point(92, 180);
            mskbxTelefono.Mask = "aaaa-aaaa";
            mskbxTelefono.Name = "mskbxTelefono";
            mskbxTelefono.Size = new Size(181, 23);
            mskbxTelefono.TabIndex = 4;
            // 
            // txtSegundoApellido
            // 
            txtSegundoApellido.Location = new Point(435, 91);
            txtSegundoApellido.Name = "txtSegundoApellido";
            txtSegundoApellido.Size = new Size(137, 23);
            txtSegundoApellido.TabIndex = 3;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(16, 220);
            label10.Name = "label10";
            label10.Size = new Size(75, 20);
            label10.TabIndex = 1;
            label10.Text = "Dirección:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(299, 94);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 1;
            label7.Text = "Segundo Apellido:";
            // 
            // txtSegundoNombre
            // 
            txtSegundoNombre.Location = new Point(435, 48);
            txtSegundoNombre.Name = "txtSegundoNombre";
            txtSegundoNombre.Size = new Size(137, 23);
            txtSegundoNombre.TabIndex = 3;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(92, 220);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(337, 23);
            txtDireccion.TabIndex = 3;
            // 
            // txtPrimerApellido
            // 
            txtPrimerApellido.Location = new Point(138, 88);
            txtPrimerApellido.Name = "txtPrimerApellido";
            txtPrimerApellido.Size = new Size(135, 23);
            txtPrimerApellido.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(16, 183);
            label9.Name = "label9";
            label9.Size = new Size(70, 20);
            label9.TabIndex = 1;
            label9.Text = "Telefono:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(299, 51);
            label5.Name = "label5";
            label5.Size = new Size(130, 20);
            label5.TabIndex = 1;
            label5.Text = "Segundo Nombre:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(16, 142);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 1;
            label8.Text = "Cedula:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(16, 91);
            label6.Name = "label6";
            label6.Size = new Size(116, 20);
            label6.TabIndex = 1;
            label6.Text = "Primer Apellido:";
            // 
            // txtPrimerNombre
            // 
            txtPrimerNombre.Location = new Point(136, 48);
            txtPrimerNombre.Name = "txtPrimerNombre";
            txtPrimerNombre.Size = new Size(137, 23);
            txtPrimerNombre.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(16, 48);
            label4.Name = "label4";
            label4.Size = new Size(114, 20);
            label4.TabIndex = 1;
            label4.Text = "Primer Nombre:";
            // 
            // txtRol
            // 
            txtRol.Location = new Point(61, 193);
            txtRol.Name = "txtRol";
            txtRol.ReadOnly = true;
            txtRol.Size = new Size(165, 23);
            txtRol.TabIndex = 3;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(89, 154);
            txtUser.Name = "txtUser";
            txtUser.ReadOnly = true;
            txtUser.Size = new Size(137, 23);
            txtUser.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.usuario;
            pictureBox1.Location = new Point(77, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 83);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 193);
            label3.Name = "label3";
            label3.Size = new Size(34, 20);
            label3.TabIndex = 1;
            label3.Text = "Rol:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 155);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 1;
            label2.Text = "Usuario:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft PhagsPa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 11);
            label1.Name = "label1";
            label1.Size = new Size(205, 25);
            label1.TabIndex = 0;
            label1.Text = "PERFIL DEL USUARIO:";
            // 
            // FormPerfil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(930, 431);
            Controls.Add(panel1);
            Name = "FormPerfil";
            Text = "FormPerfil";
            Load += FormPerfil_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private TextBox txtRol;
        private TextBox txtUser;
        private PictureBox pictureBox1;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox txtSegundoApellido;
        private Label label7;
        private TextBox txtSegundoNombre;
        private TextBox txtPrimerApellido;
        private Label label9;
        private Label label5;
        private Label label6;
        private TextBox txtPrimerNombre;
        private Label label4;
        private FontAwesome.Sharp.IconButton btnRegistrarCambios;
        private MaskedTextBox mskbxTelefono;
        private MaskedTextBox msktxtCedula;
        private Label label8;
        private Label label10;
        private TextBox txtDireccion;
    }
}