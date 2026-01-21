namespace capaPresentacion
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mantenimientosToolStripMenuItem = new ToolStripMenuItem();
            tipoClubsToolStripMenuItem = new ToolStripMenuItem();
            tipoDeSocioToolStripMenuItem = new ToolStripMenuItem();
            nivelDeAccesoToolStripMenuItem = new ToolStripMenuItem();
            gestionDeClubsToolStripMenuItem = new ToolStripMenuItem();
            procesoToolStripMenuItem = new ToolStripMenuItem();
            sociosToolStripMenuItem = new ToolStripMenuItem();
            membresiasToolStripMenuItem = new ToolStripMenuItem();
            pagoToolStripMenuItem = new ToolStripMenuItem();
            nivelAccesoClubToolStripMenuItem = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mantenimientosToolStripMenuItem, procesoToolStripMenuItem, reportesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(700, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mantenimientosToolStripMenuItem
            // 
            mantenimientosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tipoClubsToolStripMenuItem, tipoDeSocioToolStripMenuItem, nivelDeAccesoToolStripMenuItem, gestionDeClubsToolStripMenuItem });
            mantenimientosToolStripMenuItem.Name = "mantenimientosToolStripMenuItem";
            mantenimientosToolStripMenuItem.Size = new Size(106, 20);
            mantenimientosToolStripMenuItem.Text = "Mantenimientos";
            // 
            // tipoClubsToolStripMenuItem
            // 
            tipoClubsToolStripMenuItem.Name = "tipoClubsToolStripMenuItem";
            tipoClubsToolStripMenuItem.Size = new Size(180, 22);
            tipoClubsToolStripMenuItem.Text = "Tipo clubs";
            tipoClubsToolStripMenuItem.Click += tipoClubsToolStripMenuItem_Click;
            // 
            // tipoDeSocioToolStripMenuItem
            // 
            tipoDeSocioToolStripMenuItem.Name = "tipoDeSocioToolStripMenuItem";
            tipoDeSocioToolStripMenuItem.Size = new Size(180, 22);
            tipoDeSocioToolStripMenuItem.Text = "tipo de socio";
            tipoDeSocioToolStripMenuItem.Click += tipoDeSocioToolStripMenuItem_Click;
            // 
            // nivelDeAccesoToolStripMenuItem
            // 
            nivelDeAccesoToolStripMenuItem.Name = "nivelDeAccesoToolStripMenuItem";
            nivelDeAccesoToolStripMenuItem.Size = new Size(180, 22);
            nivelDeAccesoToolStripMenuItem.Text = "Nivel de acceso";
            nivelDeAccesoToolStripMenuItem.Click += nivelDeAccesoToolStripMenuItem_Click;
            // 
            // gestionDeClubsToolStripMenuItem
            // 
            gestionDeClubsToolStripMenuItem.Name = "gestionDeClubsToolStripMenuItem";
            gestionDeClubsToolStripMenuItem.Size = new Size(180, 22);
            gestionDeClubsToolStripMenuItem.Text = "Gestion de clubs";
            gestionDeClubsToolStripMenuItem.Click += gestionDeClubsToolStripMenuItem_Click;
            // 
            // procesoToolStripMenuItem
            // 
            procesoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sociosToolStripMenuItem, membresiasToolStripMenuItem, pagoToolStripMenuItem, nivelAccesoClubToolStripMenuItem });
            procesoToolStripMenuItem.Name = "procesoToolStripMenuItem";
            procesoToolStripMenuItem.Size = new Size(61, 20);
            procesoToolStripMenuItem.Text = "Proceso";
            // 
            // sociosToolStripMenuItem
            // 
            sociosToolStripMenuItem.Name = "sociosToolStripMenuItem";
            sociosToolStripMenuItem.Size = new Size(180, 22);
            sociosToolStripMenuItem.Text = "Socios";
            sociosToolStripMenuItem.Click += sociosToolStripMenuItem_Click;
            // 
            // membresiasToolStripMenuItem
            // 
            membresiasToolStripMenuItem.Name = "membresiasToolStripMenuItem";
            membresiasToolStripMenuItem.Size = new Size(180, 22);
            membresiasToolStripMenuItem.Text = "Membresias";
            membresiasToolStripMenuItem.Click += membresiasToolStripMenuItem_Click;
            // 
            // pagoToolStripMenuItem
            // 
            pagoToolStripMenuItem.Name = "pagoToolStripMenuItem";
            pagoToolStripMenuItem.Size = new Size(180, 22);
            pagoToolStripMenuItem.Text = "Pagos";
            // 
            // nivelAccesoClubToolStripMenuItem
            // 
            nivelAccesoClubToolStripMenuItem.Name = "nivelAccesoClubToolStripMenuItem";
            nivelAccesoClubToolStripMenuItem.Size = new Size(180, 22);
            nivelAccesoClubToolStripMenuItem.Text = "Nivel acceso Club";
            nivelAccesoClubToolStripMenuItem.Click += nivelAccesoClubToolStripMenuItem_Click;
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(65, 20);
            reportesToolStripMenuItem.Text = "Reportes";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mantenimientosToolStripMenuItem;
        private ToolStripMenuItem procesoToolStripMenuItem;
        private ToolStripMenuItem sociosToolStripMenuItem;
        private ToolStripMenuItem membresiasToolStripMenuItem;
        private ToolStripMenuItem pagoToolStripMenuItem;
        private ToolStripMenuItem reportesToolStripMenuItem;
        private ToolStripMenuItem tipoClubsToolStripMenuItem;
        private ToolStripMenuItem tipoDeSocioToolStripMenuItem;
        private ToolStripMenuItem nivelDeAccesoToolStripMenuItem;
        private ToolStripMenuItem gestionDeClubsToolStripMenuItem;
        private ToolStripMenuItem nivelAccesoClubToolStripMenuItem;
    }
}
