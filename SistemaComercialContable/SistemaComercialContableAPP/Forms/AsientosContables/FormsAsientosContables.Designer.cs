    namespace SistemaComercialContableAPP.Forms.AsientosContables
{
    partial class FormsAsientosContables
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
            dtpFechaAsiento = new DateTimePicker();
            dgvDetallesAsientos = new DataGridView();
            groupBox1 = new GroupBox();
            ibtnEliminar = new FontAwesome.Sharp.IconButton();
            ibtEditar = new FontAwesome.Sharp.IconButton();
            ibtnAgregar = new FontAwesome.Sharp.IconButton();
            ibtnConsultar = new FontAwesome.Sharp.IconButton();
            txtHaber = new TextBox();
            txtDebe = new TextBox();
            txtNombre = new TextBox();
            txtCodigo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox2 = new GroupBox();
            txtConcepto = new TextBox();
            lblDiferencia = new Label();
            ibnRegistrarAsiento = new FontAwesome.Sharp.IconButton();
            lblFondo2 = new Label();
            lblFondo1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesAsientos).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(226, 23);
            label1.Name = "label1";
            label1.Size = new Size(371, 33);
            label1.TabIndex = 3;
            label1.Text = "ASIENTOS CONTABLES:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(30, 73);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 4;
            label2.Text = "Fecha del Asiento:";
            // 
            // dtpFechaAsiento
            // 
            dtpFechaAsiento.Format = DateTimePickerFormat.Short;
            dtpFechaAsiento.Location = new Point(165, 72);
            dtpFechaAsiento.Name = "dtpFechaAsiento";
            dtpFechaAsiento.Size = new Size(146, 23);
            dtpFechaAsiento.TabIndex = 5;
            // 
            // dgvDetallesAsientos
            // 
            dgvDetallesAsientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetallesAsientos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesAsientos.Location = new Point(30, 211);
            dgvDetallesAsientos.Name = "dgvDetallesAsientos";
            dgvDetallesAsientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetallesAsientos.Size = new Size(745, 188);
            dgvDetallesAsientos.TabIndex = 6;
            dgvDetallesAsientos.CellClick += dgvDetallesAsientos_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightGray;
            groupBox1.Controls.Add(ibtnEliminar);
            groupBox1.Controls.Add(ibtEditar);
            groupBox1.Controls.Add(ibtnAgregar);
            groupBox1.Controls.Add(ibtnConsultar);
            groupBox1.Controls.Add(txtHaber);
            groupBox1.Controls.Add(txtDebe);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(txtCodigo);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 11F);
            groupBox1.ForeColor = Color.MidnightBlue;
            groupBox1.Location = new Point(32, 445);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(743, 148);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Manejo de Detalles";
            // 
            // ibtnEliminar
            // 
            ibtnEliminar.BackColor = Color.Firebrick;
            ibtnEliminar.ForeColor = Color.White;
            ibtnEliminar.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            ibtnEliminar.IconColor = Color.White;
            ibtnEliminar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEliminar.IconSize = 30;
            ibtnEliminar.Location = new Point(257, 95);
            ibtnEliminar.Name = "ibtnEliminar";
            ibtnEliminar.Size = new Size(116, 36);
            ibtnEliminar.TabIndex = 3;
            ibtnEliminar.Text = "Eliminar";
            ibtnEliminar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEliminar.UseVisualStyleBackColor = false;
            ibtnEliminar.Click += ibtnEliminar_Click;
            // 
            // ibtEditar
            // 
            ibtEditar.BackColor = SystemColors.Highlight;
            ibtEditar.ForeColor = Color.White;
            ibtEditar.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            ibtEditar.IconColor = Color.White;
            ibtEditar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtEditar.IconSize = 30;
            ibtEditar.Location = new Point(135, 95);
            ibtEditar.Name = "ibtEditar";
            ibtEditar.Size = new Size(116, 36);
            ibtEditar.TabIndex = 3;
            ibtEditar.Text = "Editsar";
            ibtEditar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtEditar.UseVisualStyleBackColor = false;
            ibtEditar.Click += ibtnEditar_Click;
            // 
            // ibtnAgregar
            // 
            ibtnAgregar.BackColor = Color.ForestGreen;
            ibtnAgregar.ForeColor = Color.White;
            ibtnAgregar.IconChar = FontAwesome.Sharp.IconChar.Add;
            ibtnAgregar.IconColor = Color.White;
            ibtnAgregar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnAgregar.IconSize = 30;
            ibtnAgregar.Location = new Point(13, 95);
            ibtnAgregar.Name = "ibtnAgregar";
            ibtnAgregar.Size = new Size(116, 36);
            ibtnAgregar.TabIndex = 3;
            ibtnAgregar.Text = "Agregar";
            ibtnAgregar.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnAgregar.UseVisualStyleBackColor = false;
            ibtnAgregar.Click += ibtnAgregar_Click;
            // 
            // ibtnConsultar
            // 
            ibtnConsultar.IconChar = FontAwesome.Sharp.IconChar.Search;
            ibtnConsultar.IconColor = Color.Black;
            ibtnConsultar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnConsultar.IconSize = 18;
            ibtnConsultar.Location = new Point(505, 59);
            ibtnConsultar.Name = "ibtnConsultar";
            ibtnConsultar.Size = new Size(23, 23);
            ibtnConsultar.TabIndex = 2;
            ibtnConsultar.UseVisualStyleBackColor = true;
            ibtnConsultar.Click += ibtnConsultar_Click;
            // 
            // txtHaber
            // 
            txtHaber.Location = new Point(633, 57);
            txtHaber.Name = "txtHaber";
            txtHaber.Size = new Size(92, 27);
            txtHaber.TabIndex = 1;
            // 
            // txtDebe
            // 
            txtDebe.Location = new Point(534, 57);
            txtDebe.Name = "txtDebe";
            txtDebe.Size = new Size(93, 27);
            txtDebe.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(119, 57);
            txtNombre.Name = "txtNombre";
            txtNombre.ReadOnly = true;
            txtNombre.Size = new Size(380, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(13, 57);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.ReadOnly = true;
            txtCodigo.Size = new Size(100, 27);
            txtCodigo.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(657, 35);
            label6.Name = "label6";
            label6.Size = new Size(46, 19);
            label6.TabIndex = 0;
            label6.Text = "Haber";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(557, 35);
            label5.Name = "label5";
            label5.Size = new Size(41, 19);
            label5.TabIndex = 0;
            label5.Text = "Debe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(119, 35);
            label4.Name = "label4";
            label4.Size = new Size(62, 19);
            label4.TabIndex = 0;
            label4.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(9, 35);
            label3.Name = "label3";
            label3.Size = new Size(104, 19);
            label3.TabIndex = 0;
            label3.Text = "Codigo Cuenta:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.LightGray;
            groupBox2.Controls.Add(txtConcepto);
            groupBox2.Font = new Font("Segoe UI", 11F);
            groupBox2.ForeColor = Color.MidnightBlue;
            groupBox2.Location = new Point(31, 108);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(743, 90);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Concepto de Asiento";
            // 
            // txtConcepto
            // 
            txtConcepto.Location = new Point(14, 32);
            txtConcepto.Multiline = true;
            txtConcepto.Name = "txtConcepto";
            txtConcepto.Size = new Size(723, 45);
            txtConcepto.TabIndex = 0;
            // 
            // lblDiferencia
            // 
            lblDiferencia.AutoSize = true;
            lblDiferencia.BackColor = Color.Gainsboro;
            lblDiferencia.Font = new Font("Segoe UI", 12F);
            lblDiferencia.ForeColor = Color.Red;
            lblDiferencia.Location = new Point(612, 411);
            lblDiferencia.Name = "lblDiferencia";
            lblDiferencia.Size = new Size(83, 21);
            lblDiferencia.TabIndex = 4;
            lblDiferencia.Text = "Diferencia:";
            // 
            // ibnRegistrarAsiento
            // 
            ibnRegistrarAsiento.BackColor = Color.ForestGreen;
            ibnRegistrarAsiento.Font = new Font("Segoe UI", 11F);
            ibnRegistrarAsiento.ForeColor = Color.White;
            ibnRegistrarAsiento.IconChar = FontAwesome.Sharp.IconChar.CheckCircle;
            ibnRegistrarAsiento.IconColor = Color.White;
            ibnRegistrarAsiento.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibnRegistrarAsiento.IconSize = 30;
            ibnRegistrarAsiento.Location = new Point(317, 609);
            ibnRegistrarAsiento.Name = "ibnRegistrarAsiento";
            ibnRegistrarAsiento.Size = new Size(183, 36);
            ibnRegistrarAsiento.TabIndex = 3;
            ibnRegistrarAsiento.Text = "Registrar Asiento";
            ibnRegistrarAsiento.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibnRegistrarAsiento.UseVisualStyleBackColor = false;
            ibnRegistrarAsiento.Click += ibnRegistrarAsiento_Click;
            // 
            // lblFondo2
            // 
            lblFondo2.BackColor = Color.SteelBlue;
            lblFondo2.Location = new Point(-49, -53);
            lblFondo2.Name = "lblFondo2";
            lblFondo2.Size = new Size(169, 109);
            lblFondo2.TabIndex = 8;
            // 
            // lblFondo1
            // 
            lblFondo1.BackColor = Color.DarkOrange;
            lblFondo1.Location = new Point(689, 621);
            lblFondo1.Name = "lblFondo1";
            lblFondo1.Size = new Size(179, 82);
            lblFondo1.TabIndex = 9;
            // 
            // FormsAsientosContables
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(800, 661);
            Controls.Add(lblFondo1);
            Controls.Add(lblFondo2);
            Controls.Add(lblDiferencia);
            Controls.Add(groupBox2);
            Controls.Add(ibnRegistrarAsiento);
            Controls.Add(groupBox1);
            Controls.Add(dgvDetallesAsientos);
            Controls.Add(dtpFechaAsiento);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.MidnightBlue;
            Name = "FormsAsientosContables";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormsAsientosContables";
            Load += FormsAsientosContables_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetallesAsientos).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpFechaAsiento;
        private DataGridView dgvDetallesAsientos;
        private GroupBox groupBox1;
        private Label label3;
        private Label label4;
        private GroupBox groupBox2;
        private TextBox txtConcepto;
        private FontAwesome.Sharp.IconButton ibtnConsultar;
        private TextBox txtHaber;
        private TextBox txtDebe;
        private TextBox txtNombre;
        private TextBox txtCodigo;
        private Label label6;
        private Label label5;
        private FontAwesome.Sharp.IconButton ibtnAgregar;
        private FontAwesome.Sharp.IconButton ibtnEliminar;
        private FontAwesome.Sharp.IconButton ibtEditar;
        private Label lblDiferencia;
        private FontAwesome.Sharp.IconButton ibnRegistrarAsiento;
        private DataGridViewTextBoxColumn idcuentaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn codigoCuentaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nombreCuentaDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn debeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn haberDataGridViewTextBoxColumn;
        private Label lblFondo2;
        private Label lblFondo1;
    }
}