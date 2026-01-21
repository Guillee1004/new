namespace capaPresentacion.Mantenimientos
{
    partial class ManTipoClubs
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
            chkVigente = new CheckBox();
            label2 = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnSalir = new Button();
            dgvDatos = new DataGridView();
            gbDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(41, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(100, 4, 100, 4);
            label1.Size = new Size(577, 39);
            label1.TabIndex = 0;
            label1.Text = "Mantenimiento de tipo de Clubs";
            // 
            // gbDatos
            // 
            gbDatos.BackColor = Color.DodgerBlue;
            gbDatos.Controls.Add(txtDescripcion);
            gbDatos.Controls.Add(chkVigente);
            gbDatos.Controls.Add(label2);
            gbDatos.Location = new Point(13, 62);
            gbDatos.Margin = new Padding(4);
            gbDatos.Name = "gbDatos";
            gbDatos.Padding = new Padding(4);
            gbDatos.Size = new Size(486, 179);
            gbDatos.TabIndex = 1;
            gbDatos.TabStop = false;
            gbDatos.Text = "Datos De Tipo De Club";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(192, 56);
            txtDescripcion.Margin = new Padding(4);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(259, 34);
            txtDescripcion.TabIndex = 2;
            txtDescripcion.TextChanged += txtDescripcion_TextChanged;
            // 
            // chkVigente
            // 
            chkVigente.AutoSize = true;
            chkVigente.Location = new Point(192, 130);
            chkVigente.Margin = new Padding(4);
            chkVigente.Name = "chkVigente";
            chkVigente.Size = new Size(107, 32);
            chkVigente.TabIndex = 1;
            chkVigente.Text = "Vigente";
            chkVigente.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 60);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(134, 28);
            label2.TabIndex = 0;
            label2.Text = "Descripcion :";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(528, 79);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(119, 33);
            btnNuevo.TabIndex = 2;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(528, 135);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(119, 33);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += button2_Click;
            // 
            // btnModificar
            // 
            btnModificar.Enabled = false;
            btnModificar.Location = new Point(528, 190);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(119, 33);
            btnModificar.TabIndex = 4;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(528, 419);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(119, 33);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(13, 248);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(486, 217);
            dgvDatos.TabIndex = 6;
            dgvDatos.CellClick += dgvDatos_CellClick;
            dgvDatos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ManTipoClubs
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 477);
            Controls.Add(dgvDatos);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(gbDatos);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "ManTipoClubs";
            Text = "ManTipoClubs";
            Load += ManTipoClubs_Load;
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
        private CheckBox chkVigente;
        private Label label2;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnSalir;
        private DataGridView dgvDatos;
    }
}