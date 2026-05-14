namespace SistemaComercialContableAPP.Forms.Inventario
{
    partial class FormProductosyCategoriasGenerales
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
            panelContenedor = new Panel();
            panelLateral = new Panel();
            groupBoxCategorias = new GroupBox();
            txtNombreCategoria = new TextBox();
            txtDescripcionCategoria = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ibtnAgregarCategoria = new FontAwesome.Sharp.IconButton();
            ibtnEditarCategoria = new FontAwesome.Sharp.IconButton();
            ibtnEliminarCategoria = new FontAwesome.Sharp.IconButton();
            groupBoxProductos = new GroupBox();
            pictureBox1 = new PictureBox();
            btnCargarImagen = new Button();
            txtCodigoProducto = new TextBox();
            txtNombreProducto = new TextBox();
            txtPrecio = new TextBox();
            cmbCategoria = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ibtnAgregarProducto = new FontAwesome.Sharp.IconButton();
            ibtnEditarProducto = new FontAwesome.Sharp.IconButton();
            ibtnEliminarProducto = new FontAwesome.Sharp.IconButton();
            lblCategorias = new Label();
            dgvCategorias = new DataGridView();
            lblProductos = new Label();
            dgvProductos = new DataGridView();
            panelSuperior = new Panel();
            lblTitulo = new Label();
            openFileDialog1 = new OpenFileDialog();
            label7 = new Label();
            txtCosto = new TextBox();
            panelContenedor.SuspendLayout();
            panelLateral.SuspendLayout();
            groupBoxCategorias.SuspendLayout();
            groupBoxProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            panelSuperior.SuspendLayout();
            SuspendLayout();
            // 
            // panelContenedor
            // 
            panelContenedor.AutoScroll = true;
            panelContenedor.AutoScrollMinSize = new Size(0, 950);
            panelContenedor.BackColor = Color.DimGray;
            panelContenedor.Controls.Add(panelLateral);
            panelContenedor.Controls.Add(lblCategorias);
            panelContenedor.Controls.Add(dgvCategorias);
            panelContenedor.Controls.Add(lblProductos);
            panelContenedor.Controls.Add(dgvProductos);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 60);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1200, 689);
            panelContenedor.TabIndex = 0;
            // 
            // panelLateral
            // 
            panelLateral.AutoScroll = true;
            panelLateral.BackColor = Color.LightGray;
            panelLateral.Controls.Add(groupBoxCategorias);
            panelLateral.Controls.Add(groupBoxProductos);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(380, 950);
            panelLateral.TabIndex = 0;
            // 
            // groupBoxCategorias
            // 
            groupBoxCategorias.BackColor = Color.Gainsboro;
            groupBoxCategorias.Controls.Add(txtNombreCategoria);
            groupBoxCategorias.Controls.Add(txtDescripcionCategoria);
            groupBoxCategorias.Controls.Add(label1);
            groupBoxCategorias.Controls.Add(label2);
            groupBoxCategorias.Controls.Add(ibtnAgregarCategoria);
            groupBoxCategorias.Controls.Add(ibtnEditarCategoria);
            groupBoxCategorias.Controls.Add(ibtnEliminarCategoria);
            groupBoxCategorias.Location = new Point(12, 12);
            groupBoxCategorias.Name = "groupBoxCategorias";
            groupBoxCategorias.Size = new Size(355, 220);
            groupBoxCategorias.TabIndex = 0;
            groupBoxCategorias.TabStop = false;
            groupBoxCategorias.Text = "Gestión de Categorías";
            // 
            // txtNombreCategoria
            // 
            txtNombreCategoria.Location = new Point(15, 55);
            txtNombreCategoria.Name = "txtNombreCategoria";
            txtNombreCategoria.Size = new Size(320, 23);
            txtNombreCategoria.TabIndex = 0;
            // 
            // txtDescripcionCategoria
            // 
            txtDescripcionCategoria.Location = new Point(15, 112);
            txtDescripcionCategoria.Multiline = true;
            txtDescripcionCategoria.Name = "txtDescripcionCategoria";
            txtDescripcionCategoria.Size = new Size(320, 45);
            txtDescripcionCategoria.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 35);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 2;
            label1.Text = "Nombre Categoría:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 92);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 3;
            label2.Text = "Descripción:";
            // 
            // ibtnAgregarCategoria
            // 
            ibtnAgregarCategoria.BackColor = Color.ForestGreen;
            ibtnAgregarCategoria.FlatStyle = FlatStyle.Flat;
            ibtnAgregarCategoria.ForeColor = Color.White;
            ibtnAgregarCategoria.IconChar = FontAwesome.Sharp.IconChar.Add;
            ibtnAgregarCategoria.IconColor = Color.White;
            ibtnAgregarCategoria.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnAgregarCategoria.IconSize = 22;
            ibtnAgregarCategoria.Location = new Point(15, 172);
            ibtnAgregarCategoria.Name = "ibtnAgregarCategoria";
            ibtnAgregarCategoria.Size = new Size(100, 35);
            ibtnAgregarCategoria.TabIndex = 4;
            ibtnAgregarCategoria.Text = "Agregar";
            ibtnAgregarCategoria.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnAgregarCategoria.UseVisualStyleBackColor = false;
            ibtnAgregarCategoria.Click += ibtnAgregarCategoria_Click;
            // 
            // ibtnEditarCategoria
            // 
            ibtnEditarCategoria.BackColor = Color.RoyalBlue;
            ibtnEditarCategoria.FlatStyle = FlatStyle.Flat;
            ibtnEditarCategoria.ForeColor = Color.White;
            ibtnEditarCategoria.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            ibtnEditarCategoria.IconColor = Color.White;
            ibtnEditarCategoria.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEditarCategoria.IconSize = 22;
            ibtnEditarCategoria.Location = new Point(125, 172);
            ibtnEditarCategoria.Name = "ibtnEditarCategoria";
            ibtnEditarCategoria.Size = new Size(100, 35);
            ibtnEditarCategoria.TabIndex = 5;
            ibtnEditarCategoria.Text = "Editar";
            ibtnEditarCategoria.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEditarCategoria.UseVisualStyleBackColor = false;
            ibtnEditarCategoria.Click += ibtnEditarCategoria_Click;
            // 
            // ibtnEliminarCategoria
            // 
            ibtnEliminarCategoria.BackColor = Color.Firebrick;
            ibtnEliminarCategoria.FlatStyle = FlatStyle.Flat;
            ibtnEliminarCategoria.ForeColor = Color.White;
            ibtnEliminarCategoria.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            ibtnEliminarCategoria.IconColor = Color.White;
            ibtnEliminarCategoria.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEliminarCategoria.IconSize = 22;
            ibtnEliminarCategoria.Location = new Point(235, 172);
            ibtnEliminarCategoria.Name = "ibtnEliminarCategoria";
            ibtnEliminarCategoria.Size = new Size(100, 35);
            ibtnEliminarCategoria.TabIndex = 6;
            ibtnEliminarCategoria.Text = "Eliminar";
            ibtnEliminarCategoria.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEliminarCategoria.UseVisualStyleBackColor = false;
            ibtnEliminarCategoria.Click += ibtnEliminarCategoria_Click;
            // 
            // groupBoxProductos
            // 
            groupBoxProductos.BackColor = Color.Gainsboro;
            groupBoxProductos.Controls.Add(pictureBox1);
            groupBoxProductos.Controls.Add(btnCargarImagen);
            groupBoxProductos.Controls.Add(txtCodigoProducto);
            groupBoxProductos.Controls.Add(txtNombreProducto);
            groupBoxProductos.Controls.Add(txtCosto);
            groupBoxProductos.Controls.Add(txtPrecio);
            groupBoxProductos.Controls.Add(cmbCategoria);
            groupBoxProductos.Controls.Add(label3);
            groupBoxProductos.Controls.Add(label4);
            groupBoxProductos.Controls.Add(label7);
            groupBoxProductos.Controls.Add(label5);
            groupBoxProductos.Controls.Add(label6);
            groupBoxProductos.Controls.Add(ibtnAgregarProducto);
            groupBoxProductos.Controls.Add(ibtnEditarProducto);
            groupBoxProductos.Controls.Add(ibtnEliminarProducto);
            groupBoxProductos.Location = new Point(12, 248);
            groupBoxProductos.Name = "groupBoxProductos";
            groupBoxProductos.Size = new Size(355, 520);
            groupBoxProductos.TabIndex = 1;
            groupBoxProductos.TabStop = false;
            groupBoxProductos.Text = "Gestión de Productos";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(114, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(112, 107);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnCargarImagen
            // 
            btnCargarImagen.Location = new Point(101, 135);
            btnCargarImagen.Name = "btnCargarImagen";
            btnCargarImagen.Size = new Size(137, 27);
            btnCargarImagen.TabIndex = 1;
            btnCargarImagen.Text = "Cargar Imagen";
            btnCargarImagen.Click += btnCargarImagen_Click;
            // 
            // txtCodigoProducto
            // 
            txtCodigoProducto.Location = new Point(15, 200);
            txtCodigoProducto.Name = "txtCodigoProducto";
            txtCodigoProducto.Size = new Size(320, 23);
            txtCodigoProducto.TabIndex = 2;
            // 
            // txtNombreProducto
            // 
            txtNombreProducto.Location = new Point(15, 260);
            txtNombreProducto.Name = "txtNombreProducto";
            txtNombreProducto.Size = new Size(320, 23);
            txtNombreProducto.TabIndex = 3;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(15, 422);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(320, 23);
            txtPrecio.TabIndex = 4;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Location = new Point(15, 320);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(320, 23);
            cmbCategoria.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 180);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 6;
            label3.Text = "Código:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 240);
            label4.Name = "label4";
            label4.Size = new Size(106, 15);
            label4.TabIndex = 7;
            label4.Text = "Nombre Producto:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 300);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 8;
            label5.Text = "Categoría:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 402);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 9;
            label6.Text = "Precio:";
            // 
            // ibtnAgregarProducto
            // 
            ibtnAgregarProducto.BackColor = Color.ForestGreen;
            ibtnAgregarProducto.FlatStyle = FlatStyle.Flat;
            ibtnAgregarProducto.ForeColor = Color.White;
            ibtnAgregarProducto.IconChar = FontAwesome.Sharp.IconChar.Add;
            ibtnAgregarProducto.IconColor = Color.White;
            ibtnAgregarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnAgregarProducto.IconSize = 22;
            ibtnAgregarProducto.Location = new Point(15, 482);
            ibtnAgregarProducto.Name = "ibtnAgregarProducto";
            ibtnAgregarProducto.Size = new Size(100, 35);
            ibtnAgregarProducto.TabIndex = 10;
            ibtnAgregarProducto.Text = "Agregar";
            ibtnAgregarProducto.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnAgregarProducto.UseVisualStyleBackColor = false;
            ibtnAgregarProducto.Click += ibtnAgregarProducto_Click;
            // 
            // ibtnEditarProducto
            // 
            ibtnEditarProducto.BackColor = Color.RoyalBlue;
            ibtnEditarProducto.FlatStyle = FlatStyle.Flat;
            ibtnEditarProducto.ForeColor = Color.White;
            ibtnEditarProducto.IconChar = FontAwesome.Sharp.IconChar.Pencil;
            ibtnEditarProducto.IconColor = Color.White;
            ibtnEditarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEditarProducto.IconSize = 22;
            ibtnEditarProducto.Location = new Point(125, 482);
            ibtnEditarProducto.Name = "ibtnEditarProducto";
            ibtnEditarProducto.Size = new Size(100, 35);
            ibtnEditarProducto.TabIndex = 11;
            ibtnEditarProducto.Text = "Editar";
            ibtnEditarProducto.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEditarProducto.UseVisualStyleBackColor = false;
            ibtnEditarProducto.Click += ibtnEditarProducto_Click;
            // 
            // ibtnEliminarProducto
            // 
            ibtnEliminarProducto.BackColor = Color.Firebrick;
            ibtnEliminarProducto.FlatStyle = FlatStyle.Flat;
            ibtnEliminarProducto.ForeColor = Color.White;
            ibtnEliminarProducto.IconChar = FontAwesome.Sharp.IconChar.XmarkCircle;
            ibtnEliminarProducto.IconColor = Color.White;
            ibtnEliminarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            ibtnEliminarProducto.IconSize = 22;
            ibtnEliminarProducto.Location = new Point(235, 482);
            ibtnEliminarProducto.Name = "ibtnEliminarProducto";
            ibtnEliminarProducto.Size = new Size(100, 35);
            ibtnEliminarProducto.TabIndex = 12;
            ibtnEliminarProducto.Text = "Eliminar";
            ibtnEliminarProducto.TextImageRelation = TextImageRelation.ImageBeforeText;
            ibtnEliminarProducto.UseVisualStyleBackColor = false;
            ibtnEliminarProducto.Click += ibtnEliminarProducto_Click;
            // 
            // lblCategorias
            // 
            lblCategorias.AutoSize = true;
            lblCategorias.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCategorias.ForeColor = Color.White;
            lblCategorias.Location = new Point(400, 47);
            lblCategorias.Name = "lblCategorias";
            lblCategorias.Size = new Size(216, 21);
            lblCategorias.TabIndex = 1;
            lblCategorias.Text = "CATEGORÍAS REGISTRADAS";
            // 
            // dgvCategorias
            // 
            dgvCategorias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorias.Location = new Point(400, 87);
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(757, 207);
            dgvCategorias.TabIndex = 2;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            // 
            // lblProductos
            // 
            lblProductos.AutoSize = true;
            lblProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductos.ForeColor = Color.White;
            lblProductos.Location = new Point(400, 320);
            lblProductos.Name = "lblProductos";
            lblProductos.Size = new Size(216, 21);
            lblProductos.TabIndex = 3;
            lblProductos.Text = "PRODUCTOS REGISTRADOS";
            // 
            // dgvProductos
            // 
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(400, 350);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(757, 327);
            dgvProductos.TabIndex = 4;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // panelSuperior
            // 
            panelSuperior.BackColor = Color.SteelBlue;
            panelSuperior.Controls.Add(lblTitulo);
            panelSuperior.Dock = DockStyle.Top;
            panelSuperior.Location = new Point(0, 0);
            panelSuperior.Name = "panelSuperior";
            panelSuperior.Size = new Size(1200, 60);
            panelSuperior.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("MS Reference Sans Serif", 15F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1200, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "GESTIÓN DE PRODUCTOS Y CATEGORÍAS";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 348);
            label7.Name = "label7";
            label7.Size = new Size(96, 15);
            label7.TabIndex = 9;
            label7.Text = "Costo Promedio:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(15, 368);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(320, 23);
            txtCosto.TabIndex = 4;
            // 
            // FormProductosyCategoriasGenerales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1200, 749);
            Controls.Add(panelContenedor);
            Controls.Add(panelSuperior);
            Name = "FormProductosyCategoriasGenerales";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormProductosyCategoriasGenerales";
            Load += FormProductosyCategoriasGenerales_Load;
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panelLateral.ResumeLayout(false);
            groupBoxCategorias.ResumeLayout(false);
            groupBoxCategorias.PerformLayout();
            groupBoxProductos.ResumeLayout(false);
            groupBoxProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            panelSuperior.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContenedor;

        private Panel panelSuperior;
        private Panel panelLateral;

        private Label lblTitulo;

        private GroupBox groupBoxCategorias;
        private GroupBox groupBoxProductos;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;

        private Label lblCategorias;
        private Label lblProductos;

        private TextBox txtNombreCategoria;
        private TextBox txtDescripcionCategoria;

        private TextBox txtCodigoProducto;
        private TextBox txtNombreProducto;
        private TextBox txtPrecio;

        private ComboBox cmbCategoria;

        private DataGridView dgvCategorias;
        private DataGridView dgvProductos;

        private FontAwesome.Sharp.IconButton ibtnAgregarCategoria;
        private FontAwesome.Sharp.IconButton ibtnEditarCategoria;
        private FontAwesome.Sharp.IconButton ibtnEliminarCategoria;

        private FontAwesome.Sharp.IconButton ibtnAgregarProducto;
        private FontAwesome.Sharp.IconButton ibtnEditarProducto;
        private FontAwesome.Sharp.IconButton ibtnEliminarProducto;

        private PictureBox pictureBox1;
        private Button btnCargarImagen;
        private OpenFileDialog openFileDialog1;
        private TextBox txtCosto;
        private Label label7;
    }
}