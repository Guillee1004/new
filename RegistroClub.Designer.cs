namespace capaPresentacion.Mantenimientos
{
    partial class RegistroClub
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
            txtdescripcion = new TextBox();
            txtubicacion = new TextBox();
            txttelefono = new TextBox();
            txtInscripcion = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            gbDatos = new GroupBox();
            cmbEstado = new ComboBox();
            label7 = new Label();
            cmbTipo = new ComboBox();
            label6 = new Label();
            btnSalir = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            dgvdatos = new DataGridView();
            gbDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).BeginInit();
            SuspendLayout();
            // 
            // txtdescripcion
            // 
            txtdescripcion.Location = new Point(248, 55);
            txtdescripcion.Margin = new Padding(3, 4, 3, 4);
            txtdescripcion.Name = "txtdescripcion";
            txtdescripcion.Size = new Size(226, 31);
            txtdescripcion.TabIndex = 0;
            // 
            // txtubicacion
            // 
            txtubicacion.Location = new Point(248, 111);
            txtubicacion.Margin = new Padding(3, 4, 3, 4);
            txtubicacion.Name = "txtubicacion";
            txtubicacion.Size = new Size(226, 31);
            txtubicacion.TabIndex = 1;
            // 
            // txttelefono
            // 
            txttelefono.Location = new Point(248, 165);
            txttelefono.Margin = new Padding(3, 4, 3, 4);
            txttelefono.Name = "txttelefono";
            txttelefono.Size = new Size(226, 31);
            txttelefono.TabIndex = 2;
            txttelefono.KeyPress += txttelefono_KeyPress;
            // 
            // txtInscripcion
            // 
            txtInscripcion.Location = new Point(248, 228);
            txtInscripcion.Margin = new Padding(3, 4, 3, 4);
            txtInscripcion.Name = "txtInscripcion";
            txtInscripcion.Size = new Size(123, 31);
            txtInscripcion.TabIndex = 3;
            txtInscripcion.KeyPress += txtInscripcion_KeyPress;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Consolas", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(14, 9);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(114, 5, 114, 5);
            label1.Size = new Size(732, 41);
            label1.TabIndex = 4;
            label1.Text = "Registro Club";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label2.Location = new Point(32, 56);
            label2.Name = "label2";
            label2.Size = new Size(142, 23);
            label2.TabIndex = 5;
            label2.Text = "Descripcion:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label3.Location = new Point(32, 108);
            label3.Name = "label3";
            label3.Size = new Size(120, 23);
            label3.TabIndex = 6;
            label3.Text = "Ubicacion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label4.Location = new Point(32, 171);
            label4.Name = "label4";
            label4.Size = new Size(109, 23);
            label4.TabIndex = 7;
            label4.Text = "Telefono:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label5.Location = new Point(32, 233);
            label5.Name = "label5";
            label5.Size = new Size(208, 23);
            label5.TabIndex = 8;
            label5.Text = "Costo inscripcion:";
            // 
            // gbDatos
            // 
            gbDatos.BackColor = Color.DodgerBlue;
            gbDatos.Controls.Add(cmbEstado);
            gbDatos.Controls.Add(label7);
            gbDatos.Controls.Add(cmbTipo);
            gbDatos.Controls.Add(label6);
            gbDatos.Controls.Add(label2);
            gbDatos.Controls.Add(label5);
            gbDatos.Controls.Add(txtdescripcion);
            gbDatos.Controls.Add(label4);
            gbDatos.Controls.Add(txtubicacion);
            gbDatos.Controls.Add(label3);
            gbDatos.Controls.Add(txttelefono);
            gbDatos.Controls.Add(txtInscripcion);
            gbDatos.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDatos.Location = new Point(58, 89);
            gbDatos.Margin = new Padding(5, 5, 5, 5);
            gbDatos.Name = "gbDatos";
            gbDatos.Padding = new Padding(5, 5, 5, 5);
            gbDatos.Size = new Size(503, 393);
            gbDatos.TabIndex = 9;
            gbDatos.TabStop = false;
            gbDatos.Text = "Registro";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "activo", "inactivo" });
            cmbEstado.Location = new Point(248, 347);
            cmbEstado.Margin = new Padding(3, 4, 3, 4);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(226, 31);
            cmbEstado.TabIndex = 13;
            cmbEstado.SelectedIndexChanged += cmbEstado_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label7.Location = new Point(32, 347);
            label7.Name = "label7";
            label7.Size = new Size(87, 23);
            label7.TabIndex = 12;
            label7.Text = "estado:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(248, 288);
            cmbTipo.Margin = new Padding(3, 4, 3, 4);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(226, 31);
            cmbTipo.TabIndex = 11;
            cmbTipo.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 12F, FontStyle.Bold);
            label6.Location = new Point(32, 293);
            label6.Name = "label6";
            label6.Size = new Size(65, 23);
            label6.TabIndex = 10;
            label6.Text = "Tipo:";
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnSalir.Location = new Point(574, 439);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(136, 44);
            btnSalir.TabIndex = 13;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnModificar
            // 
            btnModificar.Enabled = false;
            btnModificar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnModificar.Location = new Point(569, 276);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(136, 44);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(569, 203);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(136, 44);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Consolas", 12F, FontStyle.Bold);
            btnNuevo.Location = new Point(569, 128);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(136, 44);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvdatos
            // 
            dgvdatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvdatos.Location = new Point(14, 504);
            dgvdatos.Margin = new Padding(3, 4, 3, 4);
            dgvdatos.Name = "dgvdatos";
            dgvdatos.ReadOnly = true;
            dgvdatos.RowHeadersWidth = 51;
            dgvdatos.Size = new Size(733, 376);
            dgvdatos.TabIndex = 14;
            dgvdatos.CellClick += dgvdatos_CellClick;
            dgvdatos.CellContentClick += dgvdatos_CellContentClick;
            // 
            // RegistroClub
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 964);
            Controls.Add(dgvdatos);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(gbDatos);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RegistroClub";
            Text = "RegistroClub";
            Load += RegistroClub_Load;
            gbDatos.ResumeLayout(false);
            gbDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtdescripcion;
        private TextBox txtubicacion;
        private TextBox txttelefono;
        private TextBox txtInscripcion;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private GroupBox gbDatos;
        private Button btnSalir;
        private Button btnModificar;
        private Button btnGuardar;
        private Button btnNuevo;
        private DataGridView dgvdatos;
        private ComboBox cmbTipo;
        private Label label6;
        private ComboBox cmbEstado;
        private Label label7;
    }
}