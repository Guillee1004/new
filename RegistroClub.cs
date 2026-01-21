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
    public partial class RegistroClub : Form
    {
        private TipoClubLN servicioTipos = new TipoClubLN();
        private TiporegistroClubLN servicio = new TiporegistroClubLN();
        private int fila = 0;
        public RegistroClub()
        {
            InitializeComponent();
            cargarTipoClub();
            cargarTipos();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void chkVigente_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void cargarTipos()
        {
            try
            {
                var listaClubes = servicio.listado();

                // Obtener la lista de tipos de club
                var listaTipos = servicioTipos.listado();

                // Crear una lista anónima con el nombre del tipo
                var listaParaGrid = listaClubes.Select(c =>
                {
                    var tipo = listaTipos.FirstOrDefault(t => t.idTipoClub == c.idtipoclub);
                    return new
                    {
                        c.idRegistroClub,
                        c.descripcion,
                        c.ubicacion,
                        c.telefono,
                        c.costoInscripcion,
                        c.estado,
                        c.idtipoclub,
                        TipoEstado = c.estado == 0 ? "activo" : "inactivo",
                        TipoNombre = tipo != null ? tipo.descripcion : "Sin tipo"
                    };
                }).ToList();
                dgvdatos.DataSource = listaParaGrid;
                dgvdatos.Columns[8].HeaderText = "Tipo de Club";
                dgvdatos.Columns[7].HeaderText = "Estado";
                dgvdatos.Columns["idtipoclub"].Visible = false;
                dgvdatos.Columns["estado"].Visible = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }


        private void cargarTipoClub()
        {

            cmbTipo.DisplayMember = "descripcion";
            cmbTipo.ValueMember = "idTipoClub";
            cmbTipo.DataSource = servicioTipos.listado();
            cmbEstado.SelectedIndex = 0;

        }

        private void txtInscripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
            e.KeyChar != '.' &&
            e.KeyChar != ',' &&
            !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (txtInscripcion.Text.Contains(".") || txtInscripcion.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
           !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            borrar();
            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
        }

        private void dgvdatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RegistroClub_Load(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.modificar(txtdescripcion.Text, txtubicacion.Text, txttelefono.Text, txtInscripcion.Text,
                    cmbEstado.SelectedIndex, Convert.ToInt32(cmbTipo.SelectedValue), fila);
                MessageBox.Show("cambio de registro exitoso", "mensaje", MessageBoxButtons.OK,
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.agregar(txtdescripcion.Text, txtubicacion.Text, txttelefono.Text, txtInscripcion.Text,
                    cmbEstado.SelectedIndex, Convert.ToInt32(cmbTipo.SelectedValue));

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
            txtdescripcion.Text = "";
            txtubicacion.Text = "";
            txttelefono.Text = "";
            txtInscripcion.Text = "";
            cmbTipo.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;

        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvdatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila seleccionada
                fila = e.RowIndex;

                // Pasamos los valores de las celdas a los TextBox
                // Puedes usar el índice de la columna [0] o el nombre de la columna ["Nombre"]
                txtdescripcion.Text = dgvdatos.Rows[fila].Cells[1].Value.ToString();
                txtubicacion.Text = dgvdatos.Rows[fila].Cells[2].Value.ToString();
                txttelefono.Text = dgvdatos.Rows[fila].Cells[3].Value.ToString();
                txtInscripcion.Text = dgvdatos.Rows[fila].Cells[4].Value.ToString();
                cmbTipo.SelectedValue = Convert.ToInt32(dgvdatos.Rows[fila].Cells[6].Value.ToString());
                cmbEstado.SelectedIndex = Convert.ToInt32(dgvdatos.Rows[fila].Cells[5].Value.ToString());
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
