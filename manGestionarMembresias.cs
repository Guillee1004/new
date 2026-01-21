using CapaDatos;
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

namespace capaPresentacion.Mantenimientos
{
    public partial class manGestionarMembresias : Form
    {
        private SocioLN socio = new SocioLN();
        private TiporegistroClubLN club = new TiporegistroClubLN();
        private GestionNivelAccesoLN nivel = new GestionNivelAccesoLN();
        private MembresiaLN membresia = new MembresiaLN();
        private Socio datosocio;
        private int idMembresiaSeleccionada = 0;

        public manGestionarMembresias()
        {
            InitializeComponent();
            cargarClub();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtdni.Text))
            {
                MessageBox.Show("Ingrese un DNI.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                datosocio = socio.busqueda(txtdni.Text);

                if (datosocio != null)
                {
                    tctnombre.Text = datosocio.nombres + " " + datosocio.apPat + " " + datosocio.apMat;
                    dgvdatos.DataSource = membresia.Listar(datosocio.idSocio);

                    if (dgvdatos.Columns["idMembresia"] != null) dgvdatos.Columns["idMembresia"].Visible = false;
                    if (dgvdatos.Columns["idSocio"] != null) dgvdatos.Columns["idSocio"].Visible = false;
                    if (dgvdatos.Columns["idgestionAccesoClub"] != null) dgvdatos.Columns["idgestionAccesoClub"].Visible = false;

                    HabilitarControles(true);
                    btnuevo.Enabled = true;
                    btguardar.Enabled = true;
                    btBuscar.Enabled = false;
                    txtdni.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tctnombre.Clear();
            }
        }

        private void cargarClub()
        {
            cbclub.DisplayMember = "descripcion";
            cbclub.ValueMember = "idRegistroClub";
            cbclub.DataSource = club.listaFiltrada();
            cbclub.SelectedIndex = -1;
        }
        private void cargaracceso()
        {
            cbnivelclub.DisplayMember = "descripcionAcceso";
            cbnivelclub.ValueMember = "IDaccesoclub";
            cbnivelclub.DataSource = nivel.listaFiltrada(Convert.ToInt32(cbclub.SelectedValue));
            cbnivelclub.SelectedIndex = -1;

        }
        private void LimpiarDetalle()
        {
            cbclub.SelectedIndex = -1;

            cbnivelclub.DataSource = null;
            cbnivelclub.Enabled = false;

            cbestado.SelectedIndex = -1;

            txtcosto.Clear();
            dtinicio.Value = DateTime.Now;
            dtfinal.Value = DateTime.Now;
        }

        private void HabilitarControles(bool estado)
        {
            cbclub.Enabled = estado;

            if (!estado) cbnivelclub.Enabled = false;

            cbestado.Enabled = estado;
            dtinicio.Enabled = estado;
            dtfinal.Enabled = estado;
            txtcosto.Enabled = false;
        }
        private void cbclub_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbclub.SelectedItem != null)
            {
                cargaracceso();
                cbnivelclub.Enabled = true;
            }
        }

        private void monto()
        {

        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvdatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Membresia obj = (Membresia)dgvdatos.Rows[e.RowIndex].DataBoundItem;

                idMembresiaSeleccionada = obj.idMembresia;

                txtcosto.Text = obj.costoMensual.ToString();

                dtinicio.Value = obj.fechaInicio.ToDateTime(TimeOnly.MinValue);
                dtfinal.Value = obj.fechaFinal.ToDateTime(TimeOnly.MinValue);

                cbestado.SelectedValue = obj.estado;

                cbnivelclub.SelectedValue = obj.idgestionAccesoClub;

                btmodificar.Enabled = true;
                btguardar.Enabled = false;
            }
        }

        private void btmodificar_Click(object sender, EventArgs e)
        {
            try
            {
                Membresia obj = new Membresia();

                obj.idMembresia = idMembresiaSeleccionada;

                if (decimal.TryParse(txtcosto.Text, out decimal costo))
                    obj.costoMensual = costo;
                else
                    obj.costoMensual = 0;

                obj.fechaInicio = DateOnly.FromDateTime(dtinicio.Value);
                obj.fechaFinal = DateOnly.FromDateTime(dtfinal.Value);

                obj.estado = Convert.ToInt32(cbestado.SelectedValue);

                obj.idgestionAccesoClub = Convert.ToInt32(cbnivelclub.SelectedValue);

                membresia.Modificar(obj);

                MessageBox.Show("Membresía modificada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvdatos.DataSource = membresia.Listar(datosocio.idSocio);

                if (dgvdatos.Columns["idMembresia"] != null) dgvdatos.Columns["idMembresia"].Visible = false;
                if (dgvdatos.Columns["idSocio"] != null) dgvdatos.Columns["idSocio"].Visible = false;
                if (dgvdatos.Columns["idgestionAccesoClub"] != null) dgvdatos.Columns["idgestionAccesoClub"].Visible = false;

                LimpiarDetalle(); 
                btmodificar.Enabled = false;
                btguardar.Enabled = true;

                idMembresiaSeleccionada = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
