namespace SistemaComercialContableAPP.Forms.Control_de_Usuarios
{
    partial class RegistrodePerfil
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
            ibtnConfirmar = new FontAwesome.Sharp.IconButton();
            ibtnRegresar = new FontAwesome.Sharp.IconButton();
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
            grbPerfiles.SuspendLayout();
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
            lblTitulo.Text = "PASO 2: DATOS DEL PERFIL";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ibtnConfirmar
            // 
            ibtnConfirmar.BackColor = Color.ForestGreen;
            ibtnConfirmar.Cursor = Cursors.Hand;
            ibtnConfirmar.FlatAppearance.BorderColor = Color.LightGray;
            ibtnConfirmar.FlatAppearance.BorderSize = 2;
            ibtnConfirmar.FlatStyle = FlatStyle.Flat;
            ibtnConfirmar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnConfirmar.ForeColor = Color.White;
            ibtnConfirmar.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            ibtnConfirmar.IconColor = Color.White;
            ibtnConfirmar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnConfirmar.IconSize = 25;
            ibtnConfirmar.ImageAlign = ContentAlignment.MiddleRight;
            ibtnConfirmar.Location = new Point(217, 387);
            ibtnConfirmar.Name = "ibtnConfirmar";
            ibtnConfirmar.Size = new Size(154, 37);
            ibtnConfirmar.TabIndex = 10;
            ibtnConfirmar.Text = "Confirmar";
            ibtnConfirmar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnConfirmar.UseVisualStyleBackColor = false;
            ibtnConfirmar.Click += ibtnConfirmar_Click;
            // 
            // ibtnRegresar
            // 
            ibtnRegresar.BackColor = Color.Red;
            ibtnRegresar.Cursor = Cursors.Hand;
            ibtnRegresar.FlatAppearance.BorderColor = Color.LightGray;
            ibtnRegresar.FlatAppearance.BorderSize = 2;
            ibtnRegresar.FlatStyle = FlatStyle.Flat;
            ibtnRegresar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ibtnRegresar.ForeColor = Color.White;
            ibtnRegresar.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            ibtnRegresar.IconColor = Color.White;
            ibtnRegresar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnRegresar.IconSize = 25;
            ibtnRegresar.ImageAlign = ContentAlignment.MiddleRight;
            ibtnRegresar.Location = new Point(48, 389);
            ibtnRegresar.Name = "ibtnRegresar";
            ibtnRegresar.Size = new Size(145, 37);
            ibtnRegresar.TabIndex = 10;
            ibtnRegresar.Text = "Regresar";
            ibtnRegresar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnRegresar.UseVisualStyleBackColor = false;
            ibtnRegresar.Click += ibtnRegresar_Click;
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
            grbPerfiles.Location = new Point(30, 76);
            grbPerfiles.Name = "grbPerfiles";
            grbPerfiles.Size = new Size(355, 295);
            grbPerfiles.TabIndex = 11;
            grbPerfiles.TabStop = false;
            grbPerfiles.Text = "Datos del perfil:";
            // 
            // mskTelefonoPerfil
            // 
            mskTelefonoPerfil.Font = new Font("Microsoft Sans Serif", 11F);
            mskTelefonoPerfil.Location = new Point(74, 203);
            mskTelefonoPerfil.Mask = "aaaa-aaaa";
            mskTelefonoPerfil.Name = "mskTelefonoPerfil";
            mskTelefonoPerfil.Size = new Size(132, 24);
            mskTelefonoPerfil.TabIndex = 5;
            // 
            // mskCedula
            // 
            mskCedula.Font = new Font("Microsoft Sans Serif", 11F);
            mskCedula.Location = new Point(74, 167);
            mskCedula.Mask = "aaa-aaaaaa-aaaaa";
            mskCedula.Name = "mskCedula";
            mskCedula.Size = new Size(132, 24);
            mskCedula.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.Location = new Point(21, 209);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 3;
            label8.Text = "Telefono:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F);
            label9.Location = new Point(21, 173);
            label9.Name = "label9";
            label9.Size = new Size(47, 15);
            label9.TabIndex = 4;
            label9.Text = "Cedula:";
            // 
            // txtDirección
            // 
            txtDirección.Location = new Point(90, 239);
            txtDirección.Name = "txtDirección";
            txtDirección.Size = new Size(251, 23);
            txtDirección.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(24, 245);
            label10.Name = "label10";
            label10.Size = new Size(60, 15);
            label10.TabIndex = 0;
            label10.Text = "Dirección:";
            // 
            // txtSegundoA
            // 
            txtSegundoA.Location = new Point(128, 133);
            txtSegundoA.Name = "txtSegundoA";
            txtSegundoA.Size = new Size(213, 23);
            txtSegundoA.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 137);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 0;
            label7.Text = "Segundo Apellido:";
            // 
            // txtSegundoN
            // 
            txtSegundoN.Location = new Point(128, 67);
            txtSegundoN.Name = "txtSegundoN";
            txtSegundoN.Size = new Size(213, 23);
            txtSegundoN.TabIndex = 1;
            // 
            // txtPrimerA
            // 
            txtPrimerA.Location = new Point(115, 100);
            txtPrimerA.Name = "txtPrimerA";
            txtPrimerA.Size = new Size(226, 23);
            txtPrimerA.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 71);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 0;
            label4.Text = "Segundo Nombre:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 104);
            label5.Name = "label5";
            label5.Size = new Size(92, 15);
            label5.TabIndex = 0;
            label5.Text = "Primer Apellido:";
            // 
            // txtPrimerN
            // 
            txtPrimerN.Location = new Point(115, 31);
            txtPrimerN.Name = "txtPrimerN";
            txtPrimerN.Size = new Size(226, 23);
            txtPrimerN.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 35);
            label6.Name = "label6";
            label6.Size = new Size(92, 15);
            label6.TabIndex = 0;
            label6.Text = "Primer Nombre:";
            // 
            // RegistrodePerfil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(414, 459);
            Controls.Add(grbPerfiles);
            Controls.Add(ibtnRegresar);
            Controls.Add(ibtnConfirmar);
            Controls.Add(lblTitulo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegistrodePerfil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegistrodePerfil";
            grbPerfiles.ResumeLayout(false);
            grbPerfiles.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private FontAwesome.Sharp.IconButton ibtnConfirmar;
        private FontAwesome.Sharp.IconButton ibtnRegresar;
        private GroupBox grbPerfiles;
        private MaskedTextBox mskTelefonoPerfil;
        private MaskedTextBox mskCedula;
        private Label label8;
        private Label label9;
        private TextBox txtDirección;
        private Label label10;
        private TextBox txtSegundoA;
        private Label label7;
        private TextBox txtSegundoN;
        private TextBox txtPrimerA;
        private Label label4;
        private Label label5;
        private TextBox txtPrimerN;
        private Label label6;
    }
}