namespace capaPresentacion.Procesos
{
    partial class RegistrarSocio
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtnombre = new TextBox();
            txtapePat = new TextBox();
            txtapeMat = new TextBox();
            txtdni = new TextBox();
            cbkestado = new CheckBox();
            cbtipo = new ComboBox();
            dtfecha = new DateTimePicker();
            label1 = new Label();
            label7 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            cbgenero = new ComboBox();
            label13 = new Label();
            dgvdatos = new DataGridView();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label2.Location = new Point(89, 88);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(96, 25);
            label2.TabIndex = 2;
            label2.Text = "Nombre :";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label3.Location = new Point(13, 128);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(172, 25);
            label3.TabIndex = 3;
            label3.Text = "Apellido paterno :";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 23;
            // 
            // label5
            // 
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 22;
            // 
            // label6
            // 
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(100, 23);
            label6.TabIndex = 21;
            // 
            // label8
            // 
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(100, 23);
            label8.TabIndex = 20;
            // 
            // label9
            // 
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(100, 23);
            label9.TabIndex = 19;
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(202, 85);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(225, 32);
            txtnombre.TabIndex = 10;
            // 
            // txtapePat
            // 
            txtapePat.Location = new Point(202, 125);
            txtapePat.Name = "txtapePat";
            txtapePat.Size = new Size(225, 32);
            txtapePat.TabIndex = 11;
            // 
            // txtapeMat
            // 
            txtapeMat.Location = new Point(202, 163);
            txtapeMat.Name = "txtapeMat";
            txtapeMat.Size = new Size(225, 32);
            txtapeMat.TabIndex = 12;
            // 
            // txtdni
            // 
            txtdni.Location = new Point(202, 205);
            txtdni.Name = "txtdni";
            txtdni.Size = new Size(157, 32);
            txtdni.TabIndex = 13;
            // 
            // cbkestado
            // 
            cbkestado.AutoSize = true;
            cbkestado.Location = new Point(202, 381);
            cbkestado.Name = "cbkestado";
            cbkestado.Size = new Size(93, 29);
            cbkestado.TabIndex = 16;
            cbkestado.Text = "Estado";
            cbkestado.UseVisualStyleBackColor = true;
            // 
            // cbtipo
            // 
            cbtipo.FormattingEnabled = true;
            cbtipo.Location = new Point(202, 327);
            cbtipo.Name = "cbtipo";
            cbtipo.Size = new Size(194, 33);
            cbtipo.TabIndex = 17;
            // 
            // dtfecha
            // 
            dtfecha.Format = DateTimePickerFormat.Short;
            dtfecha.Location = new Point(202, 291);
            dtfecha.Name = "dtfecha";
            dtfecha.Size = new Size(154, 32);
            dtfecha.TabIndex = 18;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label1.Location = new Point(8, 163);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(177, 25);
            label1.TabIndex = 24;
            label1.Text = "Apellido materno :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label7.Location = new Point(128, 205);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(57, 25);
            label7.TabIndex = 25;
            label7.Text = "DNI :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label10.Location = new Point(123, 330);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(62, 25);
            label10.TabIndex = 26;
            label10.Text = "Tipo :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label11.Location = new Point(97, 247);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(88, 25);
            label11.TabIndex = 26;
            label11.Text = "Genero :";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label12.Location = new Point(9, 296);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(176, 25);
            label12.TabIndex = 27;
            label12.Text = "Fecha nacimiento :";
            // 
            // cbgenero
            // 
            cbgenero.FormattingEnabled = true;
            cbgenero.Items.AddRange(new object[] { "Femenino", "Masculino" });
            cbgenero.Location = new Point(202, 247);
            cbgenero.Name = "cbgenero";
            cbgenero.Size = new Size(194, 33);
            cbgenero.TabIndex = 28;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label13.BackColor = Color.Blue;
            label13.Font = new Font("Consolas", 14F, FontStyle.Bold);
            label13.ForeColor = SystemColors.Control;
            label13.Location = new Point(9, 23);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Padding = new Padding(100, 4, 100, 4);
            label13.Size = new Size(597, 36);
            label13.TabIndex = 29;
            label13.Text = "Registrar Socio";
            label13.TextAlign = ContentAlignment.TopCenter;
            // 
            // dgvdatos
            // 
            dgvdatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvdatos.Location = new Point(22, 416);
            dgvdatos.Name = "dgvdatos";
            dgvdatos.ReadOnly = true;
            dgvdatos.RowHeadersWidth = 51;
            dgvdatos.Size = new Size(540, 331);
            dgvdatos.TabIndex = 30;
            dgvdatos.CellClick += dgvdatos_CellClick;
            // 
            // btnNuevo
            // 
            btnNuevo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnNuevo.Location = new Point(476, 80);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(119, 33);
            btnNuevo.TabIndex = 31;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnGuardar.Location = new Point(476, 124);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(119, 33);
            btnGuardar.TabIndex = 32;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Enabled = false;
            btnModificar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnModificar.Location = new Point(476, 174);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(119, 33);
            btnModificar.TabIndex = 33;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSalir.Location = new Point(476, 360);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(119, 33);
            btnSalir.TabIndex = 34;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // RegistrarSocio
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 762);
            Controls.Add(btnSalir);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvdatos);
            Controls.Add(label13);
            Controls.Add(cbgenero);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label1);
            Controls.Add(dtfecha);
            Controls.Add(cbtipo);
            Controls.Add(cbkestado);
            Controls.Add(txtdni);
            Controls.Add(txtapeMat);
            Controls.Add(txtapePat);
            Controls.Add(txtnombre);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Margin = new Padding(4);
            Name = "RegistrarSocio";
            Text = "RegistrarSocio";
            ((System.ComponentModel.ISupportInitialize)dgvdatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label label9;
        private TextBox txtnombre;
        private TextBox txtapePat;
        private TextBox txtapeMat;
        private TextBox txtdni;
        private CheckBox cbkestado;
        private ComboBox cbtipo;
        private DateTimePicker dtfecha;
        private Label label1;
        private Label label7;
        private Label label10;
        private Label label11;
        private Label label12;
        private ComboBox cbgenero;
        private Label label13;
        private DataGridView dgvdatos;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnSalir;
    }
}