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
    public partial class ManNivelAcceso : Form
    {
        private TipoNivelAccesoLN servicio = new TipoNivelAccesoLN();
        private int fila = 0;
        public ManNivelAcceso()
        {
            InitializeComponent();
            cargarTipos();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            borrar();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
        }
        private void cargarTipos()
        {
            try
            {
                dgvDatos.DataSource = servicio.listado();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void borrar()
        {
            txtDescripcion.Text = "";
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.agregar(txtDescripcion.Text);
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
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
                fila = e.RowIndex + 1;
                btnModificar.Enabled = true;
                btnGuardar.Enabled = false;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.modificar(txtDescripcion.Text, fila);
                MessageBox.Show("Modificacion exitosa", "mensaje", MessageBoxButtons.OK,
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

        private void gbDatos_Enter(object sender, EventArgs e)
        {

        }
    }
}
