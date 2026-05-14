namespace SistemaComercialContableAPP.Forms.CatalogoCuentas
{
    partial class ActualizarCuenta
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
            label2 = new Label();
            txtNombre = new TextBox();
            ibtnAceptar = new FontAwesome.Sharp.IconButton();
            lblFondo1 = new Label();
            lblFondo2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(47, 36);
            label1.Name = "label1";
            label1.Size = new Size(256, 33);
            label1.TabIndex = 3;
            label1.Text = "Actualizar cuenta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(139, 20);
            label2.TabIndex = 3;
            label2.Text = "Nombre Cuenta:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 102);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(336, 23);
            txtNombre.TabIndex = 4;
            // 
            // ibtnAceptar
            // 
            ibtnAceptar.BackColor = Color.DarkGreen;
            ibtnAceptar.ForeColor = Color.White;
            ibtnAceptar.IconChar = FontAwesome.Sharp.IconChar.Check;
            ibtnAceptar.IconColor = Color.White;
            ibtnAceptar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnAceptar.IconSize = 25;
            ibtnAceptar.Location = new Point(128, 145);
            ibtnAceptar.Name = "ibtnAceptar";
            ibtnAceptar.Size = new Size(123, 39);
            ibtnAceptar.TabIndex = 5;
            ibtnAceptar.Text = "Aceptar";
            ibtnAceptar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnAceptar.UseVisualStyleBackColor = false;
            ibtnAceptar.Click += ibtnAceptar_Click;
            // 
            // lblFondo1
            // 
            lblFondo1.BackColor = Color.DarkOrange;
            lblFondo1.Location = new Point(281, 173);
            lblFondo1.Name = "lblFondo1";
            lblFondo1.Size = new Size(191, 86);
            lblFondo1.TabIndex = 6;
            // 
            // lblFondo2
            // 
            lblFondo2.BackColor = Color.SteelBlue;
            lblFondo2.Location = new Point(-33, -57);
            lblFondo2.Name = "lblFondo2";
            lblFondo2.Size = new Size(113, 93);
            lblFondo2.TabIndex = 7;
            // 
            // ActualizarCuenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(360, 205);
            Controls.Add(lblFondo2);
            Controls.Add(lblFondo1);
            Controls.Add(ibtnAceptar);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ActualizarCuenta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crear nueva cuenta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNombre;
        private FontAwesome.Sharp.IconButton ibtnAceptar;
        private Label lblFondo1;
        private Label lblFondo2;
    }
}