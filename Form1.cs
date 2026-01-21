using CapaDatos;
using CapaModelos;
using capaPresentacion.Mantenimientos;
using capaPresentacion.Procesos;

namespace capaPresentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tipoClubsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManTipoClubs ventana = new ManTipoClubs();
            ventana.ShowDialog();

        }

        private void tipoDeSocioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManTipoSocio ventana = new ManTipoSocio();
            ventana.ShowDialog();
        }

        private void nivelDeAccesoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManNivelAcceso ventana = new ManNivelAcceso();
            ventana.ShowDialog();

        }

        private void gestionDeClubsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegistroClub ventana = new RegistroClub();
            ventana.ShowDialog();
        }

        private void nivelAccesoClubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GestionAccesoClub ventana = new GestionAccesoClub();
            ventana.ShowDialog();
        }

        private void sociosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegistrarSocio ventan = new RegistrarSocio();
            ventan.ShowDialog();
        }

        private void membresiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manGestionarMembresias ventana = new manGestionarMembresias();
            ventana.ShowDialog();
        }
    }
}
