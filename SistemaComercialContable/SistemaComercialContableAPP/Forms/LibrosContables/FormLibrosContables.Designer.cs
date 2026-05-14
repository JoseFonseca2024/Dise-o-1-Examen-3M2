namespace SistemaComercialContableAPP.Forms.LibrosContables
{
    partial class FormLibrosContables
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
            lblFondo2 = new Label();
            lblFondo1 = new Label();
            label1 = new Label();
            label2 = new Label();
            cmbTipo = new ComboBox();
            label3 = new Label();
            dtpFechaIncial = new DateTimePicker();
            label4 = new Label();
            dtpFechaFinal = new DateTimePicker();
            btnGenerar = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            SuspendLayout();
            // 
            // lblFondo2
            // 
            lblFondo2.BackColor = Color.SteelBlue;
            lblFondo2.Location = new Point(-45, -37);
            lblFondo2.Name = "lblFondo2";
            lblFondo2.Size = new Size(113, 93);
            lblFondo2.TabIndex = 9;
            // 
            // lblFondo1
            // 
            lblFondo1.BackColor = Color.DarkOrange;
            lblFondo1.Location = new Point(351, 209);
            lblFondo1.Name = "lblFondo1";
            lblFondo1.Size = new Size(149, 86);
            lblFondo1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(106, 23);
            label1.Name = "label1";
            label1.Size = new Size(208, 33);
            label1.TabIndex = 10;
            label1.Text = "Generar Libro";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(136, 20);
            label2.TabIndex = 11;
            label2.Text = "Libro a generar:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(154, 79);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(190, 23);
            cmbTipo.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(12, 120);
            label3.Name = "label3";
            label3.Size = new Size(116, 20);
            label3.TabIndex = 11;
            label3.Text = "Fecha Inicial:";
            // 
            // dtpFechaIncial
            // 
            dtpFechaIncial.Format = DateTimePickerFormat.Short;
            dtpFechaIncial.Location = new Point(154, 117);
            dtpFechaIncial.Name = "dtpFechaIncial";
            dtpFechaIncial.Size = new Size(190, 23);
            dtpFechaIncial.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(12, 159);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 11;
            label4.Text = "Fecha Final:";
            // 
            // dtpFechaFinal
            // 
            dtpFechaFinal.Format = DateTimePickerFormat.Short;
            dtpFechaFinal.Location = new Point(154, 156);
            dtpFechaFinal.Name = "dtpFechaFinal";
            dtpFechaFinal.Size = new Size(190, 23);
            dtpFechaFinal.TabIndex = 13;
            // 
            // btnGenerar
            // 
            btnGenerar.BackColor = Color.DarkGreen;
            btnGenerar.Font = new Font("Segoe UI", 11F);
            btnGenerar.ForeColor = Color.White;
            btnGenerar.Location = new Point(139, 199);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(116, 37);
            btnGenerar.TabIndex = 14;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // printDocument1
            // 
            // 
            // FormLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 257);
            Controls.Add(btnGenerar);
            Controls.Add(dtpFechaFinal);
            Controls.Add(dtpFechaIncial);
            Controls.Add(label4);
            Controls.Add(cmbTipo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblFondo2);
            Controls.Add(lblFondo1);
            Name = "FormLibros";
            Text = "FormLibros";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFondo2;
        private Label lblFondo1;
        private Label label1;
        private Label label2;
        private ComboBox cmbTipo;
        private Label label3;
        private DateTimePicker dtpFechaIncial;
        private Label label4;
        private DateTimePicker dtpFechaFinal;
        private Button btnGenerar;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}