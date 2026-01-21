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

namespace capaPresentacion.Procesos
{
    public partial class RegistrarSocio : Form
    {
        private SocioLN socio = new SocioLN();
        private TipoSocioLN tipo = new TipoSocioLN();
        private int lugar;
        public RegistrarSocio()
        {
            InitializeComponent();
            cargartipos();
            cargardatos();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cargardatos()
        {
            try
            {
                dgvdatos.DataSource = socio.listado();
                dgvdatos.Columns[7].Visible = false;
                dgvdatos.Columns[8].Visible = false;

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void cargartipos()
        {
            cbtipo.DisplayMember = "descripcion";
            cbtipo.ValueMember = "idTipoSocio";
            cbtipo.DataSource = tipo.listado();
            cbtipo.SelectedIndex = -1;
            cbgenero.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                socio.agregar(new CapaModelos.Socio
                {
                    dni = txtdni.Text,
                    nombres = txtnombre.Text,
                    apPat = txtapePat.Text,
                    apMat = txtapeMat.Text,
                    genero = Convert.ToString(cbgenero.SelectedItem),
                    fechaNac = DateOnly.FromDateTime(dtfecha.Value),
                    estado = cbkestado.Checked,
                    idTipoSocio = Convert.ToInt32(cbtipo.SelectedValue)

                });
                MessageBox.Show("Socio registrado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //Limpiar controles 
                cargardatos();
                borrar();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void borrar()
        {
            txtnombre.Text = "";
            txtapeMat.Text = "";
            txtapePat.Text = "";
            txtdni.Text = "";
            cbgenero.SelectedIndex = 0;
            cbtipo.SelectedIndex = 0;
            cbkestado.Checked = false;
            dtfecha.Value = DateTime.Now;
        }

        private void dgvdatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila seleccionada
                int fila = e.RowIndex;

                // Pasamos los valores de las celdas a los TextBox
                // Puedes usar el índice de la columna [0] o el nombre de la columna ["Nombre"]
                lugar = Convert.ToInt32(dgvdatos.Rows[fila].Cells[0].Value);
                txtdni.Text = dgvdatos.Rows[fila].Cells[1].Value.ToString();
                txtnombre.Text = dgvdatos.Rows[fila].Cells[2].Value.ToString();
                txtapePat.Text = dgvdatos.Rows[fila].Cells[3].Value.ToString();
                txtapeMat.Text = dgvdatos.Rows[fila].Cells[4].Value.ToString();
                cbgenero.SelectedItem = dgvdatos.Rows[fila].Cells[5].Value.ToString();
                dtfecha.Value = ((DateOnly)dgvdatos.Rows[fila].Cells[6].Value)
                .ToDateTime(TimeOnly.MinValue);
                cbkestado.Checked = Convert.ToBoolean(dgvdatos.Rows[fila].Cells[7].Value);
                btnModificar.Enabled = true;
                btnGuardar.Enabled = false;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                socio.modificar(new CapaModelos.Socio
                {
                    idSocio = lugar,
                    dni = txtdni.Text,
                    nombres = txtnombre.Text,
                    apPat = txtapePat.Text,
                    apMat = txtapeMat.Text,
                    genero = Convert.ToString(cbgenero.SelectedItem),
                    fechaNac = DateOnly.FromDateTime(dtfecha.Value),
                    estado = cbkestado.Checked,
                    idTipoSocio = Convert.ToInt32(cbtipo.SelectedValue)

                });
                MessageBox.Show("cambio de registro exitoso", "mensaje", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                cargardatos();
                borrar();
                btnGuardar.Enabled = true;
                btnModificar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            borrar();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
