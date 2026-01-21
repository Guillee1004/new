namespace capaPresentacion.Procesos
{
    partial class GestionAccesoClub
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
            btnSalir = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            dgvDatos = new DataGridView();
            gbDatos = new GroupBox();
            cbnivelAcceso = new ComboBox();
            cbkVigente = new CheckBox();
            label4 = new Label();
            txtinscripcion = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            cbRegistroClub = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            gbDatos.SuspendLayout();
            SuspendLayout();
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSalir.Location = new Point(443, 637);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(117, 33);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnModificar
            // 
            btnModificar.Enabled = false;
            btnModificar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnModificar.Location = new Point(456, 287);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(117, 33);
            btnModificar.TabIndex = 17;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Enabled = false;
            btnGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuardar.Location = new Point(456, 233);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(117, 33);
            btnGuardar.TabIndex = 16;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Enabled = false;
            btnNuevo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNuevo.Location = new Point(456, 185);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(117, 33);
            btnNuevo.TabIndex = 15;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(14, 352);
            dgvDatos.Margin = new Padding(3, 4, 3, 4);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(562, 277);
            dgvDatos.TabIndex = 14;
            dgvDatos.CellClick += dgvDatos_CellClick;
            // 
            // gbDatos
            // 
            gbDatos.BackColor = Color.CornflowerBlue;
            gbDatos.Controls.Add(cbnivelAcceso);
            gbDatos.Controls.Add(cbkVigente);
            gbDatos.Controls.Add(label4);
            gbDatos.Controls.Add(txtinscripcion);
            gbDatos.Controls.Add(label2);
            gbDatos.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDatos.Location = new Point(14, 155);
            gbDatos.Margin = new Padding(5);
            gbDatos.Name = "gbDatos";
            gbDatos.Padding = new Padding(5);
            gbDatos.Size = new Size(418, 180);
            gbDatos.TabIndex = 13;
            gbDatos.TabStop = false;
            gbDatos.Text = "Nivel de Acceso";
            // 
            // cbnivelAcceso
            // 
            cbnivelAcceso.DropDownStyle = ComboBoxStyle.DropDownList;
            cbnivelAcceso.Enabled = false;
            cbnivelAcceso.FormattingEnabled = true;
            cbnivelAcceso.Location = new Point(170, 85);
            cbnivelAcceso.Name = "cbnivelAcceso";
            cbnivelAcceso.Size = new Size(217, 29);
            cbnivelAcceso.TabIndex = 6;
            // 
            // cbkVigente
            // 
            cbkVigente.AutoSize = true;
            cbkVigente.Enabled = false;
            cbkVigente.Location = new Point(157, 133);
            cbkVigente.Name = "cbkVigente";
            cbkVigente.Size = new Size(94, 27);
            cbkVigente.TabIndex = 5;
            cbkVigente.Text = "Vigente";
            cbkVigente.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 89);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(142, 23);
            label4.TabIndex = 3;
            label4.Text = "Nivel de acceso :";
            // 
            // txtinscripcion
            // 
            txtinscripcion.Enabled = false;
            txtinscripcion.Location = new Point(170, 41);
            txtinscripcion.Margin = new Padding(5);
            txtinscripcion.Name = "txtinscripcion";
            txtinscripcion.Size = new Size(213, 29);
            txtinscripcion.TabIndex = 2;
            txtinscripcion.KeyPress += txtinscripcion_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 41);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(106, 23);
            label2.TabIndex = 0;
            label2.Text = "Inscripcion :";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(1, 27);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(114, 5, 114, 5);
            label1.Size = new Size(603, 41);
            label1.TabIndex = 12;
            label1.Text = "Mantenimiento Nivel De Acceso";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(29, 99);
            label3.Name = "label3";
            label3.Size = new Size(160, 25);
            label3.TabIndex = 19;
            label3.Text = "Seleccionar club :";
            // 
            // cbRegistroClub
            // 
            cbRegistroClub.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRegistroClub.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbRegistroClub.FormattingEnabled = true;
            cbRegistroClub.Location = new Point(195, 95);
            cbRegistroClub.Name = "cbRegistroClub";
            cbRegistroClub.Size = new Size(365, 33);
            cbRegistroClub.TabIndex = 20;
            cbRegistroClub.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            cbRegistroClub.SelectionChangeCommitted += cbRegistroClub_SelectionChangeCommitted;
            // 
            // GestionAccesoClub
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 683);
            Controls.Add(cbRegistroClub);
            Controls.Add(label3);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvDatos);
            Controls.Add(gbDatos);
            Controls.Add(label1);
            Name = "GestionAccesoClub";
            Text = "GestionAccesoClub";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            gbDatos.ResumeLayout(false);
            gbDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSalir;
        private Button btnModificar;
        private Button btnGuardar;
        private Button btnNuevo;
        private DataGridView dgvDatos;
        private GroupBox gbDatos;
        private TextBox txtinscripcion;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private ComboBox cbRegistroClub;
        private CheckBox cbkVigente;
        private ComboBox cbnivelAcceso;
    }
}