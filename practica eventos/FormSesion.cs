namespace practica_eventos
{
    public partial class FormINICIO : Form
    {
        public FormINICIO()
        {
            InitializeComponent();
        }
private void Botoningresar_Click(object sender, EventArgs e)
        {
            string usuario = textuser.Text;
            string contraseña = textcontra.Text;

            if (usuario =="angel123" && contraseña == "password")
            {
                MessageBox.Show("¡Bienvenido, Angel!");
                FormMenu menu = new FormMenu();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos. Inténtalo de nuevo.");
                textuser.Clear();
                textcontra.Clear();

            }
        }
    }
}
