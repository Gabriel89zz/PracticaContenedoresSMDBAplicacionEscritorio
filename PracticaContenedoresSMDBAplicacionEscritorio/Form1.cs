namespace PracticaContenedoresSMDBAplicacionEscritorio
{
    public partial class Form1 : Form
    {
        public static string MotorSeleccionado = "SQL";
        public Form1()
        {
            InitializeComponent();
        }

        private void rbSqlServer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSqlServer.Checked) MotorSeleccionado = "SQL";
        }

        private void rbMariaDB_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMariaDB.Checked) MotorSeleccionado = "MARIA";
        }

        private void btnBandas_Click(object sender, EventArgs e)
        {
            FormBandas frmBandas = new FormBandas();
            frmBandas.ShowDialog();
        }

        private void btnGeneros_Click(object sender, EventArgs e)
        {
            FormGeneros frmGeneros = new FormGeneros();
            frmGeneros.ShowDialog();
        }

        private void btnAlbumes_Click(object sender, EventArgs e)
        {
            FormAlbumes frmAlbumes = new FormAlbumes();
            frmAlbumes.ShowDialog();
        }

        private void btnCanciones_Click(object sender, EventArgs e)
        {
            FormCanciones frmCanciones = new FormCanciones();
            frmCanciones.ShowDialog();
        }

       
    }
}
