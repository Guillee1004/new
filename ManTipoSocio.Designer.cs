namespace capaPresentacion.Mantenimientos
{
    partial class ManTipoSocio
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
            groupBox1 = new GroupBox();
            cbkVigente = new CheckBox();
            txtDescuento = new TextBox();
            txtDescripcion = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnSalir = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            dgvdatos = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(531, 29);
            label1.TabIndex = 0;
            label1.Text = "Mantenimiento Tipo Socio";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbkVigente);
            groupBox1.Controls.Add(txtDescuento);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            groupBox1.Location = new Point(23, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(362, 156);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos Tipo Socio";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cbkVigente
            // 
            cbkVigente.AutoSize = true;
            cbkVigente.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbkVigente.Location = new Point(136, 121);
            cbkVigente.Name = "cbkVigente";
            cbkVigente.Size = new Size(109, 27);
            cbkVigente.TabIndex = 4;
            cbkVigente.Text = "Vigente";
            cbkVigente.UseVisualStyleBackColor = true;
            cbkVigente.CheckedChanged += cbkVigente_CheckedChanged;
            // 
            // txtDescuento
            // 
            txtDescuento.Location = new Point(165, 83);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(176, 30);
            txtDescuento.TabIndex = 3;
            txtDescuento.TextChanged += txtDescuento_TextChanged;
            txtDescuento.KeyPress += txtDescuento_KeyPress;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(165, 42);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(176, 30);
            txtDescripcion.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label3.Location = new Point(17, 88);
            label3.Name = "label3";
            label3.Size = new Size(131, 23);
            label3.TabIndex = 1;
            label3.Text = "Descuento :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label2.Location = new Point(6, 47);
            label2.Name = "label2";
            label2.Size = new Size(153, 23);
            label2.TabIndex = 0;
            label2.Text = "Descripcion :";
            label2.Click += label2_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnSalir.Location = new Point(424, 375);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(119, 33);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseCompatibleTextRendering = true;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnModificar
            // 
            btnModificar.Enabled = false;
            btnModificar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnModificar.Location = new Point(424, 209);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(119, 33);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar";
            btnModificar.UseCompatibleTextRendering = true;
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(424, 154);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(119, 33);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseCompatibleTextRendering = true;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnNuevo.Location = new Point(424, 98);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(119, 33);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseCompatibleTextRendering = true;
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvdatos
            // 
            dgvdatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvdatos.Location = new Point(23, 262);
            dgvdatos.Name = "dgvdatos";
            dgvdatos.ReadOnly = true;
            dgvdatos.RowHeadersWidth = 51;
            dgvdatos.Size = new Size(386, 253);
            dgvdatos.TabIndex = 10;
            dgvdatos.CellClick += dgvdatos_CellClick;
            dgvdatos.CellContentClick += dgvdatos_CellContentClick;
            // 
            // ManTipoSocio
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(555, 518);
            Controls.Add(dgvdatos);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F);
            Name = "ManTipoSocio";
            Text = "ManTipoSocio";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtDescuento;
        private TextBox txtDescripcion;
        private Label label3;
        private Button btnSalir;
        private Button btnModificar;
        private Button btnGuardar;
        private Button btnNuevo;
        private DataGridView dgvdatos;
        private CheckBox cbkVigente;
    }
}