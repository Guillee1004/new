using CapaLogicaNegocios;
using CapaModelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace capaPresentacion.Procesos
{
    public partial class GestionAccesoClub : Form
    {
        private TiporegistroClubLN serviciotipos = new TiporegistroClubLN();
        private GestionNivelAccesoLN servicio = new GestionNivelAccesoLN();
        private TipoNivelAccesoLN servicioAcceso = new TipoNivelAccesoLN();

        private int idClub = 0;
        private int modificar = 0;
        public GestionAccesoClub()
        {
            InitializeComponent();
            cargarTipoClub();
            cargaracceso();
        }

        private void cargarTipoClub()
        {

            cbRegistroClub.DisplayMember = "descripcion";
            cbRegistroClub.ValueMember = "idClub";
            cbRegistroClub.DataSource = serviciotipos.listaFiltrada();
            cbRegistroClub.SelectedIndex = -1;

        }
        private void cargaracceso()
        {

            cbnivelAcceso.DisplayMember = "descripcion";
            cbnivelAcceso.ValueMember = "idNivelAcceso";
            cbnivelAcceso.DataSource = servicioAcceso.listado();
            cbnivelAcceso.SelectedIndex = -1;

        }
        private void borrar()
        {
            txtinscripcion.Text = "";
            cbkVigente.Checked = false;
            cbRegistroClub.Enabled = true;
            cbnivelAcceso.SelectedIndex = -1;
            cbRegistroClub.SelectedIndex = -1;

        }
        private void cargarTipos()
        {
            try
            {
                dgvDatos.DataSource = servicio.listado(idClub);
                dgvDatos.Columns[2].Visible = false;
                dgvDatos.Columns[3].Visible = false;
                dgvDatos.Columns[4].Visible = false;
                dgvDatos.Columns[5].HeaderText = "Nivel Acceso";
                dgvDatos.Columns[6].HeaderText = "Vigencia";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRegistroClub.SelectedItem != null)
            {
                var item = (TiporegistroClub)cbRegistroClub.SelectedItem;
                idClub = item.idRegistroClub;
                cargarTipos();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (servicio.validacion(idClub, Convert.ToInt32(cbnivelAcceso.SelectedValue)))
                {
                    servicio.agregar(txtinscripcion.Text, cbkVigente.Checked, idClub, Convert.ToInt32(cbnivelAcceso.SelectedValue)
                    );

                    MessageBox.Show("tipo de club registrado", "mensaje", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    cargarTipos();
                    borrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtinscripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
            e.KeyChar != '.' &&
            e.KeyChar != ',' &&
            !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (txtinscripcion.Text.Contains(".") || txtinscripcion.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void cbRegistroClub_SelectionChangeCommitted(object sender, EventArgs e)
        {
            txtinscripcion.Enabled = true;
            cbnivelAcceso.Enabled = true;
            cbkVigente.Enabled = true;
            btnGuardar.Enabled = true;
            btnNuevo.Enabled = true;
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Obtenemos la fila seleccionada
                int fila = e.RowIndex;

                // Pasamos los valores de las celdas a los TextBox
                // Puedes usar el índice de la columna [0] o el nombre de la columna ["Nombre"]
                modificar = Convert.ToInt32(dgvDatos.Rows[fila].Cells[0].Value);
                txtinscripcion.Text = dgvDatos.Rows[fila].Cells[1].Value.ToString();
                cbkVigente.Checked = Convert.ToBoolean(dgvDatos.Rows[fila].Cells[2].Value);
                cbnivelAcceso.SelectedValue = Convert.ToInt32(dgvDatos.Rows[fila].Cells[4].Value);
                btnModificar.Enabled = true;
                btnGuardar.Enabled = false;
                cbRegistroClub.Enabled = false;
                cbnivelAcceso.Enabled = false;
                btnNuevo.Enabled = true;

            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                servicio.modificar(modificar, txtinscripcion.Text, cbkVigente.Checked, idClub, Convert.ToInt32(cbnivelAcceso.SelectedValue));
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
