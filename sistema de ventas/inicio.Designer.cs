namespace sistema_de_ventas
{
    partial class inicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.iconMenuItem1 = new FontAwesome.Sharp.IconMenuItem();
            this.hToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iconMenuItem2 = new FontAwesome.Sharp.IconMenuItem();
            this.iconMenuItem3 = new FontAwesome.Sharp.IconMenuItem();
            this.iconMenuItem4 = new FontAwesome.Sharp.IconMenuItem();
            this.iconMenuItem5 = new FontAwesome.Sharp.IconMenuItem();
            this.iconMenuItem6 = new FontAwesome.Sharp.IconMenuItem();
            this.iconMenuItem7 = new FontAwesome.Sharp.IconMenuItem();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(116, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(748, 72);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(274, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(216, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sistema De Ventas";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(25, 25);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iconMenuItem1,
            this.iconMenuItem2,
            this.iconMenuItem3,
            this.iconMenuItem4,
            this.iconMenuItem5,
            this.iconMenuItem6,
            this.iconMenuItem7});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(0, 60, 0, 20);
            this.menuStrip1.Size = new System.Drawing.Size(114, 501);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // iconMenuItem1
            // 
            this.iconMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hToolStripMenuItem});
            this.iconMenuItem1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem1.IconChar = FontAwesome.Sharp.IconChar.User;
            this.iconMenuItem1.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem1.Name = "iconMenuItem1";
            this.iconMenuItem1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem1.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem1.Text = "Usuarios";
            // 
            // hToolStripMenuItem
            // 
            this.hToolStripMenuItem.Name = "hToolStripMenuItem";
            this.hToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.hToolStripMenuItem.Text = "h";
            // 
            // iconMenuItem2
            // 
            this.iconMenuItem2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem2.IconChar = FontAwesome.Sharp.IconChar.Toolbox;
            this.iconMenuItem2.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem2.Name = "iconMenuItem2";
            this.iconMenuItem2.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem2.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem2.Text = "Ajustes";
            // 
            // iconMenuItem3
            // 
            this.iconMenuItem3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem3.IconChar = FontAwesome.Sharp.IconChar.Tags;
            this.iconMenuItem3.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem3.Name = "iconMenuItem3";
            this.iconMenuItem3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem3.ShortcutKeyDisplayString = "";
            this.iconMenuItem3.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem3.Text = "ventas";
            // 
            // iconMenuItem4
            // 
            this.iconMenuItem4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem4.IconChar = FontAwesome.Sharp.IconChar.UserAlt;
            this.iconMenuItem4.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem4.Name = "iconMenuItem4";
            this.iconMenuItem4.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem4.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem4.Text = "Clientes";
            // 
            // iconMenuItem5
            // 
            this.iconMenuItem5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem5.IconChar = FontAwesome.Sharp.IconChar.Train;
            this.iconMenuItem5.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem5.Name = "iconMenuItem5";
            this.iconMenuItem5.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem5.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem5.Text = "Proveedores";
            // 
            // iconMenuItem6
            // 
            this.iconMenuItem6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem6.IconChar = FontAwesome.Sharp.IconChar.ChartBar;
            this.iconMenuItem6.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem6.Name = "iconMenuItem6";
            this.iconMenuItem6.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.iconMenuItem6.Size = new System.Drawing.Size(113, 49);
            this.iconMenuItem6.Text = "Reportes";
            this.iconMenuItem6.Click += new System.EventHandler(this.iconMenuItem6_Click);
            // 
            // iconMenuItem7
            // 
            this.iconMenuItem7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iconMenuItem7.IconChar = FontAwesome.Sharp.IconChar.Info;
            this.iconMenuItem7.IconColor = System.Drawing.Color.WhiteSmoke;
            this.iconMenuItem7.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuItem7.Name = "iconMenuItem7";
            this.iconMenuItem7.Size = new System.Drawing.Size(113, 29);
            this.iconMenuItem7.Text = "Informacion";
            // 
            // inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(229)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(864, 501);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(880, 540);
            this.MinimumSize = new System.Drawing.Size(880, 540);
            this.Name = "inicio";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.inicio_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem2;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem3;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem4;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem5;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem6;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem7;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hToolStripMenuItem;
    }
}

