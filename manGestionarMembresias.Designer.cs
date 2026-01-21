namespace capaPresentacion.Mantenimientos
{
    partial class manGestionarMembresias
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
            tctnombre = new TextBox();
            btBuscar = new Button();
            txtdni = new TextBox();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            cbnivelclub = new ComboBox();
            cbclub = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            groupBox3 = new GroupBox();
            cbestado = new ComboBox();
            label9 = new Label();
            txtcosto = new TextBox();
            label8 = new Label();
            dtfinal = new DateTimePicker();
            label7 = new Label();
            dtinicio = new DateTimePicker();
            label6 = new Label();
            dgvdatos = new DataGridView();
            btnuevo = new Button();
            btguardar = new Button();
            btmodificar = new Button();
            btsalir = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(761, 27);
            label1.TabIndex = 0;
            label1.Text = "GESTIÓN DE MEMBRESIAS";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(tctnombre);
            groupBox1.Controls.Add(btBuscar);
            groupBox1.Controls.Add(txtdni);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            groupBox1.Location = new Point(12, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(588, 125);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de socio";
            // 
            // tctnombre
            // 
            tctnombre.Enabled = false;
            tctnombre.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            tctnombre.Location = new Point(147, 72);
            tctnombre.Name = "tctnombre";
            tctnombre.Size = new Size(324, 27);
            tctnombre.TabIndex = 4;
            // 
            // btBuscar
            // 
            btBuscar.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            btBuscar.Location = new Point(416, 24);
            btBuscar.Name = "btBuscar";
            btBuscar.Size = new Size(106, 31);
            btBuscar.TabIndex = 3;
            btBuscar.Text = "Buscar";
            btBuscar.UseVisualStyleBackColor = true;
            btBuscar.Click += btBuscar_Click;
            // 
            // txtdni
            // 
            txtdni.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            txtdni.Location = new Point(147, 26);
            txtdni.Name = "txtdni";
            txtdni.Size = new Size(181, 27);
            txtdni.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            label3.Location = new Point(60, 75);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 1;
            label3.Text = "Nombres:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            label2.Location = new Point(24, 29);
            label2.Name = "label2";
            label2.Size = new Size(117, 20);
            label2.TabIndex = 0;
            label2.Text = "Ingrese DNI:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ActiveBorder;
            groupBox2.Controls.Add(cbnivelclub);
            groupBox2.Controls.Add(cbclub);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            groupBox2.Location = new Point(12, 170);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(588, 125);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos de Club";
            // 
            // cbnivelclub
            // 
            cbnivelclub.DropDownStyle = ComboBoxStyle.DropDownList;
            cbnivelclub.Enabled = false;
            cbnivelclub.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            cbnivelclub.FormattingEnabled = true;
            cbnivelclub.Location = new Point(192, 68);
            cbnivelclub.Name = "cbnivelclub";
            cbnivelclub.Size = new Size(319, 28);
            cbnivelclub.TabIndex = 3;
            // 
            // cbclub
            // 
            cbclub.DropDownStyle = ComboBoxStyle.DropDownList;
            cbclub.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            cbclub.FormattingEnabled = true;
            cbclub.Location = new Point(192, 31);
            cbclub.Name = "cbclub";
            cbclub.Size = new Size(319, 28);
            cbclub.TabIndex = 2;
            cbclub.SelectedIndexChanged += cbclub_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            label5.Location = new Point(15, 72);
            label5.Name = "label5";
            label5.Size = new Size(171, 20);
            label5.TabIndex = 1;
            label5.Text = "Seleccionar nivel:";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            label4.Location = new Point(24, 35);
            label4.Name = "label4";
            label4.Size = new Size(162, 20);
            label4.TabIndex = 0;
            label4.Text = "Seleccionar club:";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.ActiveCaption;
            groupBox3.Controls.Add(cbestado);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(txtcosto);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(dtfinal);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(dtinicio);
            groupBox3.Controls.Add(label6);
            groupBox3.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            groupBox3.Location = new Point(12, 301);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(588, 125);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Datos de membresia";
            // 
            // cbestado
            // 
            cbestado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbestado.FormattingEnabled = true;
            cbestado.Items.AddRange(new object[] { "Inactivo", "Activo" });
            cbestado.Location = new Point(406, 71);
            cbestado.Name = "cbestado";
            cbestado.Size = new Size(151, 28);
            cbestado.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(328, 75);
            label9.Name = "label9";
            label9.Size = new Size(72, 20);
            label9.TabIndex = 6;
            label9.Text = "Estado:";
            // 
            // txtcosto
            // 
            txtcosto.Location = new Point(183, 72);
            txtcosto.Name = "txtcosto";
            txtcosto.Size = new Size(125, 27);
            txtcosto.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 75);
            label8.Name = "label8";
            label8.Size = new Size(171, 20);
            label8.TabIndex = 4;
            label8.Text = "Costo mensual S/.:";
            // 
            // dtfinal
            // 
            dtfinal.CalendarFont = new Font("Consolas", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtfinal.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            dtfinal.Format = DateTimePickerFormat.Short;
            dtfinal.Location = new Point(406, 32);
            dtfinal.Name = "dtfinal";
            dtfinal.Size = new Size(137, 27);
            dtfinal.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(337, 35);
            label7.Name = "label7";
            label7.Size = new Size(63, 20);
            label7.TabIndex = 2;
            label7.Text = "Final:";
            // 
            // dtinicio
            // 
            dtinicio.CalendarFont = new Font("Consolas", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtinicio.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            dtinicio.Format = DateTimePickerFormat.Short;
            dtinicio.Location = new Point(183, 32);
            dtinicio.Name = "dtinicio";
            dtinicio.Size = new Size(145, 27);
            dtinicio.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            label6.Location = new Point(105, 35);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 0;
            label6.Text = "Inicio:";
            // 
            // dgvdatos
            // 
            dgvdatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvdatos.Location = new Point(12, 448);
            dgvdatos.Name = "dgvdatos";
            dgvdatos.RowHeadersWidth = 51;
            dgvdatos.Size = new Size(761, 188);
            dgvdatos.TabIndex = 4;
            dgvdatos.CellClick += dgvdatos_CellClick;
            // 
            // btnuevo
            // 
            btnuevo.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            btnuevo.Location = new Point(651, 59);
            btnuevo.Name = "btnuevo";
            btnuevo.Size = new Size(106, 29);
            btnuevo.TabIndex = 5;
            btnuevo.Text = "Nuevo";
            btnuevo.UseVisualStyleBackColor = true;
            // 
            // btguardar
            // 
            btguardar.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            btguardar.Location = new Point(651, 94);
            btguardar.Name = "btguardar";
            btguardar.Size = new Size(106, 29);
            btguardar.TabIndex = 6;
            btguardar.Text = "Guardar";
            btguardar.UseVisualStyleBackColor = true;
            // 
            // btmodificar
            // 
            btmodificar.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            btmodificar.Location = new Point(651, 129);
            btmodificar.Name = "btmodificar";
            btmodificar.Size = new Size(106, 29);
            btmodificar.TabIndex = 7;
            btmodificar.Text = "Modificar";
            btmodificar.UseVisualStyleBackColor = true;
            btmodificar.Click += btmodificar_Click;
            // 
            // btsalir
            // 
            btsalir.Font = new Font("Consolas", 10.2F, FontStyle.Bold);
            btsalir.Location = new Point(651, 397);
            btsalir.Name = "btsalir";
            btsalir.Size = new Size(106, 29);
            btsalir.TabIndex = 8;
            btsalir.Text = "Salir";
            btsalir.UseVisualStyleBackColor = true;
            btsalir.Click += btsalir_Click;
            // 
            // manGestionarMembresias
            // 
            AutoScaleDimensions = new SizeF(13F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(785, 648);
            Controls.Add(btsalir);
            Controls.Add(btmodificar);
            Controls.Add(btguardar);
            Controls.Add(btnuevo);
            Controls.Add(dgvdatos);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Font = new Font("Consolas", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 4, 5, 4);
            Name = "manGestionarMembresias";
            Text = "manGestionarMembresias";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvdatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private TextBox tctnombre;
        private Button btBuscar;
        private TextBox txtdni;
        private GroupBox groupBox2;
        private Label label4;
        private Label label5;
        private ComboBox cbnivelclub;
        private ComboBox cbclub;
        private GroupBox groupBox3;
        private Label label6;
        private DateTimePicker dtinicio;
        private ComboBox cbestado;
        private Label label9;
        private TextBox txtcosto;
        private Label label8;
        private DateTimePicker dtfinal;
        private Label label7;
        private DataGridView dgvdatos;
        private Button btnuevo;
        private Button btguardar;
        private Button btmodificar;
        private Button btsalir;
    }
}