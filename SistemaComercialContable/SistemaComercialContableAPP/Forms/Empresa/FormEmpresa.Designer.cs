namespace SistemaComercialContableAPP.Forms.Empresa
{
    partial class FormEmpresa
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
            groupBox1 = new GroupBox();
            msktxtTelefono = new MaskedTextBox();
            txtNombreEmpresa = new TextBox();
            txtRUC = new TextBox();
            txtDireccion = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnGuardar = new FontAwesome.Sharp.IconButton();
            label1 = new Label();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(18, 18);
            panel1.Name = "panel1";
            panel1.Size = new Size(741, 396);
            panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(msktxtTelefono);
            groupBox1.Controls.Add(txtNombreEmpresa);
            groupBox1.Controls.Add(txtRUC);
            groupBox1.Controls.Add(txtDireccion);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Location = new Point(25, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(690, 294);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Información General";
            // 
            // msktxtTelefono
            // 
            msktxtTelefono.Location = new Point(186, 191);
            msktxtTelefono.Mask = "aaaa-aaaa";
            msktxtTelefono.Name = "msktxtTelefono";
            msktxtTelefono.Size = new Size(292, 23);
            msktxtTelefono.TabIndex = 9;
            // 
            // txtNombreEmpresa
            // 
            txtNombreEmpresa.Location = new Point(186, 46);
            txtNombreEmpresa.Name = "txtNombreEmpresa";
            txtNombreEmpresa.Size = new Size(292, 23);
            txtNombreEmpresa.TabIndex = 0;
            // 
            // txtRUC
            // 
            txtRUC.Location = new Point(186, 92);
            txtRUC.Name = "txtRUC";
            txtRUC.Size = new Size(292, 23);
            txtRUC.TabIndex = 1;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(186, 140);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(456, 23);
            txtDireccion.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F);
            label2.Location = new Point(34, 46);
            label2.Name = "label2";
            label2.Size = new Size(128, 20);
            label2.TabIndex = 4;
            label2.Text = "Nombre Empresa:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.Location = new Point(34, 92);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 5;
            label3.Text = "RUC:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F);
            label4.Location = new Point(34, 140);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 6;
            label4.Text = "Dirección:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F);
            label5.Location = new Point(34, 188);
            label5.Name = "label5";
            label5.Size = new Size(70, 20);
            label5.TabIndex = 7;
            label5.Text = "Teléfono:";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.ForestGreen;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderColor = Color.LightGray;
            btnGuardar.FlatAppearance.BorderSize = 2;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.IconChar = FontAwesome.Sharp.IconChar.Save;
            btnGuardar.IconColor = Color.White;
            btnGuardar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnGuardar.IconSize = 25;
            btnGuardar.Location = new Point(287, 233);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(185, 37);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar Cambios";
            btnGuardar.TextAlign = ContentAlignment.MiddleRight;
            btnGuardar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft PhagsPa", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 18);
            label1.Name = "label1";
            label1.Size = new Size(223, 25);
            label1.TabIndex = 1;
            label1.Text = "DATOS DE LA EMPRESA";
            // 
            // FormEmpresa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(786, 431);
            Controls.Add(panel1);
            Name = "FormEmpresa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormEmpresa";
            Load += FormEmpresa_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;

        private TextBox txtNombreEmpresa;
        private TextBox txtRUC;
        private TextBox txtDireccion;

        private FontAwesome.Sharp.IconButton btnGuardar;
        private MaskedTextBox msktxtTelefono;
    }
}