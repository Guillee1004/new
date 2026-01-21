using CapaLogicaNegocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capaPresentacion.Mantenimientos
{
    public partial class ManTipoSocio : Form
    {
        private TipoSocioLN servicio = new TipoSocioLN();
        private int fila = 0;
        public ManTipoSocio()
        {
            InitializeComponent();
            cargarTipos();
        }
        private void cargarTipos()
        {
            try
            {
                dgvdatos.DataSource = servicio.listado();
                dgvdatos.Columns[3].Visible = false;
                dgvdatos.Columns[4].HeaderText = "Vigencia";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        private void borrar()
        {
            txtDescripcion.Text = "";
            txtDescuento.Text = "";
            cbkVigente.Checked = false;

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string descuentoCorregido = txtDescuento.Text.Replace('.', ',');
                servicio.agregar(txtDescripcion.Text, descuentoCorregido, cbkVigente.Checked);
                MessageBox.Show("Tipo de club registrado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarTipos();
                borrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                string descuentoCorregido = txtDescuento.Text.Replace('.', ',');
                servicio.modificar(txtDescripcion.Text, descuentoCorregido, cbkVigente.Checked, fila);
                MessageBox.Show("tipo de club registrado", "mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarTipos();
                borrar();
                btnGuardar.Enabled = true;
                btnModificar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            borrar();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;

        }

        private void dgvdatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila seleccionada
                fila = e.RowIndex;

                // Pasamos los valores de las celdas a los TextBox
                // Puedes usar el índice de la columna [0] o el nombre de la columna ["Nombre"]
                txtDescripcion.Text = dgvdatos.Rows[fila].Cells[1].Value.ToString();
                txtDescuento.Text = dgvdatos.Rows[fila].Cells[2].Value.ToString();
                cbkVigente.Checked = Convert.ToBoolean(dgvdatos.Rows[fila].Cells[3].Value);
                fila = e.RowIndex + 1;
                btnModificar.Enabled = true;
                btnGuardar.Enabled = false;
            }
        }

        private void dgvdatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtDescuento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.') e.KeyChar = ',';

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && txtDescuento.Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void cbkVigente_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
