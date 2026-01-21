using CapaLogicaNegocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace capaPresentacion.Mantenimientos
{
    public partial class ManTipoClubs : Form
    {
        private TipoClubLN servicio = new TipoClubLN();
        private int fila = 0;
        public ManTipoClubs()
        {
            InitializeComponent();
            cargarTipos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.agregar(txtDescripcion.Text, chkVigente.Checked);
                MessageBox.Show("tipo de club registrado", "mensaje", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                cargarTipos();
                borrar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void borrar()
        {
            txtDescripcion.Text = "";
            chkVigente.Checked = false;

        }

        private void cargarTipos()
        {
            try
            {
                dgvDatos.DataSource = servicio.listado();
                dgvDatos.Columns[2].Visible = false;
                dgvDatos.Columns[3].HeaderText = "Vigencia";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ManTipoClubs_Load(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.modificar(txtDescripcion.Text, chkVigente.Checked, fila);
                MessageBox.Show("tipo de club registrado", "mensaje", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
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

        private void txtDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            borrar();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila seleccionada
                fila = e.RowIndex;

                // Pasamos los valores de las celdas a los TextBox
                // Puedes usar el índice de la columna [0] o el nombre de la columna ["Nombre"]
                txtDescripcion.Text = dgvDatos.Rows[fila].Cells[1].Value.ToString();
                chkVigente.Checked = Convert.ToBoolean(dgvDatos.Rows[fila].Cells[2].Value);
                fila = e.RowIndex + 1;
                btnModificar.Enabled = true;
                btnGuardar.Enabled = false;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
