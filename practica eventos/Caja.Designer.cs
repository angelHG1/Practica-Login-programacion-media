namespace practica_eventos
{
    partial class CajaForm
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            registroToolStripMenuItem = new ToolStripMenuItem();
            ingresosToolStripMenuItem = new ToolStripMenuItem();
            salidasToolStripMenuItem = new ToolStripMenuItem();
            balanceToolStripMenuItem = new ToolStripMenuItem();
            facturaciónToolStripMenuItem = new ToolStripMenuItem();
            registroDeEmpleadosToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            registroDeUsuariosToolStripMenuItem = new ToolStripMenuItem();
            ventasToolStripMenuItem = new ToolStripMenuItem();
            registrarVentaToolStripMenuItem = new ToolStripMenuItem();
            productosToolStripMenuItem = new ToolStripMenuItem();
            agregarProductosToolStripMenuItem = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            label4 = new Label();
            label5 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Teal;
            label3.Location = new Point(-4, 67);
            label3.Name = "label3";
            label3.Size = new Size(222, 10);
            label3.TabIndex = 7;
            label3.Text = "                               ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(424, 37);
            label2.Name = "label2";
            label2.Size = new Size(189, 60);
            label2.TabIndex = 6;
            label2.Text = "Clientes";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Teal;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Honeydew;
            label1.Location = new Point(41, 19);
            label1.Name = "label1";
            label1.Size = new Size(149, 43);
            label1.TabIndex = 5;
            label1.Text = "RKA INC.";
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.BackColor = Color.Teal;
            menuStrip1.BackgroundImageLayout = ImageLayout.Stretch;
            menuStrip1.Dock = DockStyle.Left;
            menuStrip1.Font = new Font("Segoe Fluent Icons", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.ImeMode = ImeMode.NoControl;
            menuStrip1.Items.AddRange(new ToolStripItem[] { registroToolStripMenuItem, facturaciónToolStripMenuItem, usuariosToolStripMenuItem, ventasToolStripMenuItem, productosToolStripMenuItem, ayudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(217, 450);
            menuStrip1.Stretch = false;
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // registroToolStripMenuItem
            // 
            registroToolStripMenuItem.AutoSize = false;
            registroToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ingresosToolStripMenuItem, salidasToolStripMenuItem, balanceToolStripMenuItem });
            registroToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            registroToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            registroToolStripMenuItem.Margin = new Padding(0, 80, 0, 2);
            registroToolStripMenuItem.Name = "registroToolStripMenuItem";
            registroToolStripMenuItem.Padding = new Padding(5);
            registroToolStripMenuItem.Size = new Size(180, 50);
            registroToolStripMenuItem.Text = "Caja";
            registroToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // ingresosToolStripMenuItem
            // 
            ingresosToolStripMenuItem.Name = "ingresosToolStripMenuItem";
            ingresosToolStripMenuItem.Size = new Size(351, 38);
            ingresosToolStripMenuItem.Text = "Registrar ingresos";
            // 
            // salidasToolStripMenuItem
            // 
            salidasToolStripMenuItem.Name = "salidasToolStripMenuItem";
            salidasToolStripMenuItem.Size = new Size(351, 38);
            salidasToolStripMenuItem.Text = "Registrar egresos";
            // 
            // balanceToolStripMenuItem
            // 
            balanceToolStripMenuItem.Name = "balanceToolStripMenuItem";
            balanceToolStripMenuItem.Size = new Size(351, 38);
            balanceToolStripMenuItem.Text = "Balance";
            // 
            // facturaciónToolStripMenuItem
            // 
            facturaciónToolStripMenuItem.AutoSize = false;
            facturaciónToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroDeEmpleadosToolStripMenuItem });
            facturaciónToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            facturaciónToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            facturaciónToolStripMenuItem.Margin = new Padding(0, 0, 0, 2);
            facturaciónToolStripMenuItem.Name = "facturaciónToolStripMenuItem";
            facturaciónToolStripMenuItem.Padding = new Padding(5);
            facturaciónToolStripMenuItem.Size = new Size(180, 50);
            facturaciónToolStripMenuItem.Text = "Empleados";
            facturaciónToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // registroDeEmpleadosToolStripMenuItem
            // 
            registroDeEmpleadosToolStripMenuItem.Name = "registroDeEmpleadosToolStripMenuItem";
            registroDeEmpleadosToolStripMenuItem.Size = new Size(414, 38);
            registroDeEmpleadosToolStripMenuItem.Text = "Registro de empleados";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.AutoSize = false;
            usuariosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroDeUsuariosToolStripMenuItem });
            usuariosToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            usuariosToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            usuariosToolStripMenuItem.Margin = new Padding(0, 0, 0, 2);
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Padding = new Padding(5);
            usuariosToolStripMenuItem.Size = new Size(180, 50);
            usuariosToolStripMenuItem.Text = "Usuarios";
            usuariosToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // registroDeUsuariosToolStripMenuItem
            // 
            registroDeUsuariosToolStripMenuItem.Name = "registroDeUsuariosToolStripMenuItem";
            registroDeUsuariosToolStripMenuItem.Size = new Size(382, 38);
            registroDeUsuariosToolStripMenuItem.Text = "Registro de usuarios";
            // 
            // ventasToolStripMenuItem
            // 
            ventasToolStripMenuItem.AutoSize = false;
            ventasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registrarVentaToolStripMenuItem });
            ventasToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            ventasToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            ventasToolStripMenuItem.Margin = new Padding(0, 0, 0, 2);
            ventasToolStripMenuItem.Name = "ventasToolStripMenuItem";
            ventasToolStripMenuItem.Padding = new Padding(5);
            ventasToolStripMenuItem.Size = new Size(180, 50);
            ventasToolStripMenuItem.Text = "Ventas";
            ventasToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // registrarVentaToolStripMenuItem
            // 
            registrarVentaToolStripMenuItem.Name = "registrarVentaToolStripMenuItem";
            registrarVentaToolStripMenuItem.Size = new Size(308, 38);
            registrarVentaToolStripMenuItem.Text = "Registrar venta";
            // 
            // productosToolStripMenuItem
            // 
            productosToolStripMenuItem.AutoSize = false;
            productosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { agregarProductosToolStripMenuItem });
            productosToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            productosToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            productosToolStripMenuItem.Margin = new Padding(0, 0, 0, 2);
            productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            productosToolStripMenuItem.Padding = new Padding(5);
            productosToolStripMenuItem.Size = new Size(180, 50);
            productosToolStripMenuItem.Text = "Productos";
            productosToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // agregarProductosToolStripMenuItem
            // 
            agregarProductosToolStripMenuItem.Name = "agregarProductosToolStripMenuItem";
            agregarProductosToolStripMenuItem.Size = new Size(355, 38);
            agregarProductosToolStripMenuItem.Text = "Agregar productos";
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.AutoSize = false;
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            ayudaToolStripMenuItem.Font = new Font("Arial", 16.2F, FontStyle.Bold);
            ayudaToolStripMenuItem.ForeColor = Color.WhiteSmoke;
            ayudaToolStripMenuItem.Margin = new Padding(0, 50, 0, 2);
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Padding = new Padding(5);
            ayudaToolStripMenuItem.Size = new Size(180, 50);
            ayudaToolStripMenuItem.Text = "&Ayuda";
            ayudaToolStripMenuItem.TextAlign = ContentAlignment.TopLeft;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(166, 38);
            salirToolStripMenuItem.Text = "Salir";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(283, 115);
            label4.Name = "label4";
            label4.Size = new Size(189, 60);
            label4.TabIndex = 8;
            label4.Text = "Clientes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(515, 115);
            label5.Name = "label5";
            label5.Size = new Size(189, 60);
            label5.TabIndex = 9;
            label5.Text = "Clientes";
            // 
            // CajaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Name = "CajaForm";
            Text = "Caja";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Label label2;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem registroToolStripMenuItem;
        private ToolStripMenuItem ingresosToolStripMenuItem;
        private ToolStripMenuItem salidasToolStripMenuItem;
        private ToolStripMenuItem balanceToolStripMenuItem;
        private ToolStripMenuItem facturaciónToolStripMenuItem;
        private ToolStripMenuItem registroDeEmpleadosToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem registroDeUsuariosToolStripMenuItem;
        private ToolStripMenuItem ventasToolStripMenuItem;
        private ToolStripMenuItem registrarVentaToolStripMenuItem;
        private ToolStripMenuItem productosToolStripMenuItem;
        private ToolStripMenuItem agregarProductosToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private Label label4;
        private Label label5;
    }
}