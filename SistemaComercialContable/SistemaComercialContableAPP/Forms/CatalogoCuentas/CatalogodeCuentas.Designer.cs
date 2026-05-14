namespace SistemaComercialContableAPP.Forms.CatalogoCuentas
{
    partial class FormCatalogodeCuentas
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            treeView1 = new TreeView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            agregarNuevaCuentaToolStripMenuItem = new ToolStripMenuItem();
            actualizarCuentaToolStripMenuItem = new ToolStripMenuItem();
            lblFondo2 = new Label();
            lblFondo1 = new Label();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(205, 19);
            label1.Name = "label1";
            label1.Size = new Size(390, 33);
            label1.TabIndex = 2;
            label1.Text = "CATALOGO DE CUENTAS";
            // 
            // treeView1
            // 
            treeView1.Location = new Point(48, 68);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(721, 371);
            treeView1.TabIndex = 3;
            treeView1.NodeMouseClick += treeView1_NodeMouseClick;
            treeView1.NodeMouseDoubleClick += treeView1_NodeMouseDoubleClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { agregarNuevaCuentaToolStripMenuItem, actualizarCuentaToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(191, 48);
            // 
            // agregarNuevaCuentaToolStripMenuItem
            // 
            agregarNuevaCuentaToolStripMenuItem.Name = "agregarNuevaCuentaToolStripMenuItem";
            agregarNuevaCuentaToolStripMenuItem.Size = new Size(190, 22);
            agregarNuevaCuentaToolStripMenuItem.Text = "Agregar nueva cuenta";
            agregarNuevaCuentaToolStripMenuItem.Click += agregarNuevaCuentaToolStripMenuItem_Click;
            // 
            // actualizarCuentaToolStripMenuItem
            // 
            actualizarCuentaToolStripMenuItem.Name = "actualizarCuentaToolStripMenuItem";
            actualizarCuentaToolStripMenuItem.Size = new Size(190, 22);
            actualizarCuentaToolStripMenuItem.Text = "Actualizar Cuenta";
            actualizarCuentaToolStripMenuItem.Click += actualizarCuentaToolStripMenuItem_Click;
            // 
            // lblFondo2
            // 
            lblFondo2.BackColor = Color.SteelBlue;
            lblFondo2.Location = new Point(-39, -41);
            lblFondo2.Name = "lblFondo2";
            lblFondo2.Size = new Size(167, 93);
            lblFondo2.TabIndex = 4;
            // 
            // lblFondo1
            // 
            lblFondo1.BackColor = Color.DarkOrange;
            lblFondo1.Location = new Point(674, 452);
            lblFondo1.Name = "lblFondo1";
            lblFondo1.Size = new Size(191, 86);
            lblFondo1.TabIndex = 5;
            // 
            // CatalogodeCuentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(800, 489);
            Controls.Add(lblFondo2);
            Controls.Add(lblFondo1);
            Controls.Add(treeView1);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CatalogodeCuentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CatalogodeCuentas";
            Load += CatalogodeCuentas_Load;
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TreeView treeView1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem agregarNuevaCuentaToolStripMenuItem;
        private ToolStripMenuItem actualizarCuentaToolStripMenuItem;
        private Label lblFondo2;
        private Label lblFondo1;
    }

}