namespace SistemaComercialContableAPP.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            panelMenu = new Panel();
            menuStrip1 = new MenuStrip();
            imiPerfil = new FontAwesome.Sharp.IconMenuItem();
            imiEmpresa = new FontAwesome.Sharp.IconMenuItem();
            imiSucursales = new FontAwesome.Sharp.IconMenuItem();
            imiUsuarios = new FontAwesome.Sharp.IconMenuItem();
            imiCajas = new FontAwesome.Sharp.IconMenuItem();
            imiTurnos = new FontAwesome.Sharp.IconMenuItem();
            imiClientes = new FontAwesome.Sharp.IconMenuItem();
            imiProveedores = new FontAwesome.Sharp.IconMenuItem();
            imiProductos = new FontAwesome.Sharp.IconMenuItem();
            catalogoGeneralToolStripMenuItem = new ToolStripMenuItem();
            catalogoPorSucursalToolStripMenuItem = new ToolStripMenuItem();
            imiFacturar = new FontAwesome.Sharp.IconMenuItem();
            imiContabilidad = new FontAwesome.Sharp.IconMenuItem();
            catalogoDeCuentasToolStripMenuItem = new ToolStripMenuItem();
            asientosContablesToolStripMenuItem = new ToolStripMenuItem();
            lToolStripMenuItem = new ToolStripMenuItem();
            estadosFinancierosToolStripMenuItem = new ToolStripMenuItem();
            balanceGeneralToolStripMenuItem = new ToolStripMenuItem();
            estadoDeResultadosToolStripMenuItem = new ToolStripMenuItem();
            imiEstadistica = new FontAwesome.Sharp.IconMenuItem();
            imiCerrarSesion = new FontAwesome.Sharp.IconMenuItem();
            panelInfo = new Panel();
            lblUsuario = new Label();
            lblHora = new Label();
            lblFecha = new Label();
            relojTimer = new System.Windows.Forms.Timer(components);
            panelParaForms = new Panel();
            panelMenu.SuspendLayout();
            menuStrip1.SuspendLayout();
            panelInfo.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.AutoScroll = true;
            panelMenu.BackColor = Color.White;
            panelMenu.Controls.Add(menuStrip1);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(150, 584);
            panelMenu.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.Items.AddRange(new ToolStripItem[] { imiPerfil, imiEmpresa, imiSucursales, imiUsuarios, imiCajas, imiTurnos, imiClientes, imiProveedores, imiProductos, imiFacturar, imiContabilidad, imiEstadistica, imiCerrarSesion });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(133, 900);
            menuStrip1.TabIndex = 0;
            // 
            // imiPerfil
            // 
            imiPerfil.IconChar = FontAwesome.Sharp.IconChar.UserCircle;
            imiPerfil.IconColor = Color.Black;
            imiPerfil.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiPerfil.IconSize = 40;
            imiPerfil.ImageScaling = ToolStripItemImageScaling.None;
            imiPerfil.Name = "imiPerfil";
            imiPerfil.Size = new Size(126, 59);
            imiPerfil.Text = "Perfil";
            imiPerfil.TextImageRelation = TextImageRelation.ImageAboveText;
            imiPerfil.Click += imiPerfil_Click;
            // 
            // imiEmpresa
            // 
            imiEmpresa.IconChar = FontAwesome.Sharp.IconChar.Building;
            imiEmpresa.IconColor = Color.Black;
            imiEmpresa.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiEmpresa.IconSize = 40;
            imiEmpresa.ImageScaling = ToolStripItemImageScaling.None;
            imiEmpresa.Name = "imiEmpresa";
            imiEmpresa.Size = new Size(126, 59);
            imiEmpresa.Text = "Empresa";
            imiEmpresa.TextImageRelation = TextImageRelation.ImageAboveText;
            imiEmpresa.Click += imiEmpresa_Click;
            // 
            // imiSucursales
            // 
            imiSucursales.IconChar = FontAwesome.Sharp.IconChar.CodeBranch;
            imiSucursales.IconColor = Color.Black;
            imiSucursales.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiSucursales.IconSize = 40;
            imiSucursales.ImageScaling = ToolStripItemImageScaling.None;
            imiSucursales.Name = "imiSucursales";
            imiSucursales.Size = new Size(126, 59);
            imiSucursales.Text = "Sucursales";
            imiSucursales.TextImageRelation = TextImageRelation.ImageAboveText;
            imiSucursales.Click += imiSucursales_Click;
            // 
            // imiUsuarios
            // 
            imiUsuarios.IconChar = FontAwesome.Sharp.IconChar.Users;
            imiUsuarios.IconColor = Color.Black;
            imiUsuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiUsuarios.IconSize = 40;
            imiUsuarios.ImageScaling = ToolStripItemImageScaling.None;
            imiUsuarios.Name = "imiUsuarios";
            imiUsuarios.Size = new Size(126, 59);
            imiUsuarios.Text = "Usuarios";
            imiUsuarios.TextImageRelation = TextImageRelation.ImageAboveText;
            imiUsuarios.Click += imiUsuarios_Click;
            // 
            // imiCajas
            // 
            imiCajas.IconChar = FontAwesome.Sharp.IconChar.CashRegister;
            imiCajas.IconColor = Color.Black;
            imiCajas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiCajas.IconSize = 40;
            imiCajas.ImageScaling = ToolStripItemImageScaling.None;
            imiCajas.Name = "imiCajas";
            imiCajas.Size = new Size(126, 59);
            imiCajas.Text = "Cajas";
            imiCajas.TextImageRelation = TextImageRelation.ImageAboveText;
            imiCajas.Click += imiCajas_Click;
            // 
            // imiTurnos
            // 
            imiTurnos.IconChar = FontAwesome.Sharp.IconChar.ClockFour;
            imiTurnos.IconColor = Color.Black;
            imiTurnos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiTurnos.IconSize = 40;
            imiTurnos.ImageScaling = ToolStripItemImageScaling.None;
            imiTurnos.Name = "imiTurnos";
            imiTurnos.Size = new Size(126, 59);
            imiTurnos.Text = "Turnos Operativos";
            imiTurnos.TextImageRelation = TextImageRelation.ImageAboveText;
            imiTurnos.Click += imiTurnos_Click;
            // 
            // imiClientes
            // 
            imiClientes.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            imiClientes.IconColor = Color.Black;
            imiClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiClientes.IconSize = 40;
            imiClientes.ImageScaling = ToolStripItemImageScaling.None;
            imiClientes.Name = "imiClientes";
            imiClientes.Size = new Size(126, 59);
            imiClientes.Text = "Clientes";
            imiClientes.TextImageRelation = TextImageRelation.ImageAboveText;
            imiClientes.Click += imiClientes_Click;
            // 
            // imiProveedores
            // 
            imiProveedores.IconChar = FontAwesome.Sharp.IconChar.TruckFast;
            imiProveedores.IconColor = Color.Black;
            imiProveedores.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiProveedores.IconSize = 40;
            imiProveedores.ImageScaling = ToolStripItemImageScaling.None;
            imiProveedores.Name = "imiProveedores";
            imiProveedores.Size = new Size(126, 59);
            imiProveedores.Text = "Proveedores";
            imiProveedores.TextImageRelation = TextImageRelation.ImageAboveText;
            imiProveedores.Click += imiProveedores_Click;
            // 
            // imiProductos
            // 
            imiProductos.DropDownItems.AddRange(new ToolStripItem[] { catalogoGeneralToolStripMenuItem, catalogoPorSucursalToolStripMenuItem });
            imiProductos.IconChar = FontAwesome.Sharp.IconChar.BoxesStacked;
            imiProductos.IconColor = Color.Black;
            imiProductos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiProductos.IconSize = 40;
            imiProductos.ImageScaling = ToolStripItemImageScaling.None;
            imiProductos.Name = "imiProductos";
            imiProductos.Size = new Size(126, 59);
            imiProductos.Text = "Categorias y Productos";
            imiProductos.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // catalogoGeneralToolStripMenuItem
            // 
            catalogoGeneralToolStripMenuItem.Name = "catalogoGeneralToolStripMenuItem";
            catalogoGeneralToolStripMenuItem.Size = new Size(190, 22);
            catalogoGeneralToolStripMenuItem.Text = "Catalogo General";
            catalogoGeneralToolStripMenuItem.Click += catalogoGeneralToolStripMenuItem_Click;
            // 
            // catalogoPorSucursalToolStripMenuItem
            // 
            catalogoPorSucursalToolStripMenuItem.Name = "catalogoPorSucursalToolStripMenuItem";
            catalogoPorSucursalToolStripMenuItem.Size = new Size(190, 22);
            catalogoPorSucursalToolStripMenuItem.Text = "Catalogo por Sucursal";
            catalogoPorSucursalToolStripMenuItem.Click += catalogoPorSucursalToolStripMenuItem_Click;
            // 
            // imiFacturar
            // 
            imiFacturar.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            imiFacturar.IconColor = Color.Black;
            imiFacturar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiFacturar.IconSize = 40;
            imiFacturar.ImageScaling = ToolStripItemImageScaling.None;
            imiFacturar.Name = "imiFacturar";
            imiFacturar.Size = new Size(126, 59);
            imiFacturar.Text = "Facturar";
            imiFacturar.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // imiContabilidad
            // 
            imiContabilidad.DropDownItems.AddRange(new ToolStripItem[] { catalogoDeCuentasToolStripMenuItem, asientosContablesToolStripMenuItem, lToolStripMenuItem, estadosFinancierosToolStripMenuItem });
            imiContabilidad.IconChar = FontAwesome.Sharp.IconChar.Calculator;
            imiContabilidad.IconColor = Color.Black;
            imiContabilidad.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiContabilidad.IconSize = 40;
            imiContabilidad.ImageScaling = ToolStripItemImageScaling.None;
            imiContabilidad.Name = "imiContabilidad";
            imiContabilidad.Size = new Size(126, 59);
            imiContabilidad.Text = "Contabilidad";
            imiContabilidad.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // catalogoDeCuentasToolStripMenuItem
            // 
            catalogoDeCuentasToolStripMenuItem.Name = "catalogoDeCuentasToolStripMenuItem";
            catalogoDeCuentasToolStripMenuItem.Size = new Size(184, 22);
            catalogoDeCuentasToolStripMenuItem.Text = "Catalogo de Cuentas";
            catalogoDeCuentasToolStripMenuItem.Click += catalogoDeCuentasToolStripMenuItem_Click;
            // 
            // asientosContablesToolStripMenuItem
            // 
            asientosContablesToolStripMenuItem.Name = "asientosContablesToolStripMenuItem";
            asientosContablesToolStripMenuItem.Size = new Size(184, 22);
            asientosContablesToolStripMenuItem.Text = "Asientos Contables";
            asientosContablesToolStripMenuItem.Click += asientosContablesToolStripMenuItem_Click;
            // 
            // lToolStripMenuItem
            // 
            lToolStripMenuItem.Name = "lToolStripMenuItem";
            lToolStripMenuItem.Size = new Size(184, 22);
            lToolStripMenuItem.Text = "Libros Contables";
            lToolStripMenuItem.Click += lToolStripMenuItem_Click;
            // 
            // estadosFinancierosToolStripMenuItem
            // 
            estadosFinancierosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { balanceGeneralToolStripMenuItem, estadoDeResultadosToolStripMenuItem });
            estadosFinancierosToolStripMenuItem.Name = "estadosFinancierosToolStripMenuItem";
            estadosFinancierosToolStripMenuItem.Size = new Size(184, 22);
            estadosFinancierosToolStripMenuItem.Text = "Estados Financieros";
            // 
            // balanceGeneralToolStripMenuItem
            // 
            balanceGeneralToolStripMenuItem.Name = "balanceGeneralToolStripMenuItem";
            balanceGeneralToolStripMenuItem.Size = new Size(185, 22);
            balanceGeneralToolStripMenuItem.Text = "Balance General";
            // 
            // estadoDeResultadosToolStripMenuItem
            // 
            estadoDeResultadosToolStripMenuItem.Name = "estadoDeResultadosToolStripMenuItem";
            estadoDeResultadosToolStripMenuItem.Size = new Size(185, 22);
            estadoDeResultadosToolStripMenuItem.Text = "Estado de Resultados";
            // 
            // imiEstadistica
            // 
            imiEstadistica.IconChar = FontAwesome.Sharp.IconChar.BarChart;
            imiEstadistica.IconColor = Color.Black;
            imiEstadistica.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiEstadistica.IconSize = 40;
            imiEstadistica.ImageScaling = ToolStripItemImageScaling.None;
            imiEstadistica.Name = "imiEstadistica";
            imiEstadistica.Size = new Size(126, 59);
            imiEstadistica.Text = "Estadistica";
            imiEstadistica.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // imiCerrarSesion
            // 
            imiCerrarSesion.BackColor = Color.Red;
            imiCerrarSesion.ForeColor = Color.White;
            imiCerrarSesion.IconChar = FontAwesome.Sharp.IconChar.SignOutAlt;
            imiCerrarSesion.IconColor = Color.White;
            imiCerrarSesion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            imiCerrarSesion.IconSize = 40;
            imiCerrarSesion.ImageScaling = ToolStripItemImageScaling.None;
            imiCerrarSesion.Name = "imiCerrarSesion";
            imiCerrarSesion.Size = new Size(126, 59);
            imiCerrarSesion.Text = "Salir";
            imiCerrarSesion.TextImageRelation = TextImageRelation.ImageAboveText;
            imiCerrarSesion.Click += imiCerrarSesion_Click;
            // 
            // panelInfo
            // 
            panelInfo.BackColor = Color.LightGray;
            panelInfo.Controls.Add(lblUsuario);
            panelInfo.Controls.Add(lblHora);
            panelInfo.Controls.Add(lblFecha);
            panelInfo.Dock = DockStyle.Top;
            panelInfo.Location = new Point(150, 0);
            panelInfo.Name = "panelInfo";
            panelInfo.Size = new Size(672, 53);
            panelInfo.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(413, 29);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(123, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario operario:";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHora.Location = new Point(18, 29);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(45, 20);
            lblHora.TabIndex = 0;
            lblHora.Text = "Hora:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(16, 5);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // relojTimer
            // 
            relojTimer.Tick += relojTimer_Tick;
            // 
            // panelParaForms
            // 
            panelParaForms.AutoScroll = true;
            panelParaForms.Dock = DockStyle.Fill;
            panelParaForms.Location = new Point(150, 53);
            panelParaForms.Name = "panelParaForms";
            panelParaForms.Size = new Size(672, 531);
            panelParaForms.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(822, 584);
            Controls.Add(panelParaForms);
            Controls.Add(panelInfo);
            Controls.Add(panelMenu);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panelMenu.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private MenuStrip menuStrip1;

        private FontAwesome.Sharp.IconMenuItem imiPerfil;
        private FontAwesome.Sharp.IconMenuItem imiEmpresa;
        private FontAwesome.Sharp.IconMenuItem imiSucursales;
        private FontAwesome.Sharp.IconMenuItem imiUsuarios;
        private FontAwesome.Sharp.IconMenuItem imiClientes;
        private FontAwesome.Sharp.IconMenuItem imiProveedores;
        private FontAwesome.Sharp.IconMenuItem imiProductos;
        private FontAwesome.Sharp.IconMenuItem imiFacturar;
        private FontAwesome.Sharp.IconMenuItem imiContabilidad;
        private FontAwesome.Sharp.IconMenuItem imiEstadistica;
        private FontAwesome.Sharp.IconMenuItem imiCerrarSesion;
        private FontAwesome.Sharp.IconMenuItem imiTurnos;
        private Panel panelInfo;
        private Label lblUsuario;
        private Label lblHora;
        private Label lblFecha;
        private System.Windows.Forms.Timer relojTimer;
        private Panel panelParaForms;
        private ToolStripMenuItem catalogoDeCuentasToolStripMenuItem;
        private ToolStripMenuItem lToolStripMenuItem;
        private ToolStripMenuItem estadosFinancierosToolStripMenuItem;
        private ToolStripMenuItem balanceGeneralToolStripMenuItem;
        private ToolStripMenuItem estadoDeResultadosToolStripMenuItem;
        private ToolStripMenuItem catalogoGeneralToolStripMenuItem;
        private ToolStripMenuItem catalogoPorSucursalToolStripMenuItem;
        private FontAwesome.Sharp.IconMenuItem imiCajas;
        private ToolStripMenuItem asientosContablesToolStripMenuItem;
    }
}