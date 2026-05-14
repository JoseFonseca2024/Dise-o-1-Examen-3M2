namespace SistemaComercialContableAPP
{
    partial class LoginForm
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
            pictureBox1 = new PictureBox();
            label2 = new Label();
            txtNombre = new TextBox();
            ibtnVerContra = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            txtContra = new TextBox();
            btnIngresar = new Button();
            lnllblCrearUsuario = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(60, 27);
            label1.Name = "label1";
            label1.Size = new Size(237, 29);
            label1.TabIndex = 0;
            label1.Text = "INICIO DE SESION";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.usuario;
            pictureBox1.Location = new Point(141, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 83);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(23, 173);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 0;
            label2.Text = "Usuario:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(97, 173);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(253, 23);
            txtNombre.TabIndex = 1;
            // 
            // ibtnVerContra
            // 
            ibtnVerContra.IconChar = FontAwesome.Sharp.IconChar.Eye;
            ibtnVerContra.IconColor = Color.Black;
            ibtnVerContra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnVerContra.IconSize = 24;
            ibtnVerContra.Location = new Point(317, 213);
            ibtnVerContra.Name = "ibtnVerContra";
            ibtnVerContra.Size = new Size(33, 23);
            ibtnVerContra.TabIndex = 3;
            ibtnVerContra.UseVisualStyleBackColor = true;
            ibtnVerContra.Click += ibtnVerContra_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(23, 212);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 0;
            label3.Text = "Contraseña:";
            // 
            // txtContra
            // 
            txtContra.Location = new Point(121, 212);
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(190, 23);
            txtContra.TabIndex = 2;
            txtContra.UseSystemPasswordChar = true;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.ForestGreen;
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(121, 275);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(120, 32);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lnllblCrearUsuario
            // 
            lnllblCrearUsuario.AutoSize = true;
            lnllblCrearUsuario.LinkColor = Color.White;
            lnllblCrearUsuario.Location = new Point(47, 248);
            lnllblCrearUsuario.Name = "lnllblCrearUsuario";
            lnllblCrearUsuario.Size = new Size(282, 15);
            lnllblCrearUsuario.TabIndex = 6;
            lnllblCrearUsuario.TabStop = true;
            lnllblCrearUsuario.Text = "¿Primera vez en registrase? Por favor cree un usuario";
            lnllblCrearUsuario.LinkClicked += lnllblCrearUsuario_LinkClicked;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(362, 320);
            Controls.Add(lnllblCrearUsuario);
            Controls.Add(btnIngresar);
            Controls.Add(ibtnVerContra);
            Controls.Add(txtContra);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox txtNombre;
        private FontAwesome.Sharp.IconButton ibtnVerContra;
        private Label label3;
        private TextBox txtContra;
        private Button btnIngresar;
        private LinkLabel lnllblCrearUsuario;
    }
}
