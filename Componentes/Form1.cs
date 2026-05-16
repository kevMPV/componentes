namespace Componentes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAccion1_Click(object sender, EventArgs e)
        {
            btnAccion2.BackColor = Color.Aquamarine;
        }

        private void btnAccion2_Click(object sender, EventArgs e)
        {
            btnAccioon3.Text = "kevin";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAcder_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Length > 0)
            {
                txtUsuario.BackColor = Color.White;

                MessageBox.Show("Si escribiste un usuario");

            }
            else
            {
                txtUsuario.BackColor = Color.Red;
                MessageBox.Show("no escribiste tu usuario");
            }
        }

        private void xtContrasena_TextChanged(object sender, EventArgs e)
        {
            if (xtContrasena.Text.Length>)
            {
                xtContrasena.BackColor = Color.White;

                MessageBox.Show("Si escribiste una contrasea");

            }
            else
            {
                xtContrasena.BackColor = Color.Red;
                MessageBox.Show("no escribiste tu contrasena");
            }
        }
    }
}
