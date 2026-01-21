namespace capaPresentacion.Mantenimientos
{
    partial class ManNivelAcceso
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
            gbDatos = new GroupBox();
            txtDescripcion = new TextBox();
            label2 = new Label();
            dgvDatos = new DataGridView();
            btnSalir = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            gbDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Consolas", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(0, 12);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(114, 5, 114, 5);
            label1.Size = new Size(617, 37);
            label1.TabIndex = 1;
            label1.Text = "Mantenimiento Nivel De Acceso";
            // 
            // gbDatos
            // 
            gbDatos.BackColor = Color.LightSkyBlue;
            gbDatos.Controls.Add(txtDescripcion);
            gbDatos.Controls.Add(label2);
            gbDatos.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDatos.ForeColor = SystemColors.Window;
            gbDatos.Location = new Point(15, 85);
            gbDatos.Margin = new Padding(5);
            gbDatos.Name = "gbDatos";
            gbDatos.Padding = new Padding(5);
            gbDatos.Size = new Size(418, 133);
            gbDatos.TabIndex = 2;
            gbDatos.TabStop = false;
            gbDatos.Text = "Nivel de Acceso";
            gbDatos.Enter += gbDatos_Enter;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(170, 58);
            txtDescripcion.Margin = new Padding(5);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(238, 31);
            txtDescripcion.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 62);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(153, 23);
            label2.TabIndex = 0;
            label2.Text = "Descripcion :";
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(14, 243);
            dgvDatos.Margin = new Padding(3, 4, 3, 4);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(419, 277);
            dgvDatos.TabIndex = 7;
            dgvDatos.CellClick += dgvDatos_CellClick;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Red;
            btnSalir.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnSalir.Location = new Point(457, 487);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(117, 33);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(255, 255, 128);
            btnModificar.Enabled = false;
            btnModificar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnModificar.Location = new Point(457, 185);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(117, 33);
            btnModificar.TabIndex = 10;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Lime;
            btnGuardar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(457, 136);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(117, 33);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = SystemColors.AppWorkspace;
            btnNuevo.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnNuevo.Location = new Point(457, 85);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(117, 33);
            btnNuevo.TabIndex = 8;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // ManNivelAcceso
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 563);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvDatos);
            Controls.Add(gbDatos);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ManNivelAcceso";
            Text = "ManNivelAcceso";
            gbDatos.ResumeLayout(false);
            gbDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox gbDatos;
        private TextBox txtDescripcion;
        private Label label2;
        private DataGridView dgvDatos;
        private Button btnSalir;
        private Button btnModificar;
        private Button btnGuardar;
        private Button btnNuevo;
    }
}